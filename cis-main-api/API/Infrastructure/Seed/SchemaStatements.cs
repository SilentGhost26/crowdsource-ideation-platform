namespace API.Infrastructure.Seed;

public static class SchemaStatements
{
    public const string CreateDatabase = @"
        CREATE DATABASE IF NOT EXISTS `sd3`;
    ";

    public const string CreateUsersTable = @"
        CREATE TABLE IF NOT EXISTS `sd3`.`users` (
            id VARCHAR(36) NOT NULL,
            name VARCHAR(200) NOT NULL,
            login VARCHAR(20) NOT NULL,
            password VARCHAR(100) NOT NULL,
            created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
            updated_at TIMESTAMP NULL,
            deleted_at TIMESTAMP NULL,
            PRIMARY KEY (id),
            UNIQUE INDEX idx_users_id (id ASC) VISIBLE
        );
    ";

    public const string CreateRolesTable = @"
        CREATE TABLE IF NOT EXISTS `sd3`.`roles` (
            id BIGINT AUTO_INCREMENT PRIMARY KEY,
            name ENUM('ROLE_ADMIN','ROLE_AUDITOR','ROLE_USER') UNIQUE NOT NULL
        );
    ";

    public const string CreateUserRolesTable = @"
        CREATE TABLE IF NOT EXISTS `sd3`.`user_roles` (
            user_id VARCHAR(36) NOT NULL,
            role_id BIGINT NOT NULL,
            PRIMARY KEY (user_id, role_id),
            CONSTRAINT fk_user_roles_user FOREIGN KEY (user_id) REFERENCES `sd3`.`users`(id),
            CONSTRAINT fk_user_roles_role FOREIGN KEY (role_id) REFERENCES `sd3`.`roles`(id)
        );
    ";

    public const string CreateTopicsTable = @"
        CREATE TABLE IF NOT EXISTS `sd3`.`topics` (
            id VARCHAR(36) NOT NULL,
            title VARCHAR(255) NOT NULL,
            description TEXT NULL,
            user_id VARCHAR(36) NOT NULL,
            status ENUM('DRAFT','ACTIVE','INACTIVE','ARCHIVED') NOT NULL DEFAULT 'DRAFT',
            allow_comments BOOLEAN NOT NULL DEFAULT TRUE,
            allow_ideas BOOLEAN NOT NULL DEFAULT TRUE,
            is_anonymous BOOLEAN NOT NULL DEFAULT FALSE,
            is_soft_deleted BOOLEAN NOT NULL DEFAULT FALSE,
            created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
            updated_at TIMESTAMP NULL,
            deleted_at TIMESTAMP NULL,
            PRIMARY KEY (id),
            CONSTRAINT fk_topics_user FOREIGN KEY (user_id) REFERENCES `sd3`.`users`(id)
        );
    ";

    public const string CreateIdeasTable = @"
        CREATE TABLE IF NOT EXISTS `sd3`.`ideas` (
            id VARCHAR(36) NOT NULL,
            topic_id VARCHAR(36) NOT NULL,
            user_id VARCHAR(36) NULL,
            title VARCHAR(255) NOT NULL,
            description TEXT NULL,
            is_anonymous BOOLEAN NOT NULL DEFAULT FALSE,
            is_soft_deleted BOOLEAN NOT NULL DEFAULT FALSE,
            created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
            updated_at TIMESTAMP NULL,
            deleted_at TIMESTAMP NULL,
            PRIMARY KEY (id),
            CONSTRAINT fk_ideas_topic FOREIGN KEY (topic_id) REFERENCES `sd3`.`topics`(id),
            CONSTRAINT fk_ideas_user  FOREIGN KEY (user_id)  REFERENCES `sd3`.`users`(id)
        );
    ";

    public const string CreateVotesTable = @"
        CREATE TABLE IF NOT EXISTS `sd3`.`votes` (
            id VARCHAR(36) NOT NULL,
            idea_id VARCHAR(36) NOT NULL,
            user_id VARCHAR(36) NOT NULL,
            status  ENUM('LIKE','DISLIKE') NOT NULL,
            PRIMARY KEY (id),
            UNIQUE KEY unique_vote (idea_id, user_id),
            CONSTRAINT fk_votes_idea FOREIGN KEY (idea_id) REFERENCES `sd3`.`ideas`(id),
            CONSTRAINT fk_votes_user FOREIGN KEY (user_id) REFERENCES `sd3`.`users`(id)
        );
    ";
}
