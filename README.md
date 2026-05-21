# BookStoreAPI

A RESTful ASP.NET Core Web API for managing an online book store with full CRUD operations for books and authors, built with **Entity Framework Core** and **SQLite**.

[![.NET](https://img.shields.io/badge/.NET-8.0-blue)](https://dotnet.microsoft.com/)
[![SQLite](https://img.shields.io/badge/SQLite-3-green)](https://www.sqlite.org/)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

---

## Description

BookStoreAPI provides a complete backend for a book store application. It exposes RESTful endpoints to create, read, update, and delete books and authors. The API models a one-to-many relationship between authors and books, includes input validation, returns appropriate HTTP status codes, and uses attribute routing for clean, intuitive URLs. Built on **ASP.NET Core 8**, **Entity Framework Core**, and **SQLite**, the database is auto-created and seeded on first run.

---

## Features

- Full CRUD operations for **Books** and **Authors**
- RESTful API design using **attribute routing**
- One-to-Many relationship: each author has many books
- Input validation with meaningful error messages
- Proper HTTP status codes (`200`, `201`, `400`, `404`)
- SQLite database with auto-seeded sample data
- JSON responses with circular reference handling
- Clean separation of concerns (Models, Controllers, Data)

---

## Tech Stack

| Technology | Purpose |
|------------|---------|
| ASP.NET Core 8 | Web API Framework |
| Entity Framework Core | Object-Relational Mapper |
| SQLite | Lightweight database |
| Postman | API endpoint testing |
| Fiddler | HTTP traffic inspection and debugging |

---

## API Endpoints

### Books

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/books` | Get all books |
| GET | `/api/books/{id}` | Get a book by ID |
| POST | `/api/books` | Create a new book |
| PUT | `/api/books/{id}` | Update an existing book |
| DELETE | `/api/books/{id}` | Delete a book |

### Authors

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/authors` | Get all authors |
| GET | `/api/authors/{id}` | Get an author by ID |
| POST | `/api/authors` | Create a new author |
| PUT | `/api/authors/{id}` | Update an existing author |
| DELETE | `/api/authors/{id}` | Delete an author |
| GET | `/api/authors/{authorId}/books` | Get all books by an author |

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)

### Installation

```bash
# Clone the repository
git clone https://github.com/DibyaGit/WEBAPI-BookStoreAPI.git
cd WEBAPI-BookStoreAPI/BookStoreAPI

# Restore dependencies
dotnet restore

# Run the API
dotnet run
```

The API starts at `http://localhost:5000`. The SQLite database is created and seeded automatically on first run.

---

## Example Requests

### Create a New Book

```bash
curl -X POST http://localhost:5000/api/books \
  -H "Content-Type: application/json" \
  -d '{"title": "The Hobbit", "publicationYear": 1937, "authorId": 1}'
```

**Response (201 Created):**
```json
{
  "id": 4,
  "title": "The Hobbit",
  "publicationYear": 1937,
  "authorId": 1,
  "author": { "id": 1, "name": "J.K. Rowling" }
}
```

### Get All Books by an Author

```bash
curl -X GET http://localhost:5000/api/authors/1/books
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "title": "Harry Potter and the Sorcerer's Stone",
    "publicationYear": 1997,
    "authorId": 1,
    "author": { "id": 1, "name": "J.K. Rowling" }
  },
  {
    "id": 2,
    "title": "Harry Potter and the Chamber of Secrets",
    "publicationYear": 1998,
    "authorId": 1,
    "author": { "id": 1, "name": "J.K. Rowling" }
  }
]
```

---

## Testing

- **Postman**: Import the base URL `http://localhost:5000` and send requests to any endpoint. Verify status codes, response body format, and JSON structure.
- **Fiddler**: Configure Fiddler as a system proxy and use `localhost.:5000` (with trailing dot) in Postman URLs to capture and inspect HTTP traffic, headers, and payloads.

---

## Project Structure

```
BookStoreAPI/
├── Controllers/
│   ├── BooksController.cs
│   └── AuthorsController.cs
├── Models/
│   ├── Book.cs
│   └── Author.cs
├── Data/
│   └── BookStoreContext.cs
├── Program.cs
├── appsettings.json
├── BookStoreAPI.csproj
└── README.md
```

---

## Author

**DibyaGit**