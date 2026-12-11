namespace VhsKursverwaltung
{
    public class Teilnehmer
    {
        public int Id { get; set; }
        public string Vorname { get; set; } = "";
        public string Nachname { get; set; } = "";
        public string Email { get; set; } = "";
        public bool IstStudent { get; set; }

        public string VollerName => $"{Vorname} {Nachname}";
    }
}