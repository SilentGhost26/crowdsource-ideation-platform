# CIS Main API

The Main API runs the core workflows of Crowd Source Ideation Solution. It lets authenticated users browse topics, submit ideas, and vote on proposals. Administrators and auditors can query rankings for topics and ideas.

## Architecture

| Layer | Responsibility |
| --- | --- |
| Presentation | ASP.NET Core controllers expose HTTP endpoints for topics, ideas, votes, and statistics. |
| Application | Services implement business rules and use DTOs to define requests and responses. |
| Domain | Entities and repository interfaces define the core data model and persistence contracts. |
| Infrastructure | MySQL and MongoDB repositories implement data access. The MySQL path also includes a Docker-backed database seeder. |

Clients obtain a JWT from the [Authentication API](../cis-auth-api/README.md) and send it as `Authorization: Bearer <token>`. The Main API checks the token signature and expiration locally. Application services use the user ID and roles carried in the token. The [legacy Users CLI](../userscli/README.md) manages MySQL user records, while clients sign in through the Authentication API.

## Technology stack

- C#, .NET 10, and ASP.NET Core Web API
- ASP.NET Core JWT Bearer authentication and Swashbuckle for Swagger UI
- Entity Framework Core with the MySQL provider, or the MongoDB .NET Driver
- Docker.DotNet for local MySQL provisioning and seeding
- xUnit, Moq, FluentAssertions, and Coverlet for testing and coverage

## Local setup

Install the .NET 10 SDK and run the Authentication API with a usable account. Choose a persistence backend for the Main API. MongoDB is the configured default. The MySQL startup path uses a running Docker engine.

1. Set the JWT signing secret and database configuration. Use ASP.NET Core configuration providers such as environment variables. For environment variables, use double underscores in place of colons.

   | Backend | Settings |
   | --- | --- |
   | Both backends | Set `JwtSettings:SecretKey` to the same UTF-8 signing secret configured in the Authentication API. |
   | MongoDB | Set `DatabaseType=MongoDB`, `ConnectionStrings:MongoConnection`, and `MongoSettings:DatabaseName`. Provide a reachable MongoDB instance. |
   | MySQL | Set `DatabaseType=MySQL`, `ConnectionStrings:DefaultConnection`, and the `DatabaseSeeder` settings listed below. |

   The MySQL startup seeder starts or creates the configured MySQL 8 container, prepares the schema, and loads seed data when missing. Configure `DatabaseSeeder:ContainerName`, `HostPort`, `RootPassword`, `DatabaseName`, `ContainerStartDelayMs`, `ConnectionRetries`, and `RetryDelayMs` under the `DatabaseSeeder` section. Point `DefaultConnection` at the same host port and database configured for the seeder.

2. Start the API from this directory.

   ```bash
   # Start the development profile on http://localhost:5179.
   dotnet run --project API/API.csproj --launch-profile http
   ```

3. Sign in using `POST /api/auth/login` on the Authentication API. Open the [Main API Swagger UI](http://localhost:5179/swagger), select **Authorize**, and enter the token. Use `GET /api/topics` to check authenticated access. Swagger UI is enabled in the Development environment.

## API reference

| Endpoint | Behavior |
| --- | --- |
| `GET /api/topics`, `POST /api/topics` | Lists or creates topics. |
| `GET /api/topics/{id}`, `PUT /api/topics/{id}`, `DELETE /api/topics/{id}` | Reads, updates, or deletes a topic. |
| `GET /api/topics/{topicId}/ideas`, `POST /api/topics/{topicId}/ideas` | Lists or submits ideas within a topic. |
| `GET /api/ideas` | Lists ideas. |
| `GET /api/ideas/{id}`, `PUT /api/ideas/{id}`, `DELETE /api/ideas/{id}` | Reads, updates, or deletes an idea. |
| `POST /api/ideas/{ideaId}/votes`, `DELETE /api/ideas/{ideaId}/votes` | Submits or removes the current user's vote. |
| `GET /api/stats/top-topics`, `GET /api/stats/top-ideas` | Returns rankings. Requires the administrator or auditor role. |

See Swagger UI for request schemas, query parameters, and responses.

## Tests

```bash
# Run the Main API test suite from this directory.
dotnet test API.sln
```
