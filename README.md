# CoffeeNChill Canteen Management System

A cloud-enabled microservices platform for a busy campus canteen, built with **Azure Functions (.NET 10, isolated worker)**, an **ASP.NET Core Web API gateway** secured with **JWT authentication and role-based access control**, **Azure Table / Blob / Queue Storage** (emulated with **Azurite**) and **Docker**, deployed to a live **Linux VPS**.

CLDV6212 Portfolio of Evidence (PoE): Parts 1, 2 and 3.

## Table of Contents

- [Overview](#overview)
- [Team](#team)
- [Live Deployment](#live-deployment)
- [Architecture](#architecture)
- [What Changed from Part 2 to Part 3](#what-changed-from-part-2-to-part-3)
- [Tech Stack](#tech-stack)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [VPS Deployment](#vps-deployment)
- [Docker Hub Images](#docker-hub-images)
- [Authentication and Roles](#authentication-and-roles)
- [API Reference](#api-reference)
- [Design Decisions](#design-decisions)
- [Testing](#testing)
- [Troubleshooting](#troubleshooting)
- [Project Structure](#project-structure)
<<<<<<< HEAD
- [CI/CD Pipeline](#cicd-pipeline)
=======
>>>>>>> df97947862cd6e3b92ae108436c939d173690aba
- [Git Workflow](#git-workflow)
- [Video Demonstrations](#video-demonstrations)
- [Contributions](#contributions)

## Overview

CoffeeNChill is a campus canteen that used to run on chalkboard menus, handwritten order slips, filing-cabinet recipe documents and locally saved photos. During peak lecture breaks, long queues form and processing orders synchronously causes the system to struggle. This project modernises the canteen in three stages.

**Part 1: Cloud foundation**
- Menu items are stored dynamically in **Azure Table Storage**, so prices and availability can be updated instantly across campus.
- Staff documents (recipe sheets, cleaning manuals, health and safety policies) are stored centrally and served through HTTP-triggered Azure Functions.
- Everything runs locally against **Azurite**, with the Functions app containerised using **Docker**.

**Part 2: Asynchronous order processing**
- When a student submits an order, the system does not make them wait. The order is validated and placed on an **Azure Storage Queue**.
- A queue-triggered function picks the order up in the background, logs it to an **Orders** table, and moves it through the barista lifecycle: `Received → Preparing → Ready → Collected`.
- Invalid messages that fail repeatedly are moved to a **poison queue**.
- The stack (Azurite + Functions) is orchestrated with **Docker Compose**, pulling the application image from Docker Hub.

**Part 3: Secure unified gateway and production hosting**
- An **ASP.NET Core Web API gateway** is now the single entry point for mobile apps, student web portals and staff register tills.
- Students can view the menu and place and track orders **without logging in**. Changing menu prices, managing documents and overriding order statuses requires a valid **JWT Bearer token** held by an **Admin** or **Staff** user.
- Users are stored in an **Azure Table** (`Users`) with **BCrypt-hashed** passwords.
- The API is documented with **Swagger / OpenAPI** (XML documentation, request and response schemas, and a Bearer security scheme).
- The complete stack runs on a **Linux VPS**, pulling its images from Docker Hub with Docker Compose.

## Team

| Name | Student Number |
|---|---|
| Tatenda Ndoro | ST10471966 |
| Njabulo Twala | [ST10478573](https://github.com/ST10478573myemeris) |

<<<<<<< HEAD
**Part 3 video:** **TODO: add unlisted YouTube link**
=======
https://youtu.be/7EzFE2_gmIQ?si=L9JxD0pEJQTnyDGc
>>>>>>> df97947862cd6e3b92ae108436c939d173690aba

See [Contributions](#contributions) for who built what.

## Live Deployment

| Item | Value |
|---|---|
| Swagger UI | **TODO: add public URL, e.g. `http://<vps-ip>:5000/swagger`** |
| API base URL | **TODO: add public URL, e.g. `http://<vps-ip>:5000/api`** |
| Health check | **TODO: `http://<vps-ip>:5000/health`** |
| Host | **TODO: provider, OS and region of the VPS** |

The Functions app and the storage emulator are not reachable from the internet. Only the gateway on port 5000 is public.

## Architecture

```
                 Mobile app / Student web portal / Staff till / Postman
                                       |
                                       |  HTTP  (VPS port 5000 -> container port 8080)
                                       v
   +---------------------------------------------------------------------------+
   |              ASP.NET Core Web API Gateway  (Docker container)             |
   |                                                                           |
   |  Exception middleware -> JWT Bearer auth -> Role-based authorization      |
   |  Swagger / OpenAPI  (XML docs, DTOs, response schemas)                    |
   |                                                                           |
   |  AuthController ------------------------> Table: Users  (BCrypt hashes)   |
   |  MenuController   --+                                                     |
   |  OrdersController --+-- typed HttpClient --+                              |
   |  DocumentsController-+                     |                              |
   |  OrdersController (PUT status) ----------> Table: Orders  (direct)        |
   |  DocumentsController (DELETE) -----------> Blob: staff-docs (direct)      |
   +--------------------------------------------+------------------------------+
                                                |  internal Docker network only
                                                v
   +---------------------------------------------------------------------------+
   |              Azure Functions app  (Docker container, not public)          |
   |                                                                           |
   |  Menu functions (5) ---------> Table: MenuItems                           |
   |  Document functions (3) -----> Blob container: staff-docs                 |
   |  QueueOrder (HTTP POST) -----> Queue: order-processing-queue              |
   |  ProcessOrderQueue (queue trigger) --> Table: Orders                      |
   |        (Received > Preparing > Ready > Collected, poison queue after 3)   |
   |  GetOrder (HTTP GET) --------> reads Orders table                         |
   +--------------------------------------------+------------------------------+
                                                |  internal Docker network only
                                                v
   +---------------------------------------------------------------------------+
   |  Azurite container (Blob :10000, Queue :10001, Table :10002)              |
   |  Storage emulator, data kept in a named Docker volume                     |
   +---------------------------------------------------------------------------+
```

All three containers run from one `docker-compose.yml`. Only the gateway publishes a port to the outside world. The Functions and Azurite ports are bound to `127.0.0.1` on the host, so they can be reached through an SSH tunnel for debugging but never from the internet.

## What Changed from Part 2 to Part 3

| Area | Part 2 | Part 3 |
|---|---|---|
| Entry point | Functions app called directly on port 7080 | ASP.NET Core gateway on port 5000. Clients no longer talk to the Functions directly. |
| Security | Functions were anonymous and public | JWT authentication and role-based authorization at the gateway. Functions are internal only. |
| Users | None | `Users` Azure Table with BCrypt password hashes |
| API contract | Table entities exposed as JSON (`partitionKey`, `rowKey`) | DTOs (`category`, `sku`) with validation and Swagger response schemas |
| Errors | Each function shaped its own errors | One global exception middleware and one standard error body |
| Documentation | Postman collection only | Swagger UI with XML documentation, plus an updated Postman collection |
| Compose stack | Azurite + Functions | Azurite + Functions + Gateway, with only the gateway public |
| Port exposure | Azurite and Functions published on all interfaces | Azurite and Functions bound to `127.0.0.1` |
| Hosting | Local Docker only | Live Linux VPS |
| New capabilities | n/a | Staff order status override, document delete, `/api/auth/me`, `/health` |

The Part 2 Functions app is unchanged. The gateway wraps it rather than replacing it.

## Tech Stack

| Area | Technology |
|---|---|
| Gateway | ASP.NET Core Web API, .NET 10, controllers |
| Compute | Azure Functions v4, .NET 10, isolated worker model |
| Authentication | JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer`), HS256 |
| Password hashing | BCrypt (`BCrypt.Net-Next`) |
| API documentation | Swagger / OpenAPI (`Swashbuckle.AspNetCore` 6.9.0) with XML comments |
| Structured data | Azure Table Storage (`Azure.Data.Tables`) |
| File storage | Azure Blob Storage (`Azure.Storage.Blobs`) |
| Messaging | Azure Queue Storage (`Azure.Storage.Queues`, Queue trigger extension) |
| Local and VPS storage | Azurite (`mcr.microsoft.com/azure-storage/azurite`) |
| Containers | Docker, Docker Compose, Docker Hub |
| Hosting | Linux VPS |
| API testing | Postman, Swagger UI |

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (Linux containers mode)
- [Visual Studio](https://visualstudio.microsoft.com/) with the **ASP.NET and web development** and **Azure development** workloads (only needed to run from the IDE)
- [Postman](https://www.postman.com/downloads/)
- [Azure Storage Explorer](https://azure.microsoft.com/products/storage/storage-explorer) (optional, for inspecting local data)

## Getting Started

```bash
git clone <this-repository-url>
cd <repository-folder>
```

### Configuration

The gateway reads these settings. Locally they come from User Secrets or `appsettings.json`. In Docker they come from environment variables, where `:` becomes `__`.

| Setting | Purpose | Where it comes from |
|---|---|---|
| `AzureStorageConnectionString` | Storage account for Users, Orders and `staff-docs` | `appsettings.json` locally, Compose in Docker |
| `Functions:BaseUrl` | Address of the Functions app | `appsettings.json` locally (`http://localhost:7080/api`), Compose in Docker (`http://functions:80/api`) |
| `Jwt:Key` | HS256 signing key, **minimum 32 characters** | **Secret.** User Secrets locally, `.env` in Docker |
| `Jwt:Issuer`, `Jwt:Audience` | Token issuer and audience | `appsettings.json` / Compose |
| `Jwt:ExpiryMinutes` | Token lifetime (default 120) | `appsettings.json` |
| `Registration:StaffCode` | Code required to register Staff or Admin accounts | **Secret.** User Secrets locally, `.env` in Docker |

The `.env` file is git-ignored. Copy `.env.example` to `.env` and fill in your own values. Real secrets are never committed.

### Option A: Docker Compose (full stack)

Starts Azurite, the Functions app and the gateway together.

```bash
cp .env.example .env        # then edit .env (use "copy" on Windows)
docker compose up -d --build
docker compose ps
```

The gateway is then available at **`http://localhost:5000/swagger`**. To stop everything:

```bash
docker compose down
```

Azurite's data is stored in a named volume, so it survives `docker compose down`. Add `-v` only if you want to wipe it.

### Option B: Run the gateway from Visual Studio

1. **Start the backend** (Azurite and the Functions app):
   ```bash
   docker compose up -d azurite functions
   ```
   Check `http://localhost:7080/api/menu` returns JSON.

2. **Set the secrets.** Right-click the gateway project in Solution Explorer, choose **Manage User Secrets**, and replace the **whole file** with a single JSON object:
   ```json
   {
     "Jwt": {
       "Key": "a-random-string-of-at-least-32-characters"
     },
     "Registration": {
       "StaffCode": "your-staff-signup-code"
     }
   }
   ```

3. **Run** with the `http` profile (F5). Swagger opens at `http://localhost:5000/swagger`.

On first use the gateway creates the `Users` table, the `Orders` table and the `staff-docs` container if they don't exist.

## VPS Deployment

The production stack runs from the same `docker-compose.yml`, using the published images from Docker Hub.

1. **Provision** a Linux VPS and open **TCP 5000** (public) and **TCP 22** (SSH) in its firewall. **TODO: add provider and OS.**
<<<<<<< HEAD
2. **Install Docker Engine and the Docker Compose plugin** on the server:
   ```bash
   curl -fsSL https://get.docker.com | sudo sh
   sudo usermod -aG docker $USER   # log out and back in afterwards
   docker compose version
   ```
3. **Copy** `docker-compose.yml` to `~/coffeenchill` on the server and create a `.env` file next to it (see `.env.example`):
   ```bash
   ssh <user>@<vps-ip> "mkdir -p ~/coffeenchill"
   scp docker-compose.yml .env.example <user>@<vps-ip>:~/coffeenchill/
   ```
=======
2. **Install Docker Engine and the Docker Compose plugin** on the server.
3. **Copy** `docker-compose.yml` to the server and create a `.env` file next to it (see `.env.example`).
>>>>>>> df97947862cd6e3b92ae108436c939d173690aba
4. **Pull and start** the stack:
   ```bash
   docker compose pull
   docker compose up -d
   docker compose ps
   ```
5. **Verify** by opening `http://<vps-ip>:5000/swagger` from a device on a different network.

To update after publishing a new image, run `docker compose pull && docker compose up -d` again.

The deployment uses plain HTTP on port 5000, as specified in the brief. In a long-term production setup a reverse proxy such as Nginx or Caddy would terminate HTTPS in front of the gateway.

## Docker Hub Images

| Image | Purpose | Link |
|---|---|---|
| `tatsndoroemeris/coffeenchill-functions:v2.0` | Functions app (Parts 1 + 2). Used by Docker Compose. | [Docker Hub](https://hub.docker.com/r/tatsndoroemeris/coffeenchill-functions) |
<<<<<<< HEAD
| `tatsndoroemeris/coffeenchill-gateway:v3.0` | ASP.NET Core gateway (Part 3). Used by Docker Compose. CI/CD also pushes `v3.<run>` and `latest`. | [Docker Hub](https://hub.docker.com/r/tatsndoroemeris/coffeenchill-gateway) |
=======
| `<dockerhub-user>/coffeenchill-gateway:v3.0` | ASP.NET Core gateway (Part 3). Used by Docker Compose. | **TODO: add Docker Hub link** |
>>>>>>> df97947862cd6e3b92ae108436c939d173690aba
| `coffeenchill-functions:v1.0` | Part 1 Functions app image | **TODO: add Docker Hub link** |
| `coffeenchill-azurite:v1.0` | Part 1 Azurite image | **TODO: add Docker Hub link** |

The Compose file references the published images rather than relying on a local build. To build the gateway image yourself, run `docker build -t coffeenchill-gateway:v3.0 .` from the `CoffeeNChill.Gateway` folder.

## Authentication and Roles

### Roles

| Role | Can do |
|---|---|
| **Public** (no token) | View the menu, place an order, check an order's status, register, log in |
| **Customer** | Everything Public can, plus `GET /api/auth/me`. No management rights. |
| **Staff** | Everything above, plus manage menu items, override order statuses and manage staff documents |
| **Admin** | Same management rights as Staff |

### How it works

1. **Register:** `POST /api/auth/register` hashes the password with **BCrypt** and stores the user in the `Users` table: `PartitionKey` = role, `RowKey` = email, plus `PasswordHash`, `FullName` and `CreatedDate`.
2. **Log in:** `POST /api/auth/login` checks the credentials and returns a signed **JWT** containing `ClaimTypes.Name`, `ClaimTypes.Email` and `ClaimTypes.Role`. Tokens expire after **2 hours**.
3. **Call a protected endpoint:** send the token as `Authorization: Bearer <token>`. In Swagger UI, click **Authorize** and paste the token only, because Swagger adds the `Bearer ` prefix itself.
4. **Authorization:** protected controllers use `[Authorize(Roles = "Admin,Staff")]`. A missing, invalid or expired token returns `401`. A valid token with the wrong role returns `403`.

### Registering Staff and Admin accounts

Anyone can register as a **Customer**. Registering as **Staff** or **Admin** requires a `registrationCode` that matches `Registration:StaffCode` in the server configuration. Without it the API returns `403`. This stops users from making themselves administrators through the public endpoint.

```json
{
  "email": "barista@coffeenchill.ac.za",
  "password": "Password123!",
  "fullName": "Barista One",
  "role": "Staff",
  "registrationCode": "<the code from your .env>"
}
```

## API Reference

All routes are prefixed with `/api`. Examples assume `baseUrl = http://localhost:5000`. Swagger UI at `/swagger` documents every endpoint, request body and response schema.

| Method | Route | Access | Success | Handled by |
|---|---|---|---|---|
| POST | `/api/auth/register` | Public | 201 | `Users` table (direct) |
| POST | `/api/auth/login` | Public | 200 | `Users` table (direct) |
| GET | `/api/auth/me` | Any signed-in user | 200 | Token claims |
| GET | `/api/menu` | Public | 200 | Function `GetAllMenuItems` |
| GET | `/api/menu/category/{category}` | Public | 200 | Function `GetMenuItemsByCategory` |
| POST | `/api/menu` | Admin, Staff | 201 | Function `CreateMenuItem` |
| PUT | `/api/menu/{category}/{sku}` | Admin, Staff | 200 | Function `UpdateMenuItem` |
| DELETE | `/api/menu/{category}/{sku}` | Admin, Staff | 204 | Function `DeleteMenuItem` |
| POST | `/api/orders/queue` | Public | 202 | Function `QueueOrder` (Azure Queue) |
| GET | `/api/orders/{orderId}` | Public | 200 | Function `GetOrder` |
| PUT | `/api/orders/status` | Admin, Staff | 200 | `Orders` table (direct) |
| GET | `/api/documents` | Admin, Staff | 200 | Function `ListStaffDocuments` |
| GET | `/api/documents/{fileName}` | Admin, Staff | 200 | Function `DownloadStaffDocument` |
| POST | `/api/documents` | Admin, Staff | 201 | Function `UploadStaffDocument` (`multipart/form-data`, field `File`, max 20 MB) |
| DELETE | `/api/documents/{fileName}` | Admin, Staff | 204 | Blob `staff-docs` (direct) |
| GET | `/health` | Public | 200 | Gateway |

### Menu

```json
{
  "category": "Hot Drinks",
  "sku": "HD-001",
  "name": "Cappuccino",
  "description": "Double shot with steamed milk",
  "price": 35.5,
  "isAvailable": true
}
```

`PUT` accepts a partial body such as `{ "price": 38 }`. Fields that are left out are not changed. An empty body returns `400`. Creating an item that already exists returns `409`.

### Orders

**Place an order:** `POST /api/orders/queue`

```json
{
  "customerName": "Thandi",
  "selectedItemSKUs": ["HD-001", "HD-002"],
  "totalPrice": 73.5
}
```

`orderId` is optional. If it is left out, the gateway generates one (for example `ORD-20261111-482913`). The response is `202 Accepted`:

```json
{
  "message": "Order placed on queue successfully",
  "orderId": "ORD-20261111-482913",
  "status": "Queued",
  "orderTimestamp": "2026-11-11T10:15:00Z"
}
```

**Track an order:** `GET /api/orders/{orderId}` returns the order and its current status. The queue processor moves it through `Received → Preparing → Ready → Collected` over about 15 seconds. Right after placing an order the lookup can return `404` for a short while, until the queue trigger has picked the message up.

**Override a status (staff):** `PUT /api/orders/status`

```json
{ "orderId": "ORD-20261111-482913", "status": "Ready" }
```

Valid statuses are `Received`, `Preparing`, `Ready` and `Collected`.

### Error responses

Every failure, whether it is validation, authentication, authorization, a missing resource or a backend outage, returns the same JSON shape:

```json
{
  "statusCode": 400,
  "message": "Validation failed.",
  "errors": ["Status must be Received, Preparing, Ready or Collected."],
  "detail": null,
  "traceId": "0HN7K2..."
}
```

| Status | Meaning |
|---|---|
| 400 | Validation failed or malformed JSON |
| 401 | Missing, invalid or expired token, or wrong login credentials |
| 403 | Valid token but the role is not allowed, or an invalid registration code |
| 404 | Menu item, order or document not found |
| 409 | Duplicate email or duplicate menu item |
| 502 | The Functions app or Azure Storage is unavailable or returned an error |
| 500 | Unexpected error (details are logged, never returned) |

`detail` is only filled in when the app runs in the Development environment. The `traceId` matches the entry in the server logs.

## Design Decisions

### 1. The gateway is the only public service

Clients only ever talk to the gateway. The Functions app is anonymous by design (Part 2), so exposing it would bypass all of the new security. In Docker Compose it has no public port, and the gateway reaches it by service name (`http://functions:80/api`) over the internal network. The Functions and Azurite ports are published on `127.0.0.1` only. This matters on a public server, because Azurite uses a well-known development key and would otherwise be open to anyone.

### 2. Hybrid routing: Functions where they exist, storage SDKs where they don't

Menu, order placement, order lookup and document upload, list and download all go through the existing Functions with a typed `HttpClient`, so the Part 2 logic stays in one place. Three operations had no Function behind them, so the gateway talks to storage directly:

- **Users:** there is no user Function, so `register` and `login` use the `Users` table.
- **Order status override:** the processor only advances statuses on its own timer, so staff overrides write to the `Orders` table with a merge update that touches only the `Status` column.
- **Document delete:** Part 2 has no delete Function, so the gateway deletes from the `staff-docs` container directly.

### 3. DTOs instead of table entities

The Functions expect `partitionKey` and `rowKey` in the request body. The gateway hides these behind meaningful names (`category` and `sku`) and maps them in both directions. Request DTOs carry validation attributes (required fields, lengths, ranges and allowed characters), so bad input is rejected with a `400` before it reaches storage. Response DTOs mean internal fields such as `ETag` and `Timestamp` never leak to clients.

### 4. One global exception middleware

`ExceptionHandlingMiddleware` is registered first in the pipeline and converts every exception into the standard error body. Known cases map to specific statuses (not found, conflict, forbidden, validation), and a failing Functions app or storage account becomes a `502` instead of a crash. Stack traces are never returned outside Development. The JWT bearer `OnChallenge` and `OnForbidden` events and the model-validation response use the same writer, so even 401, 403 and validation failures look identical to every other error.

### 5. Authentication details

- Passwords are hashed with BCrypt and the hash is never returned by any endpoint.
- Login returns the same message for an unknown email and a wrong password, so the API does not reveal which emails are registered. When the email is unknown, a BCrypt check still runs against a dummy hash so the response time does not give it away either.
- The email is the `RowKey`, so duplicate checks search all role partitions. The same email cannot register under two roles.
- The signing key must be at least 32 characters. The app refuses to start otherwise.

### 6. Secrets are never committed

`Jwt:Key` and `Registration:StaffCode` come from User Secrets locally and from a git-ignored `.env` file in Docker. The Azurite account key that appears in `docker-compose.yml` is the fixed, publicly documented development key, so it is not a secret.

### 7. Swagger stays enabled in production

The brief requires a public Swagger URL on the VPS, so Swagger is not limited to the Development environment. A custom operation filter adds the padlock and the `401` and `403` responses only to protected endpoints, so public and protected routes are easy to tell apart. The Bearer scheme is defined as `http`/`bearer`, which is why only the token is pasted in Swagger.

### 8. Swashbuckle is pinned to version 6.9.0

Newer Swashbuckle releases moved to Microsoft.OpenApi 2.x, which changes the namespaces and the security-scheme code used in the course material. Version 6.9.0 works unchanged on .NET 10.

### 9. Duplicate menu items are checked in the gateway

If an item already exists, the Function's insert fails and returns a `500`. The gateway checks the category first and returns a clean `409 Conflict` instead.

### 10. Status overrides and the queue processor

`ProcessOrderQueue` rewrites an order's status for the first 15 seconds after it is picked up. A staff override sent during that window can be overwritten. Overrides are meant for use once an order has settled, and the Postman collection waits for the order to reach `Collected` before testing one.

## Testing

### Swagger UI

Open `/swagger`, register a Customer and a Staff user, log in, click **Authorize**, and paste the token. Public endpoints work without a token, protected ones return `401` without it and `403` with the wrong role.

### Postman

<<<<<<< HEAD
The updated collection and environments are in **`Postman/`**.
=======
The updated collection and environments are in **`docs/postman/`**.
>>>>>>> df97947862cd6e3b92ae108436c939d173690aba

1. Import `CoffeeNChill_Gateway.postman_collection.json` and one environment (`Local` or `VPS`).
2. In the environment, set `baseUrl` (for the VPS, the public URL) and `staffCode` (the registration code from the server's `.env`).
3. Select the environment and open the Collection Runner.
4. On the **Upload document** request, select a small file before running.
5. Run folders 0 to 5 in order.

The collection has 48 requests with automated test scripts. The login requests save the JWTs into collection variables, and protected requests send them as `Bearer {{token}}`.

| Folder | What it checks |
|---|---|
| 0. Health | Gateway is up |
| 1. Auth and JWT | Registration rules, duplicate and validation errors, wrong password, token issuing, `/me`, tampered token |
| 2. Menu and RBAC | Public read, `401` with no token, `403` for Customer, Staff create, update and delete, `409`, `400`, `404` |
| 3. Orders | Public order placement, validation, status lifecycle, staff override, `401`, `403`, `400`, `404` |
| 4. Documents | `401` and `403`, upload, list, download, delete, `404` after delete |
| 5. Global error handling | Malformed JSON returns a standard `400` |
| Manual | `502` when the Functions container is stopped (run `docker compose stop functions` first) |

Registration requests accept `201` or `409`, so the collection can be re-run. The menu and document folders delete what they create. The Orders folder waits 40 seconds (`orderWaitMs`) for the queue processor to finish.

### Verifying data in Storage Explorer

Connect Storage Explorer to the local emulator (`devstoreaccount1`). The tables, containers and queues involved are:

- **Tables → Users:** `PartitionKey` is the role, `RowKey` is the email, and `PasswordHash` starts with `$2` (BCrypt)
- **Tables → MenuItems / Orders:** menu rows, and order rows moving through their statuses
- **Blob Containers → staff-docs:** uploaded staff documents
- **Queues → order-processing-queue / order-processing-queue-poison:** pending and failed messages

### Screenshots

| Screenshot | Shows |
|---|---|
<<<<<<< HEAD
All evidence is in `Imgs/Swagger/`, grouped by area.

| Folder / file | Shows |
|---|---|
| `Padlocks on protected endpoints.png`, `Endpoint one line summary.png`, `Schemas.png` | Swagger UI with summaries, response schemas and padlocks on protected endpoints only |
| `Authentication Response/Account password hashing.png` | The `Users` table with BCrypt password hashes |
| `Authentication Response/Jwt customer payload breakdown.png` | A decoded token showing the name, email and role claims and the expiry |
| `Menu/`, `Orders/`, `Documents/` | Public vs protected calls: 200/201/204 with the right role, 401 without a token, 403 for a Customer |
| `Exception handling/` | The standard `400` and `502` error bodies |
=======
| `docs/screenshots/swagger-overview.png` | Swagger UI with summaries, response schemas and padlocks on protected endpoints only |
| `docs/screenshots/users-table-bcrypt.png` | The `Users` table with BCrypt password hashes |
| `docs/screenshots/jwt-decoded.png` | A decoded token showing the name, email and role claims and the expiry |
| `docs/screenshots/postman-runner-summary.png` | The full Postman run against the gateway |
| `docs/screenshots/error-502.png` | The standard `502` response when the Functions app is stopped |
>>>>>>> df97947862cd6e3b92ae108436c939d173690aba

## Troubleshooting

| Symptom | Likely cause and fix |
|---|---|
| `Missing configuration value 'Jwt:Key'` on startup | The secret isn't set. Add `Jwt:Key` through User Secrets (locally) or `JWT_KEY` in `.env` (Docker). |
| `Failed to load configuration from file ...secrets.json` | `secrets.json` isn't valid JSON, usually a doubled `{`. Clear the file and paste a single JSON object. |
| `Jwt:Key must be at least 32 characters` | Use a longer key. HS256 needs at least 256 bits. |
| `docker compose up` says `JWT_KEY` or `STAFF_REGISTRATION_CODE` is missing | Create `.env` from `.env.example` and fill in the values. |
| `401` in Swagger straight after logging in | The token wasn't pasted into **Authorize**, or it was pasted with the word `Bearer`. Paste the token only. |
| `403` on a management endpoint | The token belongs to a Customer. Log in as a Staff or Admin user. |
| `403` when registering Staff or Admin | The `registrationCode` is missing or doesn't match the server's `Registration:StaffCode`. |
| `502` "The backend service is unavailable" | The gateway can't reach the Functions app. Check `docker compose ps` and that `Functions:BaseUrl` is right (`http://localhost:7080/api` locally, `http://functions:80/api` in Docker). |
| `404` on an order right after placing it | The queue trigger hasn't picked the message up yet. Wait a few seconds and try again. |
| Order status keeps changing after a staff override | The processor was still running. Wait until the order shows `Collected`, then override it. |
| Port 5000 or 7080 already in use | Stop the other process, or run `docker compose down` first. |
| Orders processed by the wrong instance | Two Functions hosts (for example Visual Studio and a container) are consuming the same queue. Run only one. |
| Gateway can't connect to storage in Docker | Check the connection string uses the host `azurite`, and that Azurite is started with `--skipApiVersionCheck`. |
| Swagger is unreachable on the VPS | Check that TCP 5000 is open in the VPS firewall and `docker compose ps` shows the gateway running. |

## Project Structure

```
<repository root>
├── docker-compose.yml                      Azurite + Functions + Gateway (Part 3)
├── .env.example                            Template for secrets (copy to .env)
├── .gitignore
<<<<<<< HEAD
├── CoffeeNChill.slnx                       Solution: gateway + tests
├── .github/workflows/deploy.yml            CI/CD: test, build, push to Docker Hub, deploy to VPS
├── Postman/                                Postman collection and Local / VPS environments
├── Imgs/Swagger/                           Evidence screenshots
├── CoffeeNChill.Gateway.Tests/             xUnit tests (JWT claims, BCrypt, DTO validation)
=======
├── docs/
│   ├── postman/                            Postman collection and environments
│   └── screenshots/                        Evidence screenshots
├── CoffeeNChill/                           Part 1 + 2 solution folder
│   └── CoffeeNChill/                       Azure Functions project (unchanged in Part 3)
│       ├── Models/
│       ├── (menu, document and order functions)
│       ├── Program.cs
│       ├── host.json
│       ├── Dockerfile
│       └── .dockerignore
>>>>>>> df97947862cd6e3b92ae108436c939d173690aba
└── CoffeeNChill.Gateway/                   ASP.NET Core gateway (Part 3)
    ├── Controllers/
    │   ├── AuthController.cs               register, login, me
    │   ├── MenuController.cs               menu CRUD
    │   ├── OrdersController.cs             place, track, status override
    │   └── DocumentsController.cs          upload, list, download, delete
    ├── DTOs/                               Request and response DTOs, ErrorResponseDto
    ├── Models/
    │   ├── UserEntity.cs                   Users table entity
    │   └── Roles.cs                        Admin, Staff, Customer
    ├── Services/
    │   ├── FunctionsApiClient.cs           Typed HttpClient to the Functions app
    │   ├── UserService.cs                  Registration and login (BCrypt)
    │   ├── TokenService.cs                 JWT creation
    │   ├── OrderStatusService.cs           Direct Orders table update
    │   └── DocumentStorageService.cs       Direct Blob delete
    ├── Middleware/
    │   ├── ExceptionHandlingMiddleware.cs  Global exception handling
    │   ├── ErrorWriter.cs                  Shared error body writer
    │   └── AppExceptions.cs                Custom exception types
    ├── Swagger/
    │   └── SecurityRequirementsOperationFilter.cs
    ├── Program.cs                          DI, JWT, Swagger and pipeline setup
    ├── appsettings.json
    ├── Dockerfile                          Multi-stage build on the .NET 10 SDK and ASP.NET images
    └── .dockerignore
```

`.env` and the User Secrets file are git-ignored and must be created locally (see [Configuration](#configuration)).

<<<<<<< HEAD
## CI/CD Pipeline

`.github/workflows/deploy.yml` runs on every push to `main` (and manually from the Actions tab):

1. Checks out the code and sets up the .NET 10 SDK.
2. Builds and runs the xUnit tests in `CoffeeNChill.Gateway.Tests` (JWT claims and signature, BCrypt hashing, DTO validation). A failing test stops the pipeline.
3. Builds the gateway Docker image.
4. Logs in to Docker Hub and pushes `coffeenchill-gateway:v3.<run number>` and `:latest`.
5. Copies `docker-compose.yml` to the VPS over SSH, sets `GATEWAY_TAG` in the server's `.env` to the new version, and runs `docker compose pull && docker compose up -d`.

Repository secrets required: `DOCKERHUB_USERNAME`, `DOCKERHUB_TOKEN` (a Docker Hub access token), `VPS_HOST`, `VPS_USER` and `VPS_SSH_KEY` (a private key whose public key is in the server's `~/.ssh/authorized_keys`).

Run the tests locally with `dotnet test CoffeeNChill.slnx`.

=======
>>>>>>> df97947862cd6e3b92ae108436c939d173690aba
## Git Workflow

- Work is done on **feature branches** (for example `feature/gateway-auth`, `feature/gateway-controllers`, `feature/vps-deployment`) and merged into `main` through pull requests using **merge commits**, so each member's commit history is preserved.
- Commits are small and meaningful, and use prefixes such as `feat:`, `fix:`, `docs:`, `test:` and `chore:`.
- Each member commits using their own GitHub account.
- Team members work on separate files to avoid merge conflicts.
- The commit history across all members can be checked with `git shortlog -sn --all`.

## Video Demonstrations

| Part | Link |
|---|---|
| Part 1 | **TODO: add unlisted YouTube link** |
| Part 2 | **TODO: add unlisted YouTube link** |
| Part 3 | **TODO: add unlisted YouTube link** |

<<<<<<< HEAD
The Part 1 and Part 2 Functions source and Dockerfile live in the Part 1 and Part 2 repositories; Part 3 uses the published `coffeenchill-functions:v2.0` image unchanged.

=======
>>>>>>> df97947862cd6e3b92ae108436c939d173690aba
The Part 3 video shows the live VPS deployment, Swagger UI testing, JWT authentication and role-based access (public versus protected endpoints), and a full Postman run against the live server.

## Contributions

### Tatenda Ndoro (ST10471966)

**Part 1**
- Scaffolded the Azure Functions isolated worker project
- Built the `MenuItem` model and all 5 Menu functions on Azure Table Storage
- Identified the Azurite File Share limitation and implemented the Blob Container workaround
- Built the 3 staff document functions (upload, list, download)
- Built the initial Postman collection for all Part 1 endpoints

**Part 2**
- Built the `Order` and `OrderEntity` models
- Built the `QueueOrder` producer endpoint: validation, Base64 encoding, server-side timestamp, 400/500 error handling
- Built the queue-triggered `ProcessOrderQueue` function: Orders table logging and status lifecycle simulation
- Configured poison queue handling in `host.json` and verified it
- Added the `GetOrder` endpoint so order status can be verified from Postman
- Wrote the `Dockerfile` and `.dockerignore`, then built, tested and published `coffeenchill-functions:v2.0` to Docker Hub

**Part 3**
- Built the ASP.NET Core gateway: controllers, typed `HttpClient` to the Functions app, and direct Table and Blob access for users, order status and document deletion
- Designed the DTO layer and model mapping, with validation
- Implemented the global exception handling middleware and the standard error response
- Added Swagger / OpenAPI with XML documentation, response schemas and the JWT Bearer scheme
- Built the `Users` table storage, BCrypt registration, login with JWT issuing, and role-based authorization (Admin, Staff, Customer)
- Wrote the gateway `Dockerfile` and updated `docker-compose.yml`
- Built the Part 3 Postman collection and environments, and wrote this README
<<<<<<< HEAD
- Added the xUnit test project and the GitHub Actions CI/CD workflow
=======
>>>>>>> df97947862cd6e3b92ae108436c939d173690aba

### Njabulo Twala (ST10478573)

**Part 1**
- Question 3: Docker containerisation and Docker Hub publishing (v1.0 images). **TODO: confirm and complete**

**Part 2**
- Wrote `docker-compose.yml` orchestrating Azurite and the Functions app from the Docker Hub image, with a custom network and a volume for Azurite data
- Updated the Postman collection and environment to cover all endpoints, including the new order queue and status checks
- Updated the README for Part 2

**Part 3**
- **TODO: confirm and complete.** Planned: provisioned the Linux VPS, installed Docker and Docker Compose, deployed the stack from Docker Hub images, and set up the public URL
<<<<<<< HEAD
- **TODO: confirm who set up the CI/CD secrets and verified the first automated deploy**
=======
- **TODO (optional bonus): CI/CD pipeline, if completed**
>>>>>>> df97947862cd6e3b92ae108436c939d173690aba
