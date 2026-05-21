# 🎮 PlayEconomy

PlayEconomy is a distributed microservices-based gaming marketplace application built with .NET and React.

This project is inspired by Julio Casal’s .NET Microservices course and demonstrates how to build scalable, independently deployable services using modern cloud-native architecture patterns.

---

# 🚀 Architecture Overview

The application follows a Microservices Architecture where each service owns:

- Its own business logic
- Independent database
- Deployment lifecycle
- API contracts

Services communicate using:
- REST APIs
- gRPC
- RabbitMQ Event Bus

---

# 🛠 Tech Stack

## Backend
- ASP.NET Core
- .NET 8
- Entity Framework Core
- MongoDB
- SQL Server
- RabbitMQ
- gRPC
- YARP / API Gateway
- Docker
- Kubernetes

## Frontend
- React
- TypeScript
- Axios
- React Router

## DevOps
- Docker Compose
- Kubernetes
- GitHub Actions (planned)

---

# 📦 Microservices

## Catalog Service
Handles:
- Game catalog
- Product listings
- Item management

## Inventory Service
Handles:
- User inventory
- Purchased items
- Inventory tracking

## API Gateway
Single entry point for frontend applications.

Routes requests to internal services.

---

# 🔄 Communication Patterns

## Synchronous Communication
- REST APIs
- gRPC

Used for:
- Immediate responses
- Service-to-service requests

---

## Asynchronous Communication
- RabbitMQ Event Bus

Used for:
- Event publishing
- Inventory updates
- Decoupled messaging

---

# ⚙️ Running the Project

## Prerequisites

Install:
- .NET SDK 8+
- Node.js
- Docker Desktop
- MongoDB

---

# 🔧 Backend Setup

Restore packages:

```bash
dotnet restore
```

Build solution:

```bash
dotnet build
```

Run services:

```bash
dotnet run
```

---

# 🌐 Frontend Setup

Navigate to frontend:

```bash
cd client/playeconomy-web
```

Install dependencies:

```bash
npm install
```

Run React app:

```bash
npm start
```

---

# 🐳 Docker Setup

Run all services:

```bash
docker-compose up --build
```

---

# ☸ Kubernetes Deployment

Apply Kubernetes manifests:

```bash
kubectl apply -f k8s/
```

---

# ✨ Features

- Microservices Architecture
- Independent Databases
- Dockerized Services
- Event-Driven Communication
- API Gateway Pattern
- React Frontend
- Container Orchestration
- Scalable Design

---

# 📚 Learning Objectives

This project demonstrates:

- Distributed Systems Design
- Microservices Communication
- Event-Driven Architecture
- Docker & Kubernetes
- Service Isolation
- API Gateway Pattern
- Cloud-Native Development

---

# 🔮 Future Improvements

- Distributed Caching (Redis)
- Observability & Monitoring
- OpenTelemetry
- CI/CD Pipelines
- Saga Pattern
- Service Discovery
- OAuth2 / IdentityServer

---

# 📖 Inspired By

Julio Casal’s:
“.NET Microservices – Full Course”

YouTube:
https://www.youtube.com/watch?v=ByYyk8eMG6c

---

# 🤝 Contributing

Contributions are welcome.

1. Fork the repository
2. Create feature branch
3. Commit changes
4. Push branch
5. Open Pull Request

---

# 📄 License

MIT License

---

# 👨‍💻 Author

Anuj Keshri

GitHub:
https://github.com/AnujKeshri
