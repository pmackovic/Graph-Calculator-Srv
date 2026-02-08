using Grafovi.Modeli;
using Grafovi.Algoritmi;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(opcije =>
{
    opcije.AddPolicy("DozvoliVue",
        p => p.WithOrigins("http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

app.UseCors("DozvoliVue");
app.UseHttpsRedirection();

app.MapPost("/dajkstra", ([FromBody] PodaciZaGraf zahtev) =>
{
    var g = new Graf();
    foreach (var c in zahtev.Cvorovi) g.DodajCvor(c);
    foreach (var v in zahtev.Veze) g.DodajVezu(v.Od, v.Do, v.Tezina, zahtev.ImaSmer);

    return Results.Ok(Algoritmi.NadjiPut(g, zahtev.Pocetak, zahtev.Kraj));
});

app.MapPost("/kruskal", ([FromBody] PodaciZaGraf zahtev) =>
{
    return Results.Ok(Algoritmi.NadjiStablo(zahtev.Cvorovi, zahtev.Veze));
});

app.Run();