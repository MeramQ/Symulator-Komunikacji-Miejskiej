using System;
using System.Collections.Generic;
using System.Linq;

namespace KomunikacjaMiejskaSim
{
    class Pasazer
    {
        public Przystanek Cel { get; }
        public Pasazer(Przystanek cel) => Cel = cel;
    }

    class Przystanek
    {
        public string Nazwa { get; }
        public Queue<Pasazer> Czekajacy { get; } = new();
        public Przystanek(string nazwa) => Nazwa = nazwa;
        public override string ToString() => $"{Nazwa} (czeka: {Czekajacy.Count})";
    }

    class Linia
    {
        public string Numer { get; }
        public List<Przystanek> Przystanki { get; }
        public int CzasMiedzyPrzystankami { get; }

        public Linia(string numer, List<Przystanek> przystanki, int czas)
        {
            Numer = numer;
            Przystanki = przystanki;
            CzasMiedzyPrzystankami = czas;
        }
    }

    class Pojazd
    {
        public string Id { get; }
        public Linia Linia { get; }
        public int AktualnyPrzystanekIndex { get; private set; }
        public int MinutyDoNastepnego { get; private set; }
        public bool KierunekDoPrzodu { get; private set; } = true;
        public List<Pasazer> Pasazerowie { get; } = new();
        public int Pojemnosc { get; } = 20;
        public int PrzewiezieniPasazerowie { get; private set; } = 0;

        public Pojazd(string id, Linia linia, bool startKierunekDoPrzodu, int startIndex)
        {
            Id = id;
            Linia = linia;
            KierunekDoPrzodu = startKierunekDoPrzodu;
            AktualnyPrzystanekIndex = startIndex;
            MinutyDoNastepnego = linia.CzasMiedzyPrzystankami;
        }

        public void Tick()
        {
            MinutyDoNastepnego--;
            if (MinutyDoNastepnego <= 0)
            {
                ObsluzPrzystanek();
                Przemiesc();
                MinutyDoNastepnego = Linia.CzasMiedzyPrzystankami;
            }
        }

        private void Przemiesc()
        {
            if (KierunekDoPrzodu)
            {
                if (AktualnyPrzystanekIndex < Linia.Przystanki.Count - 1)
                    AktualnyPrzystanekIndex++;
                else
                {
                    KierunekDoPrzodu = false;
                    AktualnyPrzystanekIndex--;
                }
            }
            else
            {
                if (AktualnyPrzystanekIndex > 0)
                    AktualnyPrzystanekIndex--;
                else
                {
                    KierunekDoPrzodu = true;
                    AktualnyPrzystanekIndex++;
                }
            }
        }

        private void ObsluzPrzystanek()
        {
            Przystanek przystanek = Linia.Przystanki[AktualnyPrzystanekIndex];

            bool koniecLinii = AktualnyPrzystanekIndex == 0 || AktualnyPrzystanekIndex == Linia.Przystanki.Count - 1;

            int wysiadajacy = 0;
            if (koniecLinii)
            {
                wysiadajacy = Pasazerowie.Count;
                Pasazerowie.Clear();
            }
            else
            {
                wysiadajacy = Pasazerowie.RemoveAll(p => p.Cel == przystanek);
            }

            PrzewiezieniPasazerowie += wysiadajacy;

            if (koniecLinii) return;

            while (Pasazerowie.Count < Pojemnosc && przystanek.Czekajacy.Count > 0)
            {
                Pasazer pas = przystanek.Czekajacy.Peek();
                int idxCel = Linia.Przystanki.IndexOf(pas.Cel);

                if ((KierunekDoPrzodu && idxCel > AktualnyPrzystanekIndex) ||
                    (!KierunekDoPrzodu && idxCel < AktualnyPrzystanekIndex))
                {
                    Pasazerowie.Add(przystanek.Czekajacy.Dequeue());
                }
                else
                    break;
            }
        }

