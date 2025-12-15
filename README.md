# Biblioteka API

Proste API REST do zarządzania biblioteką z trzema głównymi encjami: Autorzy, Książki i Egzemplarze, zbudowane w ASP.NET Core.

## Wymagania

- .NET 9.0 SDK
- PostgreSQL (lokalnie lub zdalnie)

## Konfiguracja

### 1. Baza danych PostgreSQL

Upewnij się, że PostgreSQL jest uruchomiony i skonfiguruj connection string w pliku `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=biblioteka_db;Username=postgres;Password=postgres"
  }
}
```

Dostosuj parametry połączenia do swojej konfiguracji PostgreSQL.

## Uruchomienie

### 1. Przywróć pakiety NuGet

```bash
dotnet restore
```

### 2. Utwórz migracje (jeśli jeszcze nie istnieją)

```bash
cd biblioteka-api
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 3. Uruchom aplikację

```bash
dotnet run --project biblioteka-api
```

Aplikacja będzie dostępna pod adresami:

- HTTPS: `https://localhost:7250`
- HTTP: `http://localhost:5200`

Porty mogą się różnić w zależności od konfiguracji w `launchSettings.json`.

## Endpointy API

### Autorzy (`/authors`)

- `GET /authors` - Pobierz wszystkich autorów
- `GET /authors/{id}` - Pobierz autora po ID
- `POST /authors` - Utwórz nowego autora
  ```json
  {
    "first_name": "Adam",
    "last_name": "Mickiewicz"
  }
  ```
- `PUT /authors/{id}` - Zaktualizuj autora (zwraca 204 No Content)
  ```json
  {
    "id": 1,
    "first_name": "Adam",
    "last_name": "Mickiewicz"
  }
  ```
- `DELETE /authors/{id}` - Usuń autora (zwraca 204 No Content)

**Walidacja:**

- `first_name` i `last_name` są wymagane i nie mogą być puste
- Maksymalna długość: 255 znaków

### Książki (`/books`)

- `GET /books` - Pobierz wszystkie książki
  - Opcjonalny parametr query: `?authorId={id}` - filtruj po ID autora
- `GET /books/{id}` - Pobierz książkę po ID
- `POST /books` - Utwórz nową książkę
  ```json
  {
    "title": "Pan Tadeusz",
    "year": 1834,
    "authorId": 1
  }
  ```
- `PUT /books/{id}` - Zaktualizuj książkę (zwraca 204 No Content)
  ```json
  {
    "id": 1,
    "title": "Pan Tadeusz",
    "year": 1834,
    "authorId": 1
  }
  ```
- `DELETE /books/{id}` - Usuń książkę (zwraca 204 No Content)

**Walidacja:**

- `title` jest wymagane i nie może być puste
- `year` musi być nieujemne (>= 0)
- `authorId` jest wymagane i musi wskazywać na istniejącego autora
- Maksymalna długość tytułu: 500 znaków

### Egzemplarze (`/copies`)

- `GET /copies` - Pobierz wszystkie egzemplarze
- `GET /copies/{id}` - Pobierz egzemplarz po ID
- `POST /copies` - Utwórz nowy egzemplarz
  ```json
  {
    "bookId": 1
  }
  ```
- `PUT /copies/{id}` - Zaktualizuj egzemplarz (zwraca 204 No Content)
  ```json
  {
    "id": 1,
    "bookId": 1
  }
  ```
- `DELETE /copies/{id}` - Usuń egzemplarz (zwraca 204 No Content)

**Walidacja:**

- `bookId` jest wymagane i musi wskazywać na istniejącą książkę

## Format odpowiedzi

API używa następujących konwencji nazewnictwa JSON:

- Właściwości zagnieżdżonych obiektów używają `snake_case` (np. `first_name`, `last_name`)
- Właściwości relacji używają `camelCase` (np. `authorId`, `bookId`)

### Przykładowe odpowiedzi

**Autor:**

```json
{
  "id": 1,
  "first_name": "Adam",
  "last_name": "Mickiewicz"
}
```

**Książka:**

```json
{
  "id": 1,
  "title": "Pan Tadeusz",
  "year": 1834,
  "author": {
    "id": 1,
    "first_name": "Adam",
    "last_name": "Mickiewicz"
  }
}
```

**Egzemplarz:**

```json
{
  "id": 1,
  "book": {
    "id": 1,
    "title": "Pan Tadeusz",
    "year": 1834,
    "author": {
      "id": 1,
      "first_name": "Adam",
      "last_name": "Mickiewicz"
    }
  }
}
```

## Kody statusu HTTP

- `200 OK` - Sukces (GET)
- `201 Created` - Zasób utworzony (POST)
- `204 No Content` - Sukces bez zawartości (PUT, DELETE)
- `400 Bad Request` - Błąd walidacji
- `404 Not Found` - Zasób nie znaleziony

## Testy

Testy jednostkowe API znajdują się w pliku HTML i są dostępne przez przeglądarkę:

**URL testów:** `http://localhost:5200/tests/index.html`

Port może się różnić - sprawdź w konsoli po uruchomieniu aplikacji, na jakim porcie działa serwer HTTP.

### Wyniki testów

![Wyniki testów API](docs/tests.png)

Wszystkie testy przechodzą pomyślnie! ✅

## Technologie

- **ASP.NET Core 9.0** - Framework webowy
- **Entity Framework Core** - ORM
- **PostgreSQL** - Baza danych
- **System.Text.Json** - Serializacja JSON

## Relacje między encjami

- **Autor → Książki**: Jeden autor może mieć wiele książek (1:N)
- **Książka → Egzemplarze**: Jedna książka może mieć wiele egzemplarzy (1:N)
- **Książka → Autor**: Każda książka ma jednego autora (N:1)
