# Aandelenmarkt Applicatie

Een webapplicatie waarmee gebruikers een account kunnen aanmaken om
live aandelendata te bekijken en aandelen te kopen en verkopen.
Gebouwd als persoonlijk project tijdens het 2de semester van mijn
opleiding ICT - Software Development.

---

## Functionaliteiten

### Gebruiker
- Account aanmaken en inloggen
- Live koersen bekijken van aandelen
- Aandelen kopen en verkopen
- Grafische weergave van aandelenkoersen

### Admin
- Eenvoudig aandelen toevoegen via een ticker symbool (bijv. `AAPL` voor Apple)

---

## Technologieën

| Onderdeel | Technologie |
|---|---|
| Framework | .NET Core MVC |
| Database | MySQL via XAMPP (lokaal) |
| Grafieken | Chart.js |
| Aandelendata | AlphaVantage API (gratis tier) |
| Architectuur | 3-lagen structuur |

---

## Architectuur

Het project is opgebouwd volgens de **3-lagen structuur**:

- **Presentatielaag** — MVC Views, gebruikersinterface
- **Businesslaag** — logica rondom kopen, verkopen en dataverwerking
- **Datalaag** — communicatie met de database en de externe API

---

## Opmerkingen

- De aandelendata is **real-time** maar kan enkele minuten achterlopen
  door de limieten van de gratis AlphaVantage API
- De database draait **lokaal via XAMPP** — er is geen gehoste versie

---

## Lokaal opstarten

1. Installeer [XAMPP](https://www.apachefriends.org/) en start MySQL
2. Importeer het meegeleverde `.sql` bestand in phpMyAdmin
3. Voeg jouw AlphaVantage API-sleutel toe in `appsettings.json`:
```json
   "AlphaVantage": {
     "ApiKey": "JOUW_API_KEY"
   }
```
---

## Over dit project

Gemaakt door Jorn van den Maagdenberg als persoonlijk project in semester 2
van de opleiding ICT aan Fontys Eindhoven.
