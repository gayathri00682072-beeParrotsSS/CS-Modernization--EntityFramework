# CricketSocial — Modern Architecture

## Tech Stack

| Layer              | Technology                          |
|--------------------|-------------------------------------|
| Frontend           | React 18 + TypeScript + Vite        |
| Backend API        | ASP.NET Core 8 Web API              |
| Real-Time Scoring  | SignalR (WebSockets)                |
| Database           | MySQL 8                             |
| ORM                | Entity Framework Core 8             |
| Storage            | Azure Blob Storage                  |
| Search             | Azure AI Search                     |
| Authentication     | JWT + ASP.NET Core Identity         |
| Deployment         | Azure App Service + Docker          |
| CI/CD              | GitHub Actions                      |

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────┐
│                    Azure CDN / Front Door                    │
├─────────────────────────────────────────────────────────────┤
│          React 18 SPA (Azure Static Web Apps)               │
│   TypeScript · Vite · TanStack Query · Tailwind CSS         │
├─────────────────────────────────────────────────────────────┤
│              Azure API Management (Gateway)                  │
│         JWT Validation · Rate Limiting · CORS                │
├────────────────┬────────────────┬────────────────────────────┤
│  ASP.NET Core  │   SignalR Hub  │  Azure Blob Storage        │
│  8 Web API     │  (Live Score)  │  (Media/Images)            │
├────────────────┴────────────────┴────────────────────────────┤
│              Entity Framework Core 8 (ORM)                   │
├─────────────────────────────────────────────────────────────┤
│                     MySQL 8 Database                         │
├─────────────────────────────────────────────────────────────┤
│  Azure AI Search │ Azure Notification Hubs │ Azure Key Vault │
└─────────────────────────────────────────────────────────────┘
```

## Domain Microservices (Bounded Contexts)

The monolithic 392-msgType controller is decomposed into RESTful controllers:

1. **AuthController** — Registration, Login, OTP, Password Reset
2. **UserController** — Profile, Settings, Dashboard, Player Stats
3. **BoardController** — Team/League Boards, Directors, Sponsors
4. **RosterController** — Squad Management, Invitations
5. **TournamentController** — Tournaments, Scheduling, Points Table
6. **ScoringController** — Live Scoring via SignalR, Scorecards
7. **SocialController** — Feed, Comments, Buddy System, Fans
8. **LeagueController** — League Management, Statistics, Applications
9. **NotificationController** — Push, Email, SMS Notifications
10. **AdminController** — Admin Portal Operations
11. **SearchController** — Player/Match/League Search (Azure AI Search)
12. **PaymentController** — Team Payments, Waivers, Invoices

## Quick Start

```bash
# Backend
cd backend/CricketSocial.API
dotnet restore
dotnet ef database update
dotnet run

# Frontend
cd frontend
npm install
npm run dev
```
