# VHS-Kursverwaltung light

Lernprojekt zur Verwaltung von Kursen, Teilnehmern und Anmeldungen einer Volkshochschule – entwickelt im Rahmen meiner Umschulung zum Fachinformatiker für Anwendungsentwicklung.

## Technik
- C# / .NET (Konsolenanwendung)
- SQLite (Microsoft.Data.Sqlite)
- Git / GitHub

## Was schon funktioniert
- Klassen für Kurs, Teilnehmer und Anmeldung
- Datenbank mit drei Tabellen (Kurse, Teilnehmer, Anmeldungen) inkl. Fremdschlüsseln
- Kurse speichern, laden, ändern und löschen (CRUD)
- Parametrisierte SQL-Befehle (Schutz vor SQL-Injection)
- Abfragen mit LINQ (z. B. freie Plätze, Teilnehmer nach Typ)

## Als Nächstes
- Teilnehmer und Anmeldungen ebenfalls in der Datenbank speichern
- Abrechnung (Kursgebühren, Ermäßigung für Studierende)
- Einfache Benutzeroberfläche