# API Gateway (.NET avec Ocelot)

Gateway API utilisant Ocelot avec intégration Eureka pour la découverte de services.

## Configuration

Le gateway est configuré pour :
- Découvrir les services via Eureka Server (http://localhost:8761)
- Router les requêtes vers les services enregistrés
- Rate limiting (10 requêtes par 5 secondes)
- Caching (30 secondes)

## Routes configurées

### Research Service (WebApplication1)
- **Upstream**: `/api/research/{everything}`
- **Service Name**: `research-service`
- **Méthodes**: GET, POST, PUT, DELETE

### Publications Service (WebApplication2)
- **Upstream**: `/api/publications/{everything}`
- **Service Name**: `publications-service`
- **Méthodes**: GET, POST, PUT, DELETE

## Exemples d'utilisation

- `GET https://localhost:7246/api/research/chercheurs` → Research Service
- `GET https://localhost:7246/api/publications/articles` → Publications Service

## Prérequis

- Eureka Server doit être démarré en premier
- Les services doivent être enregistrés auprès d'Eureka
