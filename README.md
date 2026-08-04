# parser-api

## Uruchomienie

```bash
dotnet restore Parser/Parser.API
dotnet run --project Parser/Parser.API
```

API domyślnie startuje pod adresem `http://localhost:5293` (profil `http`) lub `https://localhost:7232` (profil `https`) — patrz [launchSettings.json](Parser/Parser.API/Properties/launchSettings.json).

W środowisku `Development` dostępny jest Swagger UI pod `/swagger`.

## Architektura

Rozwiązanie jest podzielone zgodnie z podejściem Clean Architecture:

- **Parser.Domain** — logika domenowa: agregat `Payload`, obiekt wyniku `ParseResponse`, wyjątki domenowe, enumy.
- **Parser.Application** — warstwa aplikacji oparta o MediatR: komenda `PayloadParseCommand` i jej handler, zwracające bezpośrednio domenowy `ParseResponse`.
- **Parser.API** — ASP.NET Core Web API: kontroler HTTP, middleware mapujący wyjątki domenowe na odpowiedzi 400, konfiguracja Swaggera.
- **Parser.Tests** — testy xUnit: jednostkowe dla `Payload` (dekodowanie, walidacja, parsowanie CSV/JSON i jego ścieżki błędów) oraz integracyjne dla endpointu (przez `WebApplicationFactory`).

## Wymagania

- .NET 8 SDK

## API

### `POST /api/v1/parse-content`

Parsuje zawartość zakodowaną w Base64 zgodnie z podanym typem.

**Request body:**

```json
{
  "type": "CSV",
  "content": "YmFzZTY0LWVuY29kZWQtc3RyaW5n"
}
```

- `type` — jeden z obsługiwanych typów: `CSV`, `INTERNAL_JSON` (wielkość liter nieistotna).
- `content` — treść zakodowana w Base64.

Przyjmujemy, że oba typy były standaryzowane w oparciu o podobną strukturę.
Po zdekodowaniu, `CSV` to zwykły tekst CSV (pierwszy wiersz = nagłówek)

```
col1,col2,col3,col4
11,12,13,14
21,22,23,24
31,32,33,34
```
, a `INTERNAL_JSON` to JSON w formacie:

```json
{
  "header": ["col1", "col2", "col3"],
  "body": [
   ["11", "12",  "13"],
    ["21", "22", "23"]
  ]
}
```

(ten sam kształt co CSV — nagłówek + wiersze pozycyjnych wartości — tylko zakodowany jako JSON).

**Odpowiedź sukcesu (`200 OK`):**

```json
{
  "status": "PARSED",
  "rows": 2,
  "content": [
    { "col1": "11", "col2": "12", "col3": "13" },
    { "col1": "21", "col2": "22", "col3": "23" }
  ]
}
```

**Odpowiedź błędu (`400 Bad Request`):**

Nieprawidłowy typ, niepoprawny Base64 lub niespójne dane (np. liczba kolumn w wierszu niezgodna z nagłówkiem, brakujący nagłówek, wadliwy JSON) zwracają:

```json
{
  "status": "FAILED",
  "rows": 0,
  "content": [],
  "errorMessage": "<opis błędu>"
}
```

Gotowe przykłady żądań (CSV i INTERNAL_JSON) znajdują się w [Parser.API.http](Parser/Parser.API/Parser.API.http).

## Testy

```bash
dotnet test
```

- `Parser.Tests/PayloadTests.cs` — testy jednostkowe: dekodowanie Base64, walidacja typu, oraz parsowanie CSV/JSON (happy path i typowe błędy strukturalne, np. niespójna liczba kolumn, wadliwy JSON).
- `Parser.Tests/ParserTests.cs` — testy integracyjne endpointu przez pełny pipeline HTTP: happy path CSV i INTERNAL_JSON, błędny typ, błędny Base64.
