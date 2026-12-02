using BCrypt.Net;
using Docker.DotNet;
using Docker.DotNet.Models;
using Microsoft.Extensions.Logging;
using MySqlConnector;

namespace API.Infrastructure.Seed;

public sealed class DatabaseSeeder : IDatabaseSeeder
{
    private readonly DatabaseSeedOptions _options;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(DatabaseSeedOptions options, ILogger<DatabaseSeeder> logger)
    {
        _options = options;
        _logger = logger;
    }

    public async Task EnsureAsync(CancellationToken cancellationToken = default)
    {
        await EnsureContainerRunningAsync(cancellationToken);
        await EnsureSchemaAsync(cancellationToken);
        await EnsureSeedDataAsync(cancellationToken);

        _logger.LogInformation("Database seed completed successfully.");
    }

// Docker Config
    private async Task EnsureContainerRunningAsync(CancellationToken cancellationToken)
    {
        using var dockerClient = new DockerClientConfiguration().CreateClient();

        var containers = await dockerClient.Containers.ListContainersAsync(
            new ContainersListParameters { All = true }, cancellationToken);

        var existing = containers.FirstOrDefault(c =>
            c.Names.Any(n => n.TrimStart('/') == _options.ContainerName));

        if (existing is null)
        {
            _logger.LogInformation(
                "Container '{Name}' not found. Creating and starting it.",
                _options.ContainerName);

            await CreateAndStartContainerAsync(dockerClient, cancellationToken);
        }
        else if (existing.State != "running")
        {
            _logger.LogInformation(
                "Container '{Name}' exists but is not running (state: {State}). Starting it.",
                _options.ContainerName, existing.State);

            await dockerClient.Containers.StartContainerAsync(existing.ID, null, cancellationToken);
        }
        else
        {
            _logger.LogInformation(
                "Container '{Name}' is already running.", _options.ContainerName);
            return;
        }

        _logger.LogInformation(
            "Waiting {Ms}ms for MySQL to initialize...", _options.ContainerStartDelayMs);

        await Task.Delay(_options.ContainerStartDelayMs, cancellationToken);
    }

    private async Task CreateAndStartContainerAsync(IDockerClient dockerClient, CancellationToken cancellationToken)
    {
        var containerPort = "3306/tcp";

        var createResponse = await dockerClient.Containers.CreateContainerAsync(
            new CreateContainerParameters
            {
                Name = _options.ContainerName,
                Image = "mysql:8",
                Env =
                [
                    $"MYSQL_ROOT_PASSWORD={_options.RootPassword}",
                    $"MYSQL_DATABASE={_options.DatabaseName}"
                ],
                HostConfig = new HostConfig
                {
                    PortBindings = new Dictionary<string, IList<PortBinding>>
                    {
                        [containerPort] =
                        [
                            new PortBinding
                            {
                                HostIP   = "0.0.0.0",
                                HostPort = _options.HostPort.ToString()
                            }
                        ]
                    }
                },
                ExposedPorts = new Dictionary<string, EmptyStruct>
                {
                    [containerPort] = new()
                }
            }, cancellationToken);

        await dockerClient.Containers.StartContainerAsync(createResponse.ID, null, cancellationToken);

        _logger.LogInformation(
            "Container '{Name}' created and started (ID: {Id}).",
            _options.ContainerName, createResponse.ID[..12]);
    }

// Schema Creation
    private async Task EnsureSchemaAsync(CancellationToken cancellationToken)
    {
        var connection = await OpenConnectionWithRetryAsync(cancellationToken);
        await using (connection)
        {
            _logger.LogInformation("Applying schema DDL.");

            var statements = new[]
            {
                SchemaStatements.CreateDatabase,
                SchemaStatements.CreateUsersTable,
                SchemaStatements.CreateRolesTable,
                SchemaStatements.CreateUserRolesTable,
                SchemaStatements.CreateTopicsTable,
                SchemaStatements.CreateIdeasTable,
                SchemaStatements.CreateVotesTable
            };

            foreach (var sql in statements)
            {
                await using var cmd = new MySqlCommand(sql, connection);
                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }

            _logger.LogInformation("Schema DDL applied successfully.");
        }
    }

// Seed Data