        public string Status()
        {
            Przystanek przystanek = Linia.Przystanki[AktualnyPrzystanekIndex];
            int nastepnyIndex = KierunekDoPrzodu ? AktualnyPrzystanekIndex + 1 : AktualnyPrzystanekIndex - 1;
            string nastepny = (nastepnyIndex >= 0 && nastepnyIndex < Linia.Przystanki.Count) ? Linia.Przystanki[nastepnyIndex].Nazwa : "-";

            return $"[{Id}] Linia {Linia.Numer} | {przystanek.Nazwa} -> {nastepny} | pasażerów: {Pasazerowie.Count}/{Pojemnosc} | przewieziono: {PrzewiezieniPasazerowie} | {(KierunekDoPrzodu ? "→" : "←")} | {MinutyDoNastepnego} min";
        }
    }

    class Symulator
    {
        public int Czas { get; private set; }
        public int CalkowiciPrzewiezieniPasazerowie { get; private set; } = 0;
        private readonly List<Pojazd> pojazdy = new();
        private readonly Random rand = new();

        public void DodajPojazd(Pojazd p) => pojazdy.Add(p);

        public void Tick()
        {
            Czas++;
            LosujPasazerow();
            foreach (Pojazd p in pojazdy)
                p.Tick();
        }

        private void LosujPasazerow()
        {
            HashSet<Przystanek> przystanki = new HashSet<Przystanek>();
            foreach (Pojazd p in pojazdy)
                foreach (Przystanek pr in p.Linia.Przystanki)
                    przystanki.Add(pr);

            foreach (Przystanek pr in przystanki)
            {
                if (rand.NextDouble() < 0.4)
                {
                    List<Przystanek> cele = przystanki.Where(x => x != pr).ToList();
                    if (cele.Count > 0)
                        pr.Czekajacy.Enqueue(new Pasazer(cele[rand.Next(cele.Count)]));
                }
            }
        }

        public void WyswietlStan()
        {
            Console.Clear();
            Console.WriteLine($"Czas symulacji: {Czas} min\n");
            foreach (Pojazd p in pojazdy)
            {
                Console.WriteLine(p.Status());
                CalkowiciPrzewiezieniPasazerowie += p.PrzewiezieniPasazerowie;
            }
            Console.WriteLine($"Wszyscy przewiezieni pasażerowie: {CalkowiciPrzewiezieniPasazerowie}");
          
        }
    }

    class Program
    {
        static void Main()
        {
            Przystanek p1 = new Przystanek("Dworzec Główny");
            Przystanek p2 = new Przystanek("Stare Miasto");
            Przystanek p3 = new Przystanek("Centrum");
            Przystanek p4 = new Przystanek("Szpital");
            Przystanek p5 = new Przystanek("Uniwersytet");
            Przystanek p6 = new Przystanek("Galeria");
            Przystanek p7 = new Przystanek("Osiedle Północ");
            Przystanek p8 = new Przystanek("Osiedle Południe");
            Przystanek p9 = new Przystanek("Park Miejski");

            Linia linia1 = new Linia("1", new List<Przystanek> { p1, p2, p3, p4, p7 }, 3);
            Linia linia2 = new Linia("2", new List<Przystanek> { p8, p3, p6, p5 }, 4);
            Linia linia3 = new Linia("3", new List<Przystanek> { p1, p9, p3, p6 }, 2);

            Symulator sim = new Symulator();

            sim.DodajPojazd(new Pojazd("A1", linia1, true, 0));
            sim.DodajPojazd(new Pojazd("A2", linia1, false, linia1.Przystanki.Count - 1));
            sim.DodajPojazd(new Pojazd("B1", linia2, true, 0));
            sim.DodajPojazd(new Pojazd("B2", linia2, false, linia2.Przystanki.Count - 1));
            sim.DodajPojazd(new Pojazd("C1", linia3, true, 0));
            sim.DodajPojazd(new Pojazd("C2", linia3, false, linia3.Przystanki.Count - 1));

            Console.WriteLine("Konsolowy symulator komunikacji miejskiej");
            Console.WriteLine("ENTER – kolejna minuta | Q – wyjście");

            while (true)
            {
                sim.WyswietlStan();
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Q) break;
                if (key.Key == ConsoleKey.Enter)
                    sim.Tick();
            }
        }
    }
}