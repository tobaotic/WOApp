# WOApp - Rješenje zadatka

Ovaj repozitorij sadrži rješenje za zadatak izrade web aplikacije za upravljanje partnerima osiguravajućeg društva.

## Struktura projekta

Projekt je podijeljen u tri glavne cjeline:

*   `./WOAPI/` - Backend REST API servis, razvijen u **C#** koristeći .NET framework.
*   `./woweb/` - Frontend aplikacija, razvijena korištenjem **React JS** biblioteke.
*   `./Extras/` - Mapa koja sadrži dodatne materijale:
    *   `video-prikaz-web-app.mp4` - Video demonstracija rada aplikacije.
    *   `zadatak_sustav_garaza.docx` - Analiza i prijedlog arhitekture za "Zadatak 2".

## Pokretanje aplikacije

Potrebno je pokrenuti oba dijela aplikacije (backend i frontend) zasebno.

### 1. Backend (REST API)

Backend servis pokreće se iz `WOAPI` direktorija.

```bash
# Pozicionirajte se u direktorij
cd WOAPI

# Pokrenite servis
dotnet run
```

Servis će biti dostupan na adresi **https://localhost:7297**.

### 2. Frontend (React aplikacija)

Frontend aplikacija pokreće se iz `woweb` direktorija.

```bash
# Pozicionirajte se u direktorij
cd woweb

# Instalirajte potrebne ovisnosti (samo pri prvom pokretanju)
npm install

# Pokrenite aplikaciju
npm start
```

Aplikacija će se automatski otvoriti u web pregledniku na adresi **http://localhost:3000**.
