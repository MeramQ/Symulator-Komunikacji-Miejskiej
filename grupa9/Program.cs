using System;
using System.Collections.Generic;
using System.Linq;

namespace komunikacja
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

        public void DodajPrzystanek(Przystanek p)
        {
            Przystanki.Add(p);
        }
    }

    class Pojazd
    {
        public string Id { get; }
        public Linia Linia { get; }
        public int AktualnyPrzystanekIndex { get; private set; }
        public int MinutyDoNastepnego { get; private set; }
        public bool KierunekDoPrzodu { get; private set; }
        public List<Pasazer> Pasazerowie { get; } = new();
        public int Pojemnosc { get; } = 20;

        public Pojazd(string id, Linia linia, bool kierunek, int startIndex)
        {
            Id = id;
            Linia = linia;
            KierunekDoPrzodu = kierunek;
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
            Przystanek pr = Linia.Przystanki[AktualnyPrzystanekIndex];

            bool koniec = AktualnyPrzystanekIndex == 0 ||
                          AktualnyPrzystanekIndex == Linia.Przystanki.Count - 1;

            if (koniec)
                Pasazerowie.Clear();
            else
                Pasazerowie.RemoveAll(p => p.Cel == pr);

            if (koniec) return;

            while (Pasazerowie.Count < Pojemnosc && pr.Czekajacy.Count > 0)
            {
                Pasazer pas = pr.Czekajacy.Peek();
                int idx = Linia.Przystanki.IndexOf(pas.Cel);

                if ((KierunekDoPrzodu && idx > AktualnyPrzystanekIndex) ||
                    (!KierunekDoPrzodu && idx < AktualnyPrzystanekIndex))
                    Pasazerowie.Add(pr.Czekajacy.Dequeue());
                else
                    break;
            }
        }

        public string Status()
        {
            Przystanek pr = Linia.Przystanki[AktualnyPrzystanekIndex];
            return
                $"[{Id,3}] " +
                $"Linia {Linia.Numer,-4} | " +
                $"{pr.Nazwa,-20} | " +
                $"{Pasazerowie.Count,3}/{Pojemnosc,-3} | " +
                $"{(KierunekDoPrzodu ? "→" : "←"),1} | " +
                $"{MinutyDoNastepnego,3} min";
        }
    }

    class Symulator
    {
        public int Czas { get; private set; }
        private readonly List<Pojazd> pojazdy = new();
        private readonly Random rand = new();

        public List<Linia> Linie { get; } = new();
        public List<Przystanek> WszystkiePrzystanki { get; } = new();

        public void DodajLinie(Linia l) => Linie.Add(l);
        public void DodajPojazd(Pojazd p) => pojazdy.Add(p);

        public void Tick()
        {
            Czas++;
            LosujPasazerow();
            foreach (var p in pojazdy) p.Tick();
        }

        private void LosujPasazerow()
        {
            foreach (var pr in WszystkiePrzystanki)
                if (rand.NextDouble() < 0.4 && WszystkiePrzystanki.Count > 1)
                    pr.Czekajacy.Enqueue(
                        new Pasazer(WszystkiePrzystanki.Where(x => x != pr).OrderBy(x => rand.Next()).First())
                    );
        }

        public void DodajNowaLinie()
        {
            Console.Clear();
            Console.WriteLine("=== Dodawanie nowej linii ===\n");

            Console.Write("Numer linii: ");
            string numer = Console.ReadLine();

            Console.Write("Czas między przystankami (min): ");
            if (!int.TryParse(Console.ReadLine(), out int czas)) return;

            List<Przystanek> przystanki = new();

            while (true)
            {
                Console.Write("Nazwa przystanku (ENTER = koniec): ");
                string nazwa = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(nazwa)) break;

                Przystanek p = new Przystanek(nazwa);
                przystanki.Add(p);
                WszystkiePrzystanki.Add(p);
            }

            if (przystanki.Count < 2) return;

            Linia linia = new Linia(numer, przystanki, czas);
            DodajLinie(linia);

            DodajPojazd(new Pojazd($"{numer}-1", linia, true, 0));
            DodajPojazd(new Pojazd($"{numer}-2", linia, false, linia.Przystanki.Count - 1));

            Console.WriteLine("\nLinia dodana!");
            Console.ReadKey();
        }

        public void WyswietlStan()
        {
            Console.Clear();
            Console.WriteLine("\nENTER – minuta | L – nowa linia | Q – wyjście");
            Console.WriteLine($"Czas: {Czas} min\n");
            foreach (var p in pojazdy)
                Console.WriteLine(p.Status());
        }
    }

    class Program
    {
        static void Main()
        {
            Symulator sim = new();

            sim.DodajNowaLinie();

            while (true)
            {
                sim.WyswietlStan();
                var key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Q) break;
                if (key.Key == ConsoleKey.Enter) sim.Tick();
                if (key.Key == ConsoleKey.L) sim.DodajNowaLinie();
            }
        }
    }
}

