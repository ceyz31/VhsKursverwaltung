namespace VhsKursverwaltung
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("VHS-Kursverwaltung light");
            var kurs = new Kurs
            {
                Id = 1,
                Titel = "Python für Einsteiger",
                Datum = new DateTime(2027, 2, 1),
                Preis = 89.00m,
                MaxTeilnehmer = 12
            };

            Console.WriteLine($"{kurs.Titel} am {kurs.Datum:dd.MM.yyyy} für {kurs.Preis} Euro");
        }
    }
}