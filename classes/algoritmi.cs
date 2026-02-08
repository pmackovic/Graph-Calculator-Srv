using Grafovi.Modeli;

namespace Grafovi.Algoritmi
{
    public static class Algoritmi
    {
        public static RezultatPut NadjiPut(Graf g, string start, string cilj)
        {
            if (!g.ListaCvorova.Contains(start) || !g.ListaCvorova.Contains(cilj))
                return new RezultatPut { Poruka = "Nema tih čvorova" };

            var distanca = new Dictionary<string, int>();
            var prethodni = new Dictionary<string, string>();
            var red = new PriorityQueue<string, int>();
            var posecen = new HashSet<string>();

            foreach (var c in g.ListaCvorova) distanca[c] = int.MaxValue;
            distanca[start] = 0;
            red.Enqueue(start, 0);

            while (red.Count > 0)
            {
                if (!red.TryDequeue(out string trenutni, out int d)) break;
                
                if (posecen.Contains(trenutni)) continue;
                posecen.Add(trenutni);

                if (trenutni == cilj) break;

                foreach (var v in g.DajSusede(trenutni))
                {
                    if (posecen.Contains(v.Do)) continue;
                    int novaD = distanca[trenutni] + v.Tezina;
                    if (novaD < distanca[v.Do])
                    {
                        distanca[v.Do] = novaD;
                        prethodni[v.Do] = trenutni;
                        red.Enqueue(v.Do, novaD);
                    }
                }
            }

            if (distanca[cilj] == int.MaxValue)
                return new RezultatPut { Poruka = "Ne postoji takav put" };

            var put = new List<string>();
            var temp = cilj;
            while (temp != null && (prethodni.ContainsKey(temp) || temp == start))
            {
                put.Add(temp);
                if (temp == start) break;
                temp = prethodni[temp];
            }
            put.Reverse();

            return new RezultatPut { Putanja = put, Ukupno = distanca[cilj] };
        }

        public static RezultatStablo NadjiStablo(List<string> cvorovi, List<Veza> veze)
        {
            if (cvorovi.Count == 0) return new RezultatStablo { Poruka = "Prazno" };

            var sortirane = veze.OrderBy(x => x.Tezina).ToList();
            var stablo = new List<Veza>();
            int suma = 0;
            
            var skupovi = new Dictionary<string, string>();
            foreach (var c in cvorovi) skupovi[c] = c;

            string NadjiGlavnog(string k)
            {
                if (skupovi[k] == k) return k;
                return skupovi[k] = NadjiGlavnog(skupovi[k]);
            }

            void Spoji(string a, string b)
            {
                string sefA = NadjiGlavnog(a);
                string sefB = NadjiGlavnog(b);
                if (sefA != sefB) skupovi[sefA] = sefB;
            }

            foreach (var v in sortirane)
            {
                if (NadjiGlavnog(v.Od) != NadjiGlavnog(v.Do))
                {
                    Spoji(v.Od, v.Do);
                    stablo.Add(v);
                    suma += v.Tezina;
                }
            }

            return new RezultatStablo { Grane = stablo, Ukupno = suma };
        }
    }
}