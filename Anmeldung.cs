namespace VhsKursverwaltung
{
    public class Anmeldung
    {
        public int Id { get; set; }
        public required Kurs Kurs { get; set; }
        public required Teilnehmer Teilnehmer { get; set; }
        public DateTime AngemeldetAm { get; set; } = DateTime.Now;
    }
}