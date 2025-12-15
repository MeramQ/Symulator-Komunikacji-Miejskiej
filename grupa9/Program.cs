using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace KomunikacjaMiejskaSim
{
    class Przystanek
    {
        public string Nazwa { get; }
        public Przystanek(string nazwa) => Nazwa = nazwa;
        public override string ToString() => Nazwa;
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

        public Pojazd(string id, Linia linia)
        {
            Id = id;
            Linia = linia;
            AktualnyPrzystanekIndex = 0;
            MinutyDoNastepnego = linia.CzasMiedzyPrzystankami;
        }

        public void Tick()
        {
            MinutyDoNastepnego--;
            if (MinutyDoNastepnego <= 0)
            {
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
                    KierunekDoPrzodu = false;
            }
            else
            {
                if (AktualnyPrzystanekIndex > 0)
                    AktualnyPrzystanekIndex--;
                else
                    KierunekDoPrzodu = true;
            }
        }

        public string Status()
        {
            var przystanek = Linia.Przystanki[AktualnyPrzystanekIndex];
            return $"Pojazd {Id} | Linia {Linia.Numer} | Przystanek: {przystanek} | Do następnego przystanku: {MinutyDoNastepnego} min";
        }
    }


    class Symulator
    {
        public int Czas { get; private set; } = 0;
        private readonly List<Pojazd> pojazdy = new();

        public void DodajPojazd(Pojazd p) => pojazdy.Add(p);

        public void Tick()
        {
            Czas++;
            foreach (var p in pojazdy)
                p.Tick();
        }

        public void WyswietlStan()
        {
            Console.Clear();
            Console.WriteLine($"Czas symulacji: {Czas} min\n");
            foreach (var p in pojazdy)
                Console.WriteLine(p.Status());
        }
    }


    class Program
    {
        static void Main()
        {
            var p1 = new Przystanek("Dworzec Główny");
            var p2 = new Przystanek("Stare Miasto");
            var p3 = new Przystanek("Centrum");
            var p4 = new Przystanek("Szpital");
            var p5 = new Przystanek("Uniwersytet");
            var p6 = new Przystanek("Galeria");
            var p7 = new Przystanek("Osiedle Północ");
            var p8 = new Przystanek("Osiedle Południe");
            var p9 = new Przystanek("Park Miejski");

            
            var linia1 = new Linia("1", new List<Przystanek> { p1, p2, p3, p4, p7 }, 3);
            var linia2 = new Linia("2", new List<Przystanek> { p8, p3, p6, p5 }, 4);
            var linia3 = new Linia("3", new List<Przystanek> { p1, p9, p3, p6 }, 2);

            
            var autobus1 = new Pojazd("A1", linia1);
            var autobus2 = new Pojazd("A2", linia1);
            var autobus3 = new Pojazd("B1", linia2);
            var autobus4 = new Pojazd("C1", linia3);

            
            var sim = new Symulator();
            sim.DodajPojazd(autobus1);
            sim.DodajPojazd(autobus2);
            sim.DodajPojazd(autobus3);
            sim.DodajPojazd(autobus4);

            Console.WriteLine("Konsolowy symulator komunikacji miejskiej");
            Console.WriteLine("ENTER – kolejna minuta | Q – wyjście");

            while (true)
            {
                sim.WyswietlStan();
                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Q) break;
                if (key.Key == ConsoleKey.Enter)
                    sim.Tick();
            }
        }
    }
}
