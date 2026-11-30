# Monitoring IoT — Température & Humidité Multi-Sites

Projet final de monitoring IoT (ENET'Com) : collecte de mesures (température, humidité, GPS), association automatique aux sites (formule de Haversine), tableaux de bord périodiques, gestion des alertes et notifications Push via Google FCM.

## Architecture du Monorepo & Répartition d'Équipe

```text
projetdeviot/
├── backend-api/     # ASP.NET Core Web API (.NET + EF Core LocalDB + Identity + JWT + FCM)
├── frontend-web/    # Application Web React (Dashboard périodique, CRUD Sites, Alertes, Admin)
├── mobile-app/      # Application Mobile React Native (Android Emulator + Google FCM)
├── .env.example     # Modèle des variables d'environnement
└── .gitignore
```

| Composant | Dossier | Technologies principales |
| :--- | :--- | :--- |
| **Backend API** | `/backend-api` | ASP.NET Core Web API, EF Core (SQL Server LocalDB), Identity + JWT, Swagger, Firebase Admin SDK |
| **Frontend Web** | `/frontend-web` | React, Routing, AuthContext (JWT), Graphiques périodiques, CRUD Sites & Utilisateurs |
| **Mobile App** | `/mobile-app` | React Native (Android Emulator), JWT + FCM Device Token, Réception Push Google FCM |

---

## Plan de Développement (8 Étapes)

Chaque étape correspond à un commit propre suivant la convention **Conventional Commits** sur `main` :

- [x] **Étape 1 — Initialisation du Monorepo & squelette Backend**
  - Initialisation Git, `.gitignore`, `.env.example`, `README.md` et squelette ASP.NET Core Web API + Swagger (`/api/health`).
  - Commit : `chore: initialize monorepo structure, gitignore and ASP.NET Core Web API skeleton`

- [ ] **Étape 2 — Modèle de données, EF Core (LocalDB) & Repository Pattern** *(Backend)*
  - Entités (`ApplicationUser` avec `FcmDeviceToken`, `Location`, `SensorReading`, `Alert`), `AppDbContext`, migrations SQL Server LocalDB et couche Repository (`IRepository` + Repositories concrets).
  - Commit : `feat(backend): add domain entities, EF Core DbContext migrations and repository pattern`

- [ ] **Étape 3 — Sécurité Identity, JWT & Gestion des Utilisateurs (`Admin`)** *(Backend)*
  - Configuration ASP.NET Identity + JWT Bearer + initialisation des rôles (`Admin`, `User`).
  - `AuthController` (`POST /api/auth/login`, `POST /api/auth/register`) et `UsersController` (CRUD utilisateurs et rôles réservé à `Admin`).
  - Commit : `feat(auth): implement Identity, JWT authentication and Admin user management endpoints`

- [ ] **Étape 4 — Logique Métier IoT (Haversine GPS, Seuils, Stats) & Contrôleurs API** *(Backend)*
  - Calcul de distance GPS (formule de Haversine) pour associer une mesure au site dans son rayon (`RadiusMeters`), détection de dépassement de seuils, agrégation des statistiques périodiques (`24h`, `7j`, `30j`).
  - Contrôleurs `LocationsController`, `ReadingsController` (`POST sensor-feed`, `GET stats`) et `AlertsController` (`GET`, `PUT mark-as-read`), testés via Swagger UI.
  - Commit : `feat(api): add locations CRUD, Haversine GPS sensor ingestion, stats and alerts endpoints`

- [ ] **Étape 5 — Notifications Push Google FCM** *(Backend)*
  - `DevicesController` (`POST /api/devices/register-fcm-token`).
  - Intégration du `FirebaseAdmin` SDK (clé de service externalisée, jamais commitée) pour envoyer les notifications Push lors d'un dépassement de seuil.
  - Commit : `feat(fcm): integrate Firebase Admin SDK push notifications and device token registration`

- [ ] **Étape 6 — Frontend Web React : Authentification & Dashboard Périodique** *(Frontend Web)*
  - Initialisation de `/frontend-web`, `AuthContext` (stockage JWT & rôle actif), client HTTP avec header `Authorization: Bearer <token>`.
  - Pages **Login** et **Dashboard Périodique** (sélecteur Site & Période `24h`/`7j`/`30j`, cartes KPI Min/Max/Moy, courbes temporelles, bandeau d'alertes récentes).
  - Commit : `feat(web): initialize React app with JWT auth and periodic monitoring dashboard`

- [ ] **Étape 7 — Frontend Web React : CRUD Sites, Alertes & Administration** *(Frontend Web)*
  - Pages **CRUD Sites & Seuils** (coordonnées GPS, rayon, limites Temp/Humidité), **Historique des Alertes** (« Marquer lu ») et **Gestion Utilisateurs** (menu réservé au rôle `Admin`).
  - Commit : `feat(web): add sites CRUD, alerts history and admin user management pages`

- [ ] **Étape 8 — Application Mobile React Native (Android + FCM) & Tests Bout-en-Bout** *(Mobile & Intégration)*
  - Initialisation de `/mobile-app` : écrans **Login** (avec enregistrement automatique du FCM Device Token), **Dashboard Mobile**, **Détail d'un Site**, **Centre d'Alertes** et réception des Push sur Android Emulator.
  - Validation complète du flux (Swagger → API → SQL Server → Web + Mobile Push) et finalisation de la documentation.
  - Commit : `feat(mobile): add React Native Android app with FCM push notifications and complete docs`

---

## Prérequis

- **.NET SDK** (8.0+ / 10.0) & **SQL Server LocalDB**
- **Node.js** (18+ LTS) & `npm`
- **Android Studio / Android Emulator** (pour l'application mobile React Native)
- **Compte Firebase** (pour Google FCM)

## Installation & Exécution

### 1. Configuration des variables d'environnement
Copiez le fichier `.env.example` vers `.env` et adaptez les valeurs (ne jamais commiter `.env`).

### 2. Backend API (`/backend-api`)
```bash
cd backend-api
dotnet restore
dotnet run --project MonitoringApi/MonitoringApi.csproj
```
En environnement de développement, Swagger UI est accessible à `/swagger` et le endpoint de santé à `/api/health`.
