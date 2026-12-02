# Crowd Source Ideation Solution

Crowd Source Ideation Solution (CIS) is a backend platform for collecting and evaluating ideas. Users can browse topics, submit ideas, and vote on proposals. Administrators and auditors can access rankings for topics and ideas. The platform also includes a legacy command-line tool for managing users in MySQL.

## Components

| Project | Responsibility | Technologies |
| --- | --- | --- |
| [cis-auth-api](cis-auth-api/) | Authenticates users, issues JWTs, and exposes user management endpoints. | Java 21, Spring Boot 3.4, Spring Security, JJWT, BCrypt, Spring Data JPA, Spring Data MongoDB, Maven, springdoc OpenAPI |
| [cis-main-api](cis-main-api/) | Runs the core ideation workflows for topics, ideas, votes, and statistics. | C#, .NET 10, ASP.NET Core Web API, JWT Bearer authentication, Entity Framework Core for MySQL, MongoDB .NET Driver, Swashbuckle |
| [userscli](userscli/) | Creates, reads, updates, and deletes user records directly in a MySQL database. | Java 19 compiler target, Maven, picocli, MyBatis, MySQL Connector/J |

## Architecture

Clients sign in through `POST /api/auth/login` on the authentication API. The service verifies the credentials and returns a signed JWT containing the user's ID and roles. Clients send that token in the `Authorization: Bearer <token>` header when calling protected endpoints on the main API. The main API validates the token's signature and expiration locally and uses its claims to identify the user and enforce role restrictions.

The main API is organized into four layers. **Presentation** contains HTTP controllers. **Application** implements use cases and business rules. **Domain** defines entities and repository interfaces. **Infrastructure** implements those interfaces for MySQL and MongoDB.

The APIs select their databases independently. The authentication API defaults to the `local` profile with MySQL and also supports a `mongodb` profile. The main API defaults to MongoDB in the checked-in configuration and also supports MySQL. The legacy CLI connects directly to MySQL using a MyBatis XML configuration. Its commands write password values directly, so CLI-created or updated accounts need a compatible BCrypt hash in the database to authenticate through the API.

## Local development

Install JDK 21 for the authentication API, the .NET 10 SDK for the main API, and Maven if you plan to build the CLI. Provide a running database for each API's selected configuration. The authentication API includes a Docker Compose file for MySQL 8.0 that exposes port `3307` on the host. The main API's MySQL startup path also uses Docker for database initialization and seeding.

Set the same JWT signing secret in both APIs using the configuration keys below. Use an existing account from the authentication API's selected database to sign in.

| Component | Configuration |
| --- | --- |
| Authentication API | Set `application.security.jwt.secret-key`. For MySQL, configure `spring.datasource.url`, `spring.datasource.username`, and `spring.datasource.password`. For MongoDB, activate the `mongodb` profile and configure `spring.data.mongodb.uri` and `spring.data.mongodb.database`. |
| Main API | Set `JwtSettings:SecretKey` and `DatabaseType` (`MongoDB` or `MySQL`). Set `ConnectionStrings:MongoConnection` and `MongoSettings:DatabaseName` for MongoDB or `ConnectionStrings:DefaultConnection` and the `DatabaseSeeder` settings for MySQL. |
| Legacy CLI | Pass a MyBatis XML file with `-config=<file>`. See the [CLI setup and command reference](userscli/README.md) for the required schema and configuration format. |

Run the APIs in separate terminals from the repository root.

```bash
# Start the authentication API using its Maven wrapper.
(cd cis-auth-api && bash ./mvnw spring-boot:run)

# Start the main API with its local HTTP development profile.
dotnet run --project cis-main-api/API/API.csproj --launch-profile http
```

The authentication API exposes Swagger UI at `/swagger-ui.html` on its configured port. The main API exposes Swagger UI at [http://localhost:5179/swagger](http://localhost:5179/swagger) with the HTTP development profile.

## API overview

| Service | Route | Purpose |
| --- | --- | --- |
| Authentication | `POST /api/auth/login` | Accepts `username` and `password` and returns a `token`. |
| Authentication | `/api/users` | Manages user records. |
| Main | `/api/topics` | Lists and manages ideation topics. |
| Main | `/api/topics/{topicId}/ideas` | Lists ideas for a topic and accepts new submissions. |
| Main | `/api/ideas` | Lists ideas and provides routes for managing individual submissions. |
| Main | `/api/ideas/{ideaId}/votes` | Submits or removes a vote. |
| Main | `/api/stats/top-topics`, `/api/stats/top-ideas` | Returns rankings to administrators and auditors. |

## Tests

```bash
# Run the authentication API test suite.
(cd cis-auth-api && bash ./mvnw test)

# Run the main API test suite.
dotnet test cis-main-api/API.sln
```
