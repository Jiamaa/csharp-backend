# 🚗 C# Backend — Cars REST API & WebSocket Server

A backend server built with **ASP.NET Core (.NET 10)** that provides two main services:
- **REST API** — CRUD operations for car data using `cars.json` as the data store
- **WebSocket Server** — Real-time two-way communication

---

## 📋 Table of Contents

- [Prerequisites](#prerequisites)
- [Installation & Running the Server](#installation--running-the-server)
- [REST API — CRUD Cars](#-rest-api--crud-cars)
  - [Data Model](#data-model)
  - [Endpoints](#endpoints)
  - [Using Postman](#using-postman)
- [WebSocket Server](#-websocket-server)
  - [Connecting via Postman](#connecting-via-postman)
  - [Message Format](#message-format)
- [References](#-references)

---

## Prerequisites

Make sure the following are installed on your system:

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Postman](https://www.postman.com/downloads/) (for testing)
- Git

---

## Installation & Running the Server

```bash
# 1. Clone the repository
git clone https://github.com/Jiamaa/csharp-backend.git
cd csharp-backend

# 2. Restore dependencies
dotnet restore

# 3. Run the server
dotnet run
```

The server will be available at:
- **HTTP** → `http://localhost:5000`
- **HTTPS** → `https://localhost:5001`

> Make sure the `cars.json` file exists in the project root directory. This file acts as the "database" for the REST API.

---

## 🌐 REST API — CRUD Cars

### Data Model

Each car object has the following structure (based on `cars.json`):

| Field | Type | Description |
|---|---|---|
| `Company Names` | string | Manufacturer name (e.g., FERRARI, BMW) |
| `Cars Names` | string | Car model name |
| `Engines` | string | Engine type (e.g., V8, V12, Electric) |
| `CC/Battery Capacity` | string | Engine displacement or battery capacity |
| `HorsePower` | string | Horsepower (e.g., "710 hp") |
| `Total Speed` | string | Top speed (e.g., "340 km/h") |
| `Performance(0 - 100 )KM/H` | string | 0–100 km/h acceleration time |
| `Cars Prices` | string | Car price (e.g., "$280,000") |
| `Fuel Types` | string | Fuel type |
| `Seats` | string | Number of seats |
| `Torque` | string | Torque (e.g., "770 Nm") |

**Example JSON object:**
```json
{
  "Company Names": "FERRARI",
  "Cars Names": "F8 TRIBUTO",
  "Engines": "V8",
  "CC/Battery Capacity": "3,900 cc",
  "HorsePower": "710 hp",
  "Total Speed": "340 km/h",
  "Performance(0 - 100 )KM/H": "2.9 sec",
  "Cars Prices": "$280,000",
  "Fuel Types": "Petrol",
  "Seats": "2",
  "Torque": "770 Nm"
}
```

---

### Endpoints

| Method | URL | Description |
|---|---|---|
| `GET` | `/api/cars` | Retrieve all cars |
| `GET` | `/api/cars/{companyName}` | Retrieve all cars by company name |
| `POST` | `/api/cars` | Add a new car |
| `PUT` | `/api/cars/{companyName}/{carName}` | Update a car by company and model name |
| `DELETE` | `/api/cars/{companyName}/{carName}` | Delete a car by company and model name |

---

### Using Postman

#### ✅ GET — Retrieve All Cars

**Method:** `GET`

**URL:**
```
http://localhost:5000/api/cars
```

**Headers:** *(none required)*

**Response (200 OK):**
```json
[
  {
    "Company Names": "FERRARI",
    "Cars Names": "SF90 STRADALE",
    "Engines": "V8",
    "CC/Battery Capacity": "3990 cc",
    "HorsePower": "963 hp",
    "Total Speed": "340 km/h",
    "Performance(0 - 100 )KM/H": "2.5 sec",
    "Cars Prices": "$1,100,000",
    "Fuel Types": "plug in hyrbrid",
    "Seats": "2",
    "Torque": "800 Nm"
  },
  {
    "Company Names": "LAMBORGHINI",
    "Cars Names": "AVENTADOR SVJ",
    "Engines": "V12",
    "CC/Battery Capacity": "6,498 cc",
    "HorsePower": "759 hp",
    "Total Speed": "350 km/h",
    "Performance(0 - 100 )KM/H": "2.8 sec",
    "Cars Prices": "$518,000",
    "Fuel Types": "Petrol",
    "Seats": "2",
    "Torque": "720 Nm"
  }
]
```

---

#### ✅ GET — Retrieve All Cars by Company Name

**Method:** `GET`

**URL:**
```
http://localhost:5000/api/cars/FERRARI
```

> Replace `FERRARI` with the desired company name (e.g., `BMW`, `LAMBORGHINI`, `TOYOTA`).

**Response (200 OK):**
```json
[
  {
    "Company Names": "FERRARI",
    "Cars Names": "SF90 STRADALE",
    "Engines": "V8",
    "CC/Battery Capacity": "3990 cc",
    "HorsePower": "963 hp",
    "Total Speed": "340 km/h",
    "Performance(0 - 100 )KM/H": "2.5 sec",
    "Cars Prices": "$1,100,000",
    "Fuel Types": "plug in hyrbrid",
    "Seats": "2",
    "Torque": "800 Nm"
  },
  {
    "Company Names": "FERRARI",
    "Cars Names": "F8 TRIBUTO",
    "Engines": "V8",
    "CC/Battery Capacity": "3,900 cc",
    "HorsePower": "710 hp",
    "Total Speed": "340 km/h",
    "Performance(0 - 100 )KM/H": "2.9 sec",
    "Cars Prices": "$280,000",
    "Fuel Types": "Petrol",
    "Seats": "2",
    "Torque": "770 Nm"
  }
]
```

**Response (404 Not Found)** if the company does not exist:
```json
{
  "message": "No cars found for the specified company"
}
```

---

#### ✅ POST — Add a New Car

**Method:** `POST`

**URL:**
```
http://localhost:5000/api/cars
```

**Headers:**
```
Content-Type: application/json
```

**Body (raw → JSON):**
```json
{
  "Company Names": "TOYOTA",
  "Cars Names": "GR SUPRA 2024",
  "Engines": "I6",
  "CC/Battery Capacity": "2,998 cc",
  "HorsePower": "382 hp",
  "Total Speed": "250 km/h",
  "Performance(0 - 100 )KM/H": "4.1 sec",
  "Cars Prices": "$56,000",
  "Fuel Types": "Petrol",
  "Seats": "2",
  "Torque": "500 Nm"
}
```

**Response (201 Created):**
```json
{
  "message": "Car added successfully",
  "data": {
    "Company Names": "TOYOTA",
    "Cars Names": "GR SUPRA 2024",
    "Engines": "I6",
    "CC/Battery Capacity": "2,998 cc",
    "HorsePower": "382 hp",
    "Total Speed": "250 km/h",
    "Performance(0 - 100 )KM/H": "4.1 sec",
    "Cars Prices": "$56,000",
    "Fuel Types": "Petrol",
    "Seats": "2",
    "Torque": "500 Nm"
  }
}
```

---

#### ✅ PUT — Update a Car by Company and Model Name

**Method:** `PUT`

**URL:**
```
http://localhost:5000/api/cars/FERRARI/SF90 STRADALE
```

> Replace `FERRARI` with the company name and `SF90 STRADALE` with the car model name. Use `%20` for spaces if needed: `SF90%20STRADALE`.

**Headers:**
```
Content-Type: application/json
```

**Body (raw → JSON):**
```json
{
  "Company Names": "FERRARI",
  "Cars Names": "SF90 STRADALE UPDATED",
  "Engines": "V8",
  "CC/Battery Capacity": "3990 cc",
  "HorsePower": "1000 hp",
  "Total Speed": "350 km/h",
  "Performance(0 - 100 )KM/H": "2.3 sec",
  "Cars Prices": "$1,200,000",
  "Fuel Types": "Plug-in Hybrid",
  "Seats": "2",
  "Torque": "850 Nm"
}
```

**Response (200 OK):**
```json
{
  "message": "Car updated successfully",
  "data": {
    "Company Names": "FERRARI",
    "Cars Names": "SF90 STRADALE UPDATED",
    "Engines": "V8",
    "CC/Battery Capacity": "3990 cc",
    "HorsePower": "1000 hp",
    "Total Speed": "350 km/h",
    "Performance(0 - 100 )KM/H": "2.3 sec",
    "Cars Prices": "$1,200,000",
    "Fuel Types": "Plug-in Hybrid",
    "Seats": "2",
    "Torque": "850 Nm"
  }
}
```

---

#### ✅ DELETE — Delete a Car by Company and Model Name

**Method:** `DELETE`

**URL:**
```
http://localhost:5000/api/cars/FERRARI/SF90 STRADALE
```

> Replace `FERRARI` with the company name and `SF90 STRADALE` with the car model name. Use `%20` for spaces if needed: `SF90%20STRADALE`.

**Headers:** *(none required)*

**Response (200 OK):**
```json
{
  "message": "Car deleted successfully"
}
```

**Response (404 Not Found)** if the car does not exist:
```json
{
  "message": "Car not found"
}
```

---

## 🔌 WebSocket Server

The WebSocket server runs on the `/ws` endpoint and acts as a simple **echo server** — it receives any text message from the client and sends it back prefixed with `Echo from server:`. It is independent from the REST API and does not interact with car data.

### Connecting via Postman

#### Steps to Connect

1. Open **Postman**
2. Click **New** → select **WebSocket Request**
3. Enter the following WebSocket URL in the address bar:

```
ws://localhost:5000/ws
```

4. Click **Connect**
5. If the connection is successful, the status will change to **Connected**

> For a secure connection (if the server uses HTTPS):
> ```
> wss://localhost:5001/ws
> ```

> Sending a non-WebSocket HTTP request to `/ws` will return:
> ```
> 400 Bad Request — WebSocket requests only
> ```

---

### Message Format

The server accepts any **plain text** message and echoes it back. In the **Message** field, select type `Text`.

#### Example 1 — Sending a plain text message

**Send:**
```
Hello from Postman!
```

**Server response:**
```
Echo from server: Hello from Postman!
```

#### Example 2 — Sending another message

**Send:**
```
test message 123
```

**Server response:**
```
Echo from server: test message 123
```

#### Closing the Connection

To close the session gracefully, click the **Disconnect** button in Postman. The server will log `[WS] Client requested close` and close the connection cleanly.

---

### Important Notes

- The WebSocket server **only echoes** — it does not process commands or interact with `cars.json`
- Messages are plain text; the server logs both received and sent messages to the console
- WebSocket connections are **persistent** — they stay open until the client disconnects
- Use the **Messages** tab in Postman to view the full history of sent and received messages

---

## 📚 References

### Dataset
- [Cars Dataset 2025 — Kaggle (Abdul Malik)](https://www.kaggle.com/datasets/abdulmalik1518/cars-datasets-2025)

### REST API
- [C# CRUD REST API with .NET 7, ASP.NET, Entity Framework, PostgreSQL, Docker — Francesco Ciulla @ DEV.to](https://dev.to/francescoxx/c-c-sharp-crud-rest-api-using-net-7-aspnet-entity-framework-postgres-docker-and-docker-compose-493a)
- [.NET Core Web API CRUD using JSON File instead of Database — Medium (mazidan.note)](https://medium.com/@mazidan.note/net-core-web-api-crud-operation-using-json-file-instead-of-database-a134db610fd5)

### WebSocket
- [Building Production-Ready WebSocket Servers in C# ASP.NET Core — Medium (Bhargav Koya)](https://medium.com/@bhargavkoya56/building-production-ready-websocket-servers-in-c-asp-net-core-927b737f14cc)
- [C# WebSocket Tutorial — YouTube](https://youtu.be/ThiAQAB5Dp4?si=R4dPKZBNOrMenD5v)

### Official Documentation
- [ASP.NET Core Documentation](https://learn.microsoft.com/en-us/aspnet/core/)
- [WebSockets support in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/websockets)
- [Postman WebSocket Request Guide](https://learning.postman.com/docs/sending-requests/websocket/websocket/)

---