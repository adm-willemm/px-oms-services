# iThuba Microservice Backend Documentation

Welcome to the documentation for our Microservice Backend project! This guide provides a comprehensive overview of the project's structure, architecture, and key components. Whether you're a developer contributing or a team member seeking understanding, you're in the right place.

## Table of Contents

1. [Introduction](#introduction)
2. [Project Structure](#project-structure)
3. [Architecture Overview](#architecture-overview)
4. [Shared Library - BuildingBlocks](#shared-library-buildingblocks)
5. [Microservices](#microservices)
    - [Retailer Microservice](#retailer-microservice)
    - [Case Management Microservice](#case-management-microservice)
6. [Database](#database)
7. [Dockerization](#dockerization)
    - [Development Environment](#development-environment)
    - [Production Environment](#production-environment)
8. [Unit Testing](#unit-testing)
9. [Usage of Shared Components](#usage-of-shared-components)
    - [ApiManager](#http-service-abstraction)
    - [CacheManager](#cachemanager-with-redis)
    - [BaseQuery](#stored-procedures-with-dapper)
    - [ValidationManager](#validation-manager)
    - [OMSResponse](#global-response-class-omsresponse)
10. [Getting Started](#getting-started)
11. [Contributing](#contributing)
12. [License](#license)

## Introduction

Our Microservice Backend project uses .NET 6 and follows a microservices architecture for modularity, scalability, and maintainability. 
It comprises 4 microservices for now: 
Retailer API, Case Management API, Utilities API, Warehouse API using Entity Framework Core, CQRS, Stored Procedures, Dapper, Docker, and more.

## Project Structure

The project is structured as follows:

iThuba Microservice Backend

 ───src
│   │
│   └───BuildingBlocks
│       │
│       └───BuildingBlocks.Domain
│       │   │   Constants
│       │   │   Entities
│       │   │   Enums
│       │   │   Models
│       │   │   ...
│       │
│       └───BuildingBlocks.Infrastructure
│       │   │
│       │   └───ApiManager
│       │   └───CacheManager
│       │   └───RepositoryManager
│       │   └───ValidationManager
│       │   └───Helpers
│       │   └───ExtensionsManager
│       │   │   │   ...
│       │
│       └───BuildingBlocks.Test
│
│   └───WMS
│       │
│       └───Services
│       │   │
│       │   └───Case
│       │   │   │   OMS.WMS.CaseManagement.Api
│       │   │   │   OMS.WMS.CaseManagement.Service
│       │   │
│       │   └───Retailer
│       │   │   │   ...
│       │   │
│       │   └───Utilities
│       │   │   │   ...
│
└───docker-compose
       |───docker-compose.yml
       |───docker-compose.prod.yml


- `docker-compose.yml` and `docker-compose.prod.yml` define Docker configs.
- `src` contains microservice source and the shared library.

## Architecture Overview

Our microservices follow a CQRS architecture, with the Retailer backend utilizing Entity Framework Core and the Case Management backend employing Stored Procedures and Dapper. 
This architecture promotes separation of concerns and allows for efficient query and command handling.

## Shared Library - BuildingBlocks

`BuildingBlocks.Infrastructure` offers shared features:
- `BuildingBlocks.Domain`: Domain entities and models.
- `BuildingBlocks.Infrastructure`: Abstractions for HTTP service, Redis caching, Dapper stored procedures, validation manager, and `OMSResponse`.

## Microservices

### Retailer Microservice

The Retailer Microservice handles retailer-related functionalities. 
It leverages Entity Framework Core for data access and CQRS for command and query separation. 
Unit tests cover critical scenarios.

### Case Management Microservice

The Case Management Microservice focuses on case-related operations. 
It employs Stored Procedures and Dapper for efficient data retrieval and manipulation. 
Comprehensive unit tests ensure reliability.

## Database

Both microservices share a common SQL Server database. 
This centralizes data storage, facilitating data consistency and integrity.

## Dockerization

### Development Environment

Use `docker-compose.yml` for development. Run `docker-compose -f docker-compose.yml -f docker-compose.override.yml up -d` to start services.

### Production Environment

For production, use `docker-compose.prod.yml`. Deploy using `docker-compose -f docker-compose.yml -f docker-compose.prod.yml up -d`.

## Unit Testing

Unit tests are crucial for maintaining code quality. 
We've provided unit tests for the microservices and the `BuildingBlocks.Infrastructure` library using the Moq framework.

## Usage of Shared Components

The `BuildingBlocks.Infrastructure` library serves as a cornerstone for our microservices, providing a suite of shared functionalities and abstractions. 
These components are designed to enhance code reusability and maintainability across microservices.

`ApiService`
The HTTP service abstraction simplifies making HTTP requests to microservice backends. 
Check `BuildingBlocks.Infrastructure.ApiManager` for details.

`CacheManager`
The CacheManager facilitates caching with Redis for improved performance. 
Refer to `BuildingBlocks.Infrastructure.CacheManager`.

`BaseQuery`
For stored procedures, we've created a convenient abstraction with Dapper. 
See `BuildingBlocks.Infrastructure.RepositoryManager.Dapper`.

`ValidationManager`
Our validation manager simplifies input validation. 
Auto-registered fluent validation rules are available in `BuildingBlocks.Infrastructure.ValidationManager`.

`OMSResponse`
The OMSResponse Global response class provides standardized response methods for consistency across microservices. 

Explore BuildingBlocks.Domain.Models.Response.OMSResponse for more.

### HTTP Service Abstraction

`ApiManager` in `BuildingBlocks.Infrastructure` simplify HTTP requests to microservice backends.

### CacheManager with Redis

`CacheManager` in `BuildingBlocks.Infrastructure` integrate Redis-based caching into microservices for performance.

### Stored Procedures with Dapper

`BaseQuery` in `BuildingBlocks.Infrastructure` streamlines stored procedure use with Dapper.

### Validation Manager

`ValidationManager` in `BuildingBlocks.Infrastructure` simplifies input validation with fluent validation rules.

### Global Response Class - OMSResponse

`OMSResponse` in `BuildingBlocks.Domain` standardizes responses across microservices.

## Getting Started

1. Clone the repository.
2. Set up Docker and Docker Compose.
3. Choose Docker config (`docker-compose.yml` for dev, `docker-compose.prod.yml` for prod).
4. Run Docker commands to start services.
5. Utilize microservices and shared components from `BuildingBlocks`.

## Contributing

1. Fork the repository.
2. Create a feature branch.
3. Implement changes and write tests.
4. Open a pull request with details.

## License

Licensed under the [MIT License](LICENSE).

Feel free to reach out for questions or clarifications. 

Happy coding!