# Publications Microservice API

Une API REST complète pour la gestion des publications scientifiques (Articles, Chapitres, Communications) construite avec ASP.NET Core 8.0 et Entity Framework Core.

## 🏗️ Architecture

- **Framework**: .NET 8.0
- **ORM**: Entity Framework Core 8.0
- **Base de données**: SQL Server
- **Pattern**: Repository Pattern avec Unit of Work
- **Héritage**: Table-Per-Hierarchy (TPH) pour les types de publications

## 📋 Fonctionnalités

### Publications
- ✅ CRUD complet pour Publications, Articles, Chapitres et Communications
- ✅ Recherche par titre
- ✅ Filtrage par chercheur (ID)
- ✅ Filtrage par plage de dates
- ✅ Filtrage par journal (Articles)
- ✅ Filtrage par ISBN (Chapitres)
- ✅ Filtrage par conférence (Communications)

### Architecture Technique
- ✅ Repository Pattern avec Unit of Work
- ✅ Gestion globale des erreurs avec middleware
- ✅ Validation des données
- ✅ Logging complet
- ✅ CORS configuré pour microservices
- ✅ Swagger/OpenAPI pour la documentation
- ✅ Health checks

## 🚀 Démarrage

### Prérequis
- .NET 8.0 SDK
- SQL Server (Express ou supérieur)
- Visual Studio 2022 ou VS Code

### Configuration

1. **Mettre à jour la chaîne de connexion** dans `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "myconn": "Server=VOTRE_SERVEUR;Database=Pub;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

2. **Appliquer les migrations**:
```bash
dotnet ef database update
```

3. **Lancer l'application**:
```bash
dotnet run
```

4. **Accéder à Swagger UI**: 
   - Ouvrir `https://localhost:5001` ou `http://localhost:5000`
   - Swagger est disponible à la racine en mode développement

## 📚 Endpoints API

### Publications
- `GET /api/Publications` - Liste toutes les publications
- `GET /api/Publications/{id}` - Obtient une publication par ID
- `GET /api/Publications/researcher/{researcherId}` - Publications d'un chercheur
- `GET /api/Publications/date-range?startDate={date}&endDate={date}` - Publications par plage de dates
- `GET /api/Publications/search?title={title}` - Recherche par titre
- `POST /api/Publications` - Crée une nouvelle publication
- `PUT /api/Publications/{id}` - Met à jour une publication
- `DELETE /api/Publications/{id}` - Supprime une publication

### Articles
- `GET /api/Articles` - Liste tous les articles
- `GET /api/Articles/{id}` - Obtient un article par ID
- `GET /api/Articles/researcher/{researcherId}` - Articles d'un chercheur
- `GET /api/Articles/journal/{journal}` - Articles par journal
- `POST /api/Articles` - Crée un nouvel article
- `PUT /api/Articles/{id}` - Met à jour un article
- `DELETE /api/Articles/{id}` - Supprime un article

### Chapitres
- `GET /api/Chapitres` - Liste tous les chapitres
- `GET /api/Chapitres/{id}` - Obtient un chapitre par ID
- `GET /api/Chapitres/researcher/{researcherId}` - Chapitres d'un chercheur
- `GET /api/Chapitres/isbn/{isbn}` - Chapitres par ISBN
- `POST /api/Chapitres` - Crée un nouveau chapitre
- `PUT /api/Chapitres/{id}` - Met à jour un chapitre
- `DELETE /api/Chapitres/{id}` - Supprime un chapitre

### Communications
- `GET /api/Communications` - Liste toutes les communications
- `GET /api/Communications/{id}` - Obtient une communication par ID
- `GET /api/Communications/researcher/{researcherId}` - Communications d'un chercheur
- `GET /api/Communications/conference/{conference}` - Communications par conférence
- `POST /api/Communications` - Crée une nouvelle communication
- `PUT /api/Communications/{id}` - Met à jour une communication
- `DELETE /api/Communications/{id}` - Supprime une communication

### Health Check
- `GET /health` - Vérifie l'état de santé du service

## 📊 Modèle de données

### Publication (Classe de base)
- `Id` (long) - Clé primaire
- `IdChercheur` (long) - ID du chercheur (référence externe)
- `Title` (string, max 500) - Titre de la publication
- `PublishedAt` (DateTime) - Date de publication

### Article (hérite de Publication)
- `Journal` (string, max 200) - Nom du journal
- `Doi` (string, max 100) - DOI de l'article
- `Volume` (string, max 50) - Volume du journal

### Chapitre (hérite de Publication)
- `BookTitle` (string, max 300) - Titre du livre
- `Editor` (string, max 200) - Éditeur
- `Isbn` (string, max 50) - ISBN du livre

### Communication (hérite de Publication)
- `Conference` (string, max 200) - Nom de la conférence
- `Location` (string, max 200) - Lieu de la conférence

## 🔧 Structure du projet

```
WebApplication2/
├── Controllers/          # Contrôleurs API
├── Models/              # Modèles de domaine
├── DTOs/               # Data Transfer Objects (pour séparation API/Domaine)
├── Mappers/            # Mappers pour convertir entre DTOs et entités
├── Repositories/       # Pattern Repository
├── EF/                 # DbContext et configuration EF Core
├── Middleware/         # Middleware personnalisé (gestion d'erreurs)
├── Migrations/         # Migrations de base de données
└── Program.cs          # Point d'entrée et configuration
```

## 🛠️ Technologies utilisées

- **ASP.NET Core 8.0** - Framework web
- **Entity Framework Core 8.0** - ORM
- **SQL Server** - Base de données
- **Swagger/OpenAPI** - Documentation API
- **CORS** - Support pour architecture microservices

## 📝 Notes importantes

- Les publications utilisent l'héritage Table-Per-Hierarchy (TPH), toutes les publications sont stockées dans une seule table avec un discriminator
- Le modèle `Chercheur` n'est pas géré dans ce microservice (référence externe uniquement)
- La validation est effectuée via les Data Annotations
- Le logging est configuré pour toutes les opérations importantes
- Les erreurs sont gérées globalement via un middleware personnalisé

## 🔍 Exemples de requêtes

### Créer un article
```json
POST /api/Articles
{
  "idChercheur": 1,
  "title": "Machine Learning in Healthcare",
  "publishedAt": "2024-01-15T00:00:00",
  "journal": "Nature Medicine",
  "doi": "10.1038/s41591-024-00001",
  "volume": "30"
}
```

### Créer un chapitre
```json
POST /api/Chapitres
{
  "idChercheur": 1,
  "title": "Introduction to AI",
  "publishedAt": "2024-02-20T00:00:00",
  "bookTitle": "Artificial Intelligence Handbook",
  "editor": "Academic Press",
  "isbn": "978-0123456789"
}
```

### Créer une communication
```json
POST /api/Communications
{
  "idChercheur": 1,
  "title": "Deep Learning Applications",
  "publishedAt": "2024-03-10T00:00:00",
  "conference": "ICML 2024",
  "location": "Vienna, Austria"
}
```

## ✅ Statut du projet

Le projet est **complet et fonctionnel** avec :
- ✅ Tous les endpoints CRUD implémentés
- ✅ Recherche et filtrage avancés
- ✅ Gestion d'erreurs complète
- ✅ Validation des données
- ✅ Logging et monitoring
- ✅ Documentation Swagger
- ✅ Architecture propre et maintenable

