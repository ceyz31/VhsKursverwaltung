namespace VhsKursverwaltung 
{
    public class Kurs {
        public int Id { get; set; }
        public string Titel { get; set; } = "";
        public DateTime Datum { get; set; }
        public decimal Preis { get; set; }
        public int MaxTeilnehmer { get; set; }

    }
}