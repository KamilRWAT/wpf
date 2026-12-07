using System;
using System.Collections.Generic;
using System.Text;

namespace wpfPodstawy
{
    public class Sportowiec
    {
        private static int Liczba_Sportowców = 0;
        private string imie;

        public string Imie
        {
            get { return imie; }
            set { imie = value; }
        }

        public string Nazwisko { get; set; }
        public int Rok_Urodzenia { get; set; }
        public double Wynagrodzenie { get; set; }

        public string PelnaNazwa => $"{Imie} {Nazwisko}";

        public Sportowiec()
        {
            DodajSportowca();
        }
        public Sportowiec(string imie, string nazwisko, int rok_Urodzenia, double wynagrodzenie)
        {
            Imie = imie;
            Nazwisko = nazwisko;
            Rok_Urodzenia = rok_Urodzenia;
            Wynagrodzenie = wynagrodzenie;
            DodajSportowca();
        }

        public void ImieNazwisko()
        {
            Console.WriteLine($"Sportowiec ma na imie {Imie} i na nazwisko {Nazwisko}");
        }

        public double ObliczWiek()
        {
            int aktualnyRok = DateTime.Now.Year;
            return aktualnyRok - Rok_Urodzenia;
        }
        public static void DodajSportowca()
        {
            Liczba_Sportowców++;
        }
        public static void WyswietlLiczbeSportowców()
        {
            Console.WriteLine($"Liczba sportowców wynosi {Liczba_Sportowców}");
        }
        public double ObliczWynagrodzeniePoPodatku()
        {
            if(Wynagrodzenie >=150000)
            {
                return Wynagrodzenie -=Wynagrodzenie * 0.32;
            }
            else
            {
                return Wynagrodzenie -= Wynagrodzenie * 0.18;
            }
        }

        public void Podwyzka(double kwota)
        {
            if(kwota>0) Wynagrodzenie += kwota;
            else Obnizka(kwota);
        }

        public void Obnizka(double kwota)
        {
            Wynagrodzenie += kwota;
        }
    }
}