    private async Task EnsureSeedDataAsync(CancellationToken cancellationToken)
    {
        var connection = await OpenConnectionWithRetryAsync(cancellationToken);
        await using (connection)
        {
            if (!await IsTableEmptyAsync(connection, "users", cancellationToken))
            {
                _logger.LogInformation("Seed data already present. Skipping.");
                return;
            }

            _logger.LogInformation("Inserting seed data...");

            // Static UUIDs
            const string adminUserId = "a1b2c3d4-e5f6-7890-abcd-ef1234567890";
            const string topicId = "b2c3d4e5-f6a7-8901-bcde-f12345678901";
            const string ideaId = "c3d4e5f6-a7b8-9012-cdef-123456789012";
            const string voteId = "d4e5f6a7-b8c9-0123-defa-234567890123";

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword("prueba123", workFactor: 12);

            await InsertAdminUserAsync(connection, adminUserId, hashedPassword, cancellationToken);
            var insertedRoleIds = await InsertRolesAsync(connection, cancellationToken);
            await InsertUserRoleAsync(connection, adminUserId, insertedRoleIds.AdminRoleId, cancellationToken);
            await InsertTopicAsync(connection, topicId, adminUserId, cancellationToken);
            await InsertIdeaAsync(connection, ideaId, topicId, adminUserId, cancellationToken);
            await InsertVoteAsync(connection, voteId, ideaId, adminUserId, cancellationToken);

            _logger.LogInformation("Seed data inserted successfully.");
        }
    }

