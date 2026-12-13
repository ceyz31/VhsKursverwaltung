using Microsoft.Data.Sqlite;

namespace VhsKursverwaltung
{
    public class  Datenbank
    {
        private const string Verbindungstext = "Data Source=vhs.db";
        
        public void TabellenAnlegen()
        {
            using var verbindung = new SqliteConnection(Verbindungstext);
            verbindung.Open();

            var befehl = verbindung.CreateCommand();
            befehl.CommandText = @"
                CREATE TABLE IF NOT EXISTS Kurse (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Titel TEXT NOT NULL,
                    Datum TEXT NOT NULL,
                    Preis REAL NOT NULL,
                    MaxTeilnehmer INTEGER NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Teilnehmer (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Vorname TEXT NOT NULL,
                    Nachname TEXT NOT NULL,
                    Email TEXT NOT NULL,
                    IstStudent INTEGER NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Anmeldungen (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    KursId INTEGER NOT NULL,
                    TeilnehmerId INTEGER NOT NULL,
                    AngemeldetAm TEXT NOT NULL,
                    FOREIGN KEY (KursId) REFERENCES Kurse(Id),
                    FOREIGN KEY (TeilnehmerId) REFERENCES Teilnehmer(Id)
                );";

            befehl.ExecuteNonQuery();
        }

        public int KursSpeichern(Kurs kurs)
        {
            using var verbindung = new SqliteConnection(Verbindungstext);
            verbindung.Open();

            var befehl = verbindung.CreateCommand();
            befehl.CommandText = @"
                INSERT INTO Kurse (Titel, Datum, Preis, MaxTeilnehmer)
                VALUES ($titel, $datum, $preis, $max);
                SELECT last_insert_rowid();";

            befehl.Parameters.AddWithValue("$titel", kurs.Titel);
            befehl.Parameters.AddWithValue("$datum", kurs.Datum.ToString("yyyy-MM-dd"));
            befehl.Parameters.AddWithValue("$preis", kurs.Preis);
            befehl.Parameters.AddWithValue("$max", kurs.MaxTeilnehmer);

            return Convert.ToInt32(befehl.ExecuteScalar());

        }

        public List<Kurs> AlleKurseLaden()
        {
            var kurse = new List<Kurs>();

            using var verbindung = new SqliteConnection(Verbindungstext);
            verbindung.Open();

            var befehl = verbindung.CreateCommand();
            befehl.CommandText = "SELECT Id, Titel, Datum, Preis, MaxTeilnehmer FROM Kurse ORDER BY Id";

            using var leser = befehl.ExecuteReader();
            while (leser.Read())
            {
                kurse.Add(new Kurs
                {
                    Id = leser.GetInt32(0),
                    Titel = leser.GetString(1),
                    Datum = DateTime.Parse(leser.GetString(2)),
                    Preis = leser.GetDecimal(3),
                    MaxTeilnehmer = leser.GetInt32(4)
                });
            }

            return kurse;

        }
        public void KursLoeschen(int id)
        {
            using var verbindung = new SqliteConnection(Verbindungstext);
            verbindung.Open();

            var befehl = verbindung.CreateCommand();
            befehl.CommandText = "DELETE FROM Kurse WHERE Id = $id;";
            befehl.Parameters.AddWithValue("$id", id);

            befehl.ExecuteNonQuery();
        }

        public void KursAktualisieren(Kurs kurs)
        {
            using var verbindung = new SqliteConnection(Verbindungstext);
            verbindung.Open();

            var befehl = verbindung.CreateCommand();
            befehl.CommandText = @"
                UPDATE Kurse
                SET Titel = $titel, Datum = $datum, Preis = $preis, MaxTeilnehmer = $max
                WHERE Id = $id;";

            befehl.Parameters.AddWithValue("$titel", kurs.Titel);
            befehl.Parameters.AddWithValue("$datum", kurs.Datum.ToString("yyyy-MM-dd"));
            befehl.Parameters.AddWithValue("$preis", kurs.Preis);
            befehl.Parameters.AddWithValue("$max", kurs.MaxTeilnehmer);
            befehl.Parameters.AddWithValue("$id", kurs.Id);

            befehl.ExecuteNonQuery();
        }
    }
}