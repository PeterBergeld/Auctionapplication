# Simple Auctions – krav och API

## Kravanalys

| Krav | Vad som behövs | Implementerat |
|---|---|---|
| Logga in och ut | Hashat lösenord, identifiering med användarnamn, serverlagrad session, logout | `POST/GET/DELETE /api/auth/login` |
| Lista och sortera auktioner | Start/sluttid, pris och status samt sorteringsval | `GET /api/auctions?sort=ending` m.fl. |
| Enskild auktion med budhistorik | Auktionens data, bud ordnade högst först, vinnare när avslutad | `GET /api/auctions/{id}` |
| Filtrera kategori/status | Kategorifält och status härledd från tid eller avbruten | `?category=...&status=active` |
| Skapa auktion | Namn, beskrivning, kategori, startpris, start- och sluttid | `POST /api/auctions` (inloggning krävs) |
| Egna auktioner | Seller-id på auktionen och status | `GET /api/auctions/mine` |
| Lägga bud | Inloggning, giltig status/tid och belopp över startpris/högsta bud | `POST /api/auctions/{id}/bids` |
| Status och vinnare | Status räknas med UTC; högsta giltiga bud visas som vinnare efter slut | Listning och detaljvy |
| Auktioner jag budat i | Distinkt urval via bid buyer-id | `GET /api/auctions/bid-on` |
| Adminåtgärd | Databasflagga `is_admin`; avbryt auktion endpoint kontrollerar aktuell användare | `POST /api/auctions/{id}/cancel` |

## Databas

Kör `Database/script.sql` mot MySQL 8.4 eller senare. Skriptet skapar tabeller om de saknas och använder en metadata-kontrollerad uppgradering för att lägga till nya kolumner till äldre tabeller utan att radera data. Gamla konton får `username = NULL` och kan fortfarande logga in med e-post tills ett användarnamn sätts. Nya registreringar måste ange både `username`, `email` och `password`.

För en befintlig Docker-databas räcker det inte att starta om containern: MySQL kör filer i `/docker-entrypoint-initdb.d` endast när datavolymen skapas första gången. Kör därför skriptet manuellt mot den befintliga databasen, exempelvis med en SQL-klient ansluten till `localhost:3307`. Ta inte bort `mysql_data` för att uppgradera, eftersom det raderar data.

För att markera administratör, kör följande som databasadministratör och byt användarnamnet:

```sql
UPDATE users SET is_admin = TRUE WHERE username = 'admin';
```

## Körning med Docker Compose

Sätt privata `MYSQL_PASSWORD` och `MYSQL_ROOT_PASSWORD` i lokal `.env` (inte i Git) och kör:

```powershell
docker compose up --build -d
docker compose ps
docker compose logs api
docker compose down
```

API är `http://localhost:5000`; MySQL från värddatorn on `localhost:3307`. Om port 5000 eller 3307 redan används, Compose kan inte binda porten. Kontrollera `docker compose ps` och välj/stoppa processen som äger porten, eller ändra vänstersidan i Compose-portmappningen.

### Codex help

Layer 1 Step 1:The port change

We had an conflict were in the data serialization language (yaml) we had 3306:3306. The change allows windows/host port mapping localhost:3307 so docker can publish its MySQL container on that port. Establishing that the database isn't only accessible inside Docker. Eventually i had to do this manualy

Step 2 DTOs :
This tells c# that this type belongs to the DTO(Data Transfer Object)
We swappaed email into username, a more viable option in a interface environment.
"Username or email" which is a commonly used interface but not necessarily restricted too that environment. // observation over a potential improvement , more inspection needed before implementation.

Step 3 Authendpoints :
The login parameter Email changes too Username instead, the endpoint reads Username instead of Email now.





## Endpoints

Using the http://localhost:5001
to test out the different API endpoints
locally running API

| Metod | URL | Behörighet |
|---|---|---|
| POST | `/api/users` | Publik registrering |
| GET | `/api/users/{id}` | Inloggad, endast egen användare |
| POST | `/api/auth/login` | Publik inloggning |
| GET | `/api/auth/login` | Inloggad sessionskontroll |
| DELETE | `/api/auth/login` | Logga ut |
| GET | `/api/auctions?category=&status=&sort=` | Publik |
| GET | `/api/auctions/{id}` | Publik, inkluderar budhistorik/resultat |
| POST | `/api/auctions` | Inloggad |
| GET | `/api/auctions/mine` | Inloggad |
| GET | `/api/auctions/bid-on` | Inloggad |
| GET | `/api/auctions/{id}/bids` | Publik |
| POST | `/api/auctions/{id}/bids` | Inloggad |
| POST | `/api/auctions/{id}/cancel` | Admin |

Tillåtna `status`: `active`, `scheduled`, `ended`, `cancelled`. Tillåtna `sort`: `ending`, `newest`, `price_asc`, `price_desc`, `status` (standard är `newest`). `active` betyder att starttiden passerat, sluttiden inte passerat och auktionen inte avbrutits. Auktioner med lika bud rankas efter senast insatt bud. Startpriset är lägsta accepterade bud; högsta bud vinner när auktionen avslutats. En avbruten auktion redovisas som avslutad med högsta bud som eventuell vinnare.

### Exempel

Registrera:

```json
{ "username": "alex", "email": "alex@example.test", "password": "DemoPassword123!" }
```

Logga in (skicka och behåll session-cookie):

```json
{ "username": "alex", "password": "DemoPassword123!" }
```

Skapa auktion:

```json
{
  "name": "En gammal synt",
  "description": "Fungerar, mindre bruksspår.",
  "category": "Musik",
  "startPrice": 100.00,
  "startTime": "2030-01-01T12:00:00Z",
  "endTime": "2030-01-08T12:00:00Z"
}
```

Bud:

```json
{ "amount": 125.00 }
```

Alla tider lagras och jämförs i UTC. Sessionscookien är HttpOnly och 30 minuter lång; en omstart av API:t rensar minnessessioner. Administratör behörighet tilldelas endast direkt i databasen, aldrig via publik registrering. Funktionerna utgör en kursprojektbas; sessionslagring, CSRF-skydd och inloggningsbegränsning behöver stärkas innan produktion.


Confirmed the root cause: the project has a UserSecretsId, and a local User Secret defines ConnectionStrings:AuctionDatabase with port 3306. In Development, User Secrets override appsettings.Development.json, so the JSON file’s 3307 value never took effect. I’ll update the local secret to use 3307, remove the password-bearing Development JSON from the project, and correct the setup instructions; the Compose connection remains as-is.


Recording potential improvements //
Usernsame and email options for the login DTOs. Observation over a potential improvement , more inspection needed before implementation.
Now the endpoint just reads Username, Password.

1. the 254 in username is oddly specific and quite large number for a username. Change that into a smaller amount. Before implementation look up the required assigment points and rules.
2. A message explitly naming whats missing in the login data provided.
As of now it returns a generic message for all validation failures.
example:
  return Results.BadRequest(new { message = "Username is required." });

if (string.IsNullOrEmpty(data.Password))
    return Results.BadRequest(new { message = "Password is required." });

if (data.Username.Length > 254)
    return Results.BadRequest(new { message = "Username is too long." });

if (data.Password.Length > 128)
    return Results.BadRequest(new { message = "Password is too long." });


2. AuthEndPoints
Now the endpoint just reads Username, Password.
Improvment would be to use both Username or Email. Obeservation needed
