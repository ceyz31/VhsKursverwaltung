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
    }
}