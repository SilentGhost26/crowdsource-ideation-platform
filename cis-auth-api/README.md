# CIS Authentication API

The Authentication API manages user identities for Crowd Source Ideation Solution, a platform where users submit and vote on ideas. This service verifies credentials, issues signed JSON Web Tokens (JWTs), and exposes role- and ownership-based user management endpoints. The [Main API](../cis-main-api/README.md) validates those tokens to authorize requests to the ideation platform.

## Architecture

Spring MVC controllers expose login and user management. Spring Security authenticates credentials against the configured user store using BCrypt and secures protected requests through a stateless JWT filter. The application service handles user management, using Spring Data JPA for MySQL or Spring Data MongoDB for MongoDB.

The login endpoint issues an HS256 token containing the user ID and roles. Both APIs use the same signing secret, allowing the Main API to validate the token locally. The [legacy Users CLI](../userscli/README.md) connects directly to MySQL. If it targets the same user database, passwords recorded through the CLI must be stored as BCrypt hashes to work with API login.

## Technology stack

- Java 21, Spring Boot 3.4, Spring MVC, Spring Security, and Jakarta Bean Validation
- JJWT for token signing and BCrypt for password verification
- Spring Data JPA and MySQL Connector/J, or Spring Data MongoDB
- Maven Wrapper, springdoc OpenAPI, Spring Boot Test, and JaCoCo

## Local setup

Install JDK 21. Use the included Maven Wrapper. Docker with Compose is required if you use the included MySQL container. For MongoDB, provide a reachable MongoDB instance.

1. Choose a database profile. The default `local` profile uses MySQL. To start the bundled MySQL 8.0 instance from this directory, run the following command.

   ```bash
   # Start the MySQL service on host port 3307.
   docker compose up -d db
   ```

2. Supply configuration through Spring Boot settings. For local development, you can put overrides in `config/application-local.properties` or `config/application-mongodb.properties` under this service directory, matching the selected profile. Keep credentials and signing secrets out of version control.

   | Applies to | Settings |
   | --- | --- |
   | Both profiles | Set `application.security.jwt.secret-key` to the same UTF-8 secret used by the Main API. HS256 requires at least 32 bytes. Set `application.security.jwt.expiration` in milliseconds if you need to override the token lifetime. |
   | `local` | Set `spring.datasource.url`, `spring.datasource.username`, and `spring.datasource.password`. The bundled database uses `jdbc:mysql://localhost:3307/sd3`. |
   | `mongodb` | Set `spring.data.mongodb.uri` and `spring.data.mongodb.database`. Configure `spring.data.mongodb.authentication-database` if needed for your deployment. |

3. From this directory, run one of the following commands for the selected profile.

   ```bash
   # Run with the local MySQL profile.
   bash ./mvnw spring-boot:run -Dspring-boot.run.profiles=local

   # Or run with the MongoDB profile.
   bash ./mvnw spring-boot:run -Dspring-boot.run.profiles=mongodb
   ```

4. Open [Swagger UI](http://localhost:8080/swagger-ui.html) when running on the default Spring Boot port. Sign in with an account already present in the selected store. For MySQL, [InsertDatos.sql.example](InsertDatos.sql.example) illustrates how to populate users and associate roles after schema creation.

## API reference

| Endpoint | Behavior |
| --- | --- |
| `GET /ping` | Public connectivity check. |
| `POST /api/auth/login` | Accepts a JSON body with `username` and `password` and returns a JSON object with `token`. |
| `GET /api/users` | Lists users for administrators and auditors. |
| `GET /api/users/{id}` | Reads a user for administrators, auditors, or that user. |
| `POST /api/users` | Creates a user. Requires the administrator role. |
| `PUT /api/users/{id}`, `DELETE /api/users/{id}` | Updates or deletes a user. Accessible to administrators and the corresponding user. |

Send the JWT as `Authorization: Bearer <token>` on protected requests.

## Tests

```bash
# Run the test suite with the Maven Wrapper.
bash ./mvnw test
```

The suite includes H2-backed repository tests and MongoDB integration tests. Provide a MongoDB connection for tests that exercise MongoDB.
