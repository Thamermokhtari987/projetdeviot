# Monitoring IoT — Température & Humidité Multi-Sites

Projet final de monitoring IoT (ENET'Com) : collecte de mesures (température, humidité, GPS), association automatique aux sites (formule de Haversine), tableaux de bord périodiques, gestion des alertes et notifications Push via Google FCM.

## Architecture du Monorepo

```text
projetdeviot/
├── backend-api/     # ASP.NET Core Web API (.NET + EF Core LocalDB + Identity + JWT + FCM)
├── frontend-web/    # Application Web React (Dashboard périodique, CRUD Sites, Alertes, Admin)
├── mobile-app/      # Application Mobile React Native (Android Emulator + Google FCM)
├── .env.example     # Modèle des variables d'environnement
└── .gitignore
```

## Prérequis

- **.NET SDK** (8.0+ / 10.0) & **SQL Server LocalDB**
- **Node.js** (18+ LTS) & `npm`
- **Android Studio / Android Emulator** (pour l'application mobile React Native)
- **Compte Firebase** (pour Google FCM)

## Installation & Exécution (Étape 1)

### 1. Configuration des variables d'environnement
Copiez le fichier `.env.example` vers `.env` et adaptez les valeurs (ne jamais commiter `.env`).

### 2. Backend API (`/backend-api`)
```bash
cd backend-api
dotnet restore
dotnet run --project MonitoringApi/MonitoringApi.csproj
```
L'API expose ensuite le endpoint de santé `/api/health` et la documentation OpenAPI / Swagger en environnement de développement.