    private static async Task InsertAdminUserAsync(
        MySqlConnection connection,
        string userId,
        string hashedPassword,
        CancellationToken cancellationToken)
    {
        const string sql = @"
            INSERT INTO `sd3`.`users` (id, name, login, password)
            VALUES (@id, @name, @login, @password);
        ";

        await using var cmd = new MySqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@id", userId);
        cmd.Parameters.AddWithValue("@name", "Usuario Prueba Admin");
        cmd.Parameters.AddWithValue("@login", "usuario_prueba");
        cmd.Parameters.AddWithValue("@password", hashedPassword);

        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task<(long AdminRoleId, long AuditorRoleId, long UserRoleId)>
        InsertRolesAsync(MySqlConnection connection, CancellationToken cancellationToken)
    {
        const string insertSql = @"
            INSERT IGNORE INTO `sd3`.`roles` (name) VALUES
                ('ROLE_ADMIN'),
                ('ROLE_AUDITOR'),
                ('ROLE_USER');
        ";

        await using var insertCmd = new MySqlCommand(insertSql, connection);
        await insertCmd.ExecuteNonQueryAsync(cancellationToken);

        await using var queryCmd = new MySqlCommand(string.Empty, connection);

        queryCmd.CommandText = "SELECT id FROM `sd3`.`roles` WHERE name = 'ROLE_ADMIN';";
        var adminId = Convert.ToInt64(await queryCmd.ExecuteScalarAsync(cancellationToken));

        queryCmd.CommandText = "SELECT id FROM `sd3`.`roles` WHERE name = 'ROLE_AUDITOR';";
        var auditorId = Convert.ToInt64(await queryCmd.ExecuteScalarAsync(cancellationToken));

        queryCmd.CommandText = "SELECT id FROM `sd3`.`roles` WHERE name = 'ROLE_USER';";
        var userId = Convert.ToInt64(await queryCmd.ExecuteScalarAsync(cancellationToken));

        return (adminId, auditorId, userId);
    }

    private static async Task InsertUserRoleAsync(
        MySqlConnection connection,
        string userId,
        long roleId,
        CancellationToken cancellationToken)
    {
        const string sql = @"
            INSERT IGNORE INTO `sd3`.`user_roles` (user_id, role_id)
            VALUES (@userId, @roleId);
        ";

        await using var cmd = new MySqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@userId", userId);
        cmd.Parameters.AddWithValue("@roleId", roleId);

        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task InsertTopicAsync(
        MySqlConnection connection,
        string topicId,
        string userId,
        CancellationToken cancellationToken)
    {
        const string sql = @"
            INSERT INTO `sd3`.`topics`
                (id, title, description, user_id, status)
            VALUES
                (@id, @title, @description, @userId, 'ACTIVE');
        ";

        await using var cmd = new MySqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@id", topicId);
        cmd.Parameters.AddWithValue("@title", "Topico Prueba");
        cmd.Parameters.AddWithValue("@description", "Descripcion del topico de prueba para validacion inicial del sistema.");
        cmd.Parameters.AddWithValue("@userId", userId);

        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task InsertIdeaAsync(
        MySqlConnection connection,
        string ideaId,
        string topicId,
        string userId,
        CancellationToken cancellationToken)
    {
        const string sql = @"
            INSERT INTO `sd3`.`ideas`
                (id, topic_id, user_id, title, description)
            VALUES
                (@id, @topicId, @userId, @title, @description);
        ";

        await using var cmd = new MySqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@id", ideaId);
        cmd.Parameters.AddWithValue("@topicId", topicId);
        cmd.Parameters.AddWithValue("@userId", userId);
        cmd.Parameters.AddWithValue("@title", "Idea Prueba");
        cmd.Parameters.AddWithValue("@description", "Descripcion de la idea de prueba para validacion inicial del sistema.");

        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task InsertVoteAsync(
        MySqlConnection connection,
        string voteId,
        string ideaId,
        string userId,
        CancellationToken cancellationToken)
    {
        const string sql = @"
            INSERT INTO `sd3`.`votes` (id, idea_id, user_id, status)
            VALUES (@id, @ideaId, @userId, 'LIKE');
        ";

        await using var cmd = new MySqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@id", voteId);
        cmd.Parameters.AddWithValue("@ideaId", ideaId);
        cmd.Parameters.AddWithValue("@userId", userId);

        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

// MySQL Connection
    private MySqlConnection BuildConnection()
    {
        var csb = new MySqlConnectionStringBuilder
        {
            Server = "127.0.0.1",
            Port = (uint)_options.HostPort,
            UserID = "root",
            Password = _options.RootPassword,
            AllowUserVariables = true,
            ConnectionTimeout = 10
        };
        return new MySqlConnection(csb.ToString());
    }

// Retry logic for opening MySQL connection, with logging of attempts and delays.

    private async Task<MySqlConnection> OpenConnectionWithRetryAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= _options.ConnectionRetries; attempt++)
        {
            try
            {
                var conn = BuildConnection();
                await conn.OpenAsync(cancellationToken);
                _logger.LogInformation("MySQL connection established on attempt {Attempt}.", attempt);
                return conn;
            }
            catch (MySqlException ex)
            {
                _logger.LogWarning(
                    "MySQL connection attempt {Attempt}/{Max} failed: {Message}",
                    attempt, _options.ConnectionRetries, ex.Message);

                if (attempt == _options.ConnectionRetries)
                    throw;

                await Task.Delay(_options.RetryDelayMs, cancellationToken);
            }
        }

        throw new InvalidOperationException("Failed to connect to MySQL.");
    }

    private static async Task<bool> IsTableEmptyAsync(
        MySqlConnection connection,
        string tableName,
        CancellationToken cancellationToken)
    {
        var sql = $"SELECT COUNT(*) FROM `sd3`.`{tableName}`;";
        await using var cmd = new MySqlCommand(sql, connection);
        var count = Convert.ToInt64(await cmd.ExecuteScalarAsync(cancellationToken));
        return count == 0;
    }
}
