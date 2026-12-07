# TechnoCurve

A full-stack e-commerce platform for selling **digital products**, built with ASP.NET Core Web API and Angular, following Clean Architecture on both the backend and the frontend.

> **Status:** Core features are complete. Payment integration is currently in progress.

<!-- TODO: add a screenshot or GIF of the shop page here -->
<!-- ![TechnoCurve preview](docs/preview.png) -->

---

## 1. About the Project

### The problem

Selling digital products online usually means stitching together several tools: one for the storefront, one for accounts, one for orders, and manual checks for security. Small sellers end up with weak authentication, no protection against abuse, and no visibility into their orders.

### The solution

TechnoCurve is a single platform that gives a digital-product store:

- Secure accounts (registration, email activation, login, role-based access)
- A fast, searchable, filterable product catalog
- Order creation and order tracking
- Product ratings from customers
- Built-in protection against common web attacks and API abuse

### Key features

- **Authentication and Authorization:** JWT stored in HttpOnly cookies, role-based access, email account activation
- **Security:** rate limiting, input validation, XSS protection, route guards on the client
- **Catalog:** server-side pagination, sorting, filtering, and debounced search
- **Orders:** order placement and tracking
- **Ratings:** customers can rate products
- **Payments:** in progress

---

## 2. Tech Stack

### Backend

| Technology | Version |
|---|---|
| ASP.NET Core Web API | `<.NET 8>` |
| Entity Framework Core | `latest` |
| SQL Server | `latest` |
| AutoMapper | `latest` |
| Architecture | Clean Architecture (Core / Infrastructure / API) |

### Frontend

| Technology | Version |
|---|---|
| Angular | `latest` |
| NgRx (state management) | `latest` |
| Angular Signals | built-in |
| Bootstrap | `<version>` |
| Angular UI library | `latest` |
| TypeScript | `latest` |
| Architecture | Clean Architecture (core / shared / features) |

> Replace each `latest` with the exact version from your `.csproj` and `package.json`.

---

## 3. Prerequisites

Make sure these are installed before running the project:

- [.NET SDK](https://dotnet.microsoft.com/download) `8`
- [Node.js](https://nodejs.org/) `latest` and npm
- [Angular CLI](https://angular.dev/tools/cli) `latest`
- SQL Server (LocalDB, Express, or full) and optionally SQL Server Management Studio
- Git
- An SMTP account for sending activation emails (e.g. Gmail app password, Mailtrap)

---

## 4. Installation and Running

### 1) Clone the repository

```bash
git clone <your-repo-url>
cd TechnoCurve
```

### 2) Configure the backend

Set the required settings (see section 5) using User Secrets or `appsettings.Development.json`.

### 3) Create the database

```bash
cd TechnoCurveAPI
dotnet ef database update
```

> If you use a separate Infrastructure project for migrations, add
> `--project TechnoCurveInfrastructure --startup-project TechnoCurveAPI`.

### 4) Run the API

```bash
dotnet run --project TechnoCurveAPI
```

The API runs on `https://localhost:<port>` (check `Properties/launchSettings.json`).

### 5) Run the frontend

```bash
cd <frontend-folder>
npm install
ng serve
```

The app runs on `http://localhost:4200`.

> Make sure the API URL in the Angular environment file matches the port your API uses, and that CORS on the API allows `http://localhost:4200`.

---

## 5. Environment Variables and Configuration

**Never commit real secrets.** Use [.NET User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) for local development:

```bash
dotnet user-secrets init --project TechnoCurveAPI
dotnet user-secrets set "Jwt:Key" "<a-long-random-secret>" --project TechnoCurveAPI
```

Example `appsettings.json` structure (placeholders only):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=<server>;Database=TechnoCurve;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "<secret>",
    "Issuer": "<issuer>",
    "Audience": "<audience>",
    "ExpiryMinutes": 60
  },
  "Email": {
    "Host": "<smtp-host>",
    "Port": 587,
    "Username": "<smtp-user>",
    "Password": "<smtp-password>",
    "From": "<sender-address>"
  },
  "Uploads": {
    "RootPath": "C:\\TechnoCurveData\\Images"
  }
}
```

| Setting | Purpose |
|---|---|
| `ConnectionStrings:DefaultConnection` | SQL Server connection |
| `Jwt:*` | Token signing and validation |
| `Email:*` | SMTP for account activation emails |
| `Uploads:RootPath` | Folder where uploaded images are stored (outside the project) |

> Adjust the keys above to match the names your code actually reads.

Frontend: set the API base URL in `src/environments/environment.ts`.

---

## 6. Usage and Main Features

1. **Register** a new account, then **activate** it using the link sent to your email.
2. **Log in.** A JWT is issued and stored in an HttpOnly cookie.
3. **Browse the shop:** search (debounced), filter by category, sort by name or price, and page through results.
4. **View a product** and read or leave a rating.
5. **Place an order** and follow its status from your orders page.
6. **Admin area** (role-protected): manage products, categories, and images.

Protected pages are guarded on the client, and every protected endpoint is authorized on the server.

---

## Architecture

```
Backend                          Frontend
TechnoCurveAPI          (API)    core/      (services, guards, interceptors)
TechnoCurveCore         (domain) shared/    (models, reusable components)
TechnoCurveInfrastructure (data) features/  (shop, account, orders, ...)
```

<!-- TODO: add an architecture diagram -->

## Roadmap

- [ ] Payment integration
- [ ] Automated tests
- [ ] Live deployment

## Author

**Ahmed** : [GitHub]([<your-profile-link>](https://github.com/ahmedaldarabee)) | [LinkedIn]([<your-linkedin-link>](https://www.linkedin.com/in/ahmed-al-darabee/))
