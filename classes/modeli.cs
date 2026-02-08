namespace Grafovi.Modeli
{
    public class Veza
    {
        public string Od { get; set; }
        public string Do { get; set; }
        public int Tezina { get; set; }
    }

    public class PodaciZaGraf
    {
        public List<string> Cvorovi { get; set; }
        public List<Veza> Veze { get; set; }
        public string Pocetak { get; set; }
        public string Kraj { get; set; }
        public bool ImaSmer { get; set; }
    }

    public class RezultatPut
    {
        public List<string> Putanja { get; set; }
        public int Ukupno { get; set; }
        public string Poruka { get; set; }
    }

    public class RezultatStablo
    {
        public List<Veza> Grane { get; set; }
        public int Ukupno { get; set; }
        public string Poruka { get; set; }
    }

    public class Graf
    {
        public HashSet<string> ListaCvorova { get; } = new();
        public Dictionary<string, List<Veza>> Susedi { get; } = new();

        public void DodajCvor(string ime)
        {
            if (!ListaCvorova.Contains(ime))
            {
                ListaCvorova.Add(ime);
                Susedi[ime] = new List<Veza>();
            }
        }

        public void DodajVezu(string od, string ka, int tezina, bool smer)
        {
            DodajCvor(od);
            DodajCvor(ka);
            Susedi[od].Add(new Veza { Od = od, Do = ka, Tezina = tezina });
            if (!smer)
            {
                Susedi[ka].Add(new Veza { Od = ka, Do = od, Tezina = tezina });
            }
        }

        public List<Veza> DajSusede(string cvor)
        {
            if (Susedi.ContainsKey(cvor)) return Susedi[cvor];
            return new List<Veza>();
        }
    }
}