using API.Infrastructure.Seed;
using Xunit;

namespace Test.Infrastructure.Seed;

public sealed class SchemaStatementsTests
{
    [Fact]
    public void CreateDatabase_ShouldContainIfNotExists()
    {
        Assert.Contains("IF NOT EXISTS", SchemaStatements.CreateDatabase,
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CreateDatabase_ShouldTarget_Sd3()
    {
        Assert.Contains("sd3", SchemaStatements.CreateDatabase,
            StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(SchemaStatements.CreateUsersTable, "users")]
    [InlineData(SchemaStatements.CreateRolesTable, "roles")]
    [InlineData(SchemaStatements.CreateUserRolesTable, "user_roles")]
    [InlineData(SchemaStatements.CreateTopicsTable, "topics")]
    [InlineData(SchemaStatements.CreateIdeasTable, "ideas")]
    [InlineData(SchemaStatements.CreateVotesTable, "votes")]
    public void AllTableStatements_ShouldContain_IfNotExists(string sql, string tableName)
    {
        Assert.Contains("IF NOT EXISTS", sql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(tableName, sql, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CreateUsersTable_ShouldHave_UuidPrimaryKey()
    {
        Assert.Contains("VARCHAR(36)", SchemaStatements.CreateUsersTable,
            StringComparison.OrdinalIgnoreCase);
        Assert.Contains("PRIMARY KEY", SchemaStatements.CreateUsersTable,
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CreateUsersTable_ShouldHave_SoftDeleteColumns()
    {
        Assert.Contains("deleted_at", SchemaStatements.CreateUsersTable);
        Assert.Contains("updated_at", SchemaStatements.CreateUsersTable);
    }

    [Fact]
    public void CreateRolesTable_ShouldContain_AllThreeRoleEnumValues()
    {
        Assert.Contains("ROLE_ADMIN", SchemaStatements.CreateRolesTable);
        Assert.Contains("ROLE_AUDITOR", SchemaStatements.CreateRolesTable);
        Assert.Contains("ROLE_USER", SchemaStatements.CreateRolesTable);
    }

    [Fact]
    public void CreateUserRolesTable_ShouldHave_BothForeignKeys()
    {
        Assert.Contains("fk_user_roles_user", SchemaStatements.CreateUserRolesTable);
        Assert.Contains("fk_user_roles_role", SchemaStatements.CreateUserRolesTable);
    }

    [Fact]
    public void CreateTopicsTable_ShouldContain_AllStatusValues()
    {
        Assert.Contains("DRAFT", SchemaStatements.CreateTopicsTable);
        Assert.Contains("ACTIVE", SchemaStatements.CreateTopicsTable);
        Assert.Contains("INACTIVE", SchemaStatements.CreateTopicsTable);
        Assert.Contains("ARCHIVED", SchemaStatements.CreateTopicsTable);
    }

    [Fact]
    public void CreateTopicsTable_ShouldHave_ForeignKeyToUsers()
    {
        Assert.Contains("fk_topics_user", SchemaStatements.CreateTopicsTable);
    }

    [Fact]
    public void CreateIdeasTable_ShouldHave_ForeignKeyToTopicsAndUsers()
    {
        Assert.Contains("fk_ideas_topic", SchemaStatements.CreateIdeasTable);
        Assert.Contains("fk_ideas_user", SchemaStatements.CreateIdeasTable);
    }

    [Fact]
    public void CreateVotesTable_ShouldContain_UniqueVoteConstraint()
    {
        Assert.Contains("unique_vote", SchemaStatements.CreateVotesTable);
    }

    [Fact]
    public void CreateVotesTable_ShouldContain_LikeDislikeEnum()
    {
        Assert.Contains("LIKE", SchemaStatements.CreateVotesTable);
        Assert.Contains("DISLIKE", SchemaStatements.CreateVotesTable);
    }
}