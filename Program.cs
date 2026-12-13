namespace VhsKursverwaltung
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var datenbank = new Datenbank();
            datenbank.TabellenAnlegen();
            Console.WriteLine("Datenbank bereit.");

            Console.WriteLine("VHS-Kursverwaltung light");
            var kurs = new Kurs
            {
                Id = 1,
                Titel = "Python für Einsteiger",
                Datum = new DateTime(2027, 2, 1),
                Preis = 89.00m,
                MaxTeilnehmer = 12
            };

            kurs.Id = datenbank.KursSpeichern(kurs);
            Console.WriteLine($"Kurs in Datenbank gespeichert mit Id {kurs.Id}");

            foreach (var alterKurs in datenbank.AlleKurseLaden().Where(k => k.Id != kurs.Id))
            {
                datenbank.KursLoeschen(alterKurs.Id);
                Console.WriteLine($"Doppelten Kurs mit Id {alterKurs.Id} gelöscht");
            }

            kurs.Preis = 79.00m;
            kurs.MaxTeilnehmer = 15;
            datenbank.KursAktualisieren(kurs);
            Console.WriteLine($"Kurs {kurs.Id} geändert: neuer Preis {kurs.Preis:0.00} Euro, {kurs.MaxTeilnehmer} Plätze");

            var alleKurse = datenbank.AlleKurseLaden();
            Console.WriteLine($"Kurse in der Datenbank: {alleKurse.Count}");

            foreach (var k in alleKurse)
            {
                Console.WriteLine($" [{k.Id}] {k.Titel} am {k.Datum:dd.MM.yyyy} für {k.Preis:0.00} Euro");
            }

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


            var anmeldungen = new List<Anmeldung>();

            foreach (var t in teilnehmerliste)
            {
                anmeldungen.Add(new Anmeldung { Id = anmeldungen.Count + 1, Kurs = kurs, Teilnehmer = t });
            }

            int anzahlStudierende = anmeldungen.Count(a => a.Teilnehmer.IstStudent);
            int freiePlaetze = kurs.MaxTeilnehmer - anmeldungen.Count;

            var namenStudierende = anmeldungen
                .Where(a => a.Teilnehmer.IstStudent)
                .Select(a => a.Teilnehmer.VollerName);

            Console.WriteLine($"Anmeldungen für {kurs.Titel}: {anmeldungen.Count}");
            Console.WriteLine($"Davon Studierende: {anzahlStudierende} ({string.Join(", ", namenStudierende)})");
            Console.WriteLine($"Freie Plätze: {freiePlaetze}");
        }
    }
}