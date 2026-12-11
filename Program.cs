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


            var teilnehmerliste = new List<Teilnehmer>
            {
                new Teilnehmer{ Id = 1, Vorname = "Anna", Nachname = "Schmidt", Email = "anna@example.de", IstStudent = true },
                new Teilnehmer{ Id = 2, Vorname = "Mehmet", Nachname = "Yilmaz", Email = "mehmet@example.de" },
                new Teilnehmer{ Id = 3, Vorname = "Lisa", Nachname = "Weber", Email = "lisa@example.de", IstStudent = true }
            };

            Console.WriteLine($"Anzahl Teilnehmer: {teilnehmerliste.Count}");

            foreach (var t in teilnehmerliste)
            {
                string status = t.IstStudent ? "Student" : "regulär";
                Console.WriteLine($"- {t.VollerName} ({status})");
            }
        }
    }
}