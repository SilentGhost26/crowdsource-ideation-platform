using System.Text;
using API.Application.services;
using API.Application.services.Impl;
using API.Domain.Repository;
using API.Infrastructure.DbContext;
using API.Infrastructure.Persistence.MySQL;
using API.Infrastructure.Persistence.MongoDB;
using API.Infrastructure.Seed;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

var secretKey = builder.Configuration["JwtSettings:SecretKey"];
var keyBytes = Encoding.UTF8.GetBytes(secretKey!);

JsonWebTokenHandler.DefaultInboundClaimTypeMap.Clear();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

        ValidateIssuer = false,
        ValidateAudience = false,

        ValidateLifetime = true,
        RoleClaimType = "roles"
    };
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresa tu token JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<ITopicService, TopicService>();
builder.Services.AddScoped<ITopicStatisticService, TopicStatisticsService>();
builder.Services.AddScoped<IIdeaStatisticsService, IdeaStatisticsService>();
builder.Services.AddScoped<IIdeaService, IdeaService>();
builder.Services.AddScoped<IVoteService, VoteService>();

var databaseType = builder.Configuration["DatabaseType"];

if (databaseType.Equals("MySQL", StringComparison.OrdinalIgnoreCase))
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
    builder.Services.AddDbContext<CisDbContext>(options =>
        options.UseMySQL(connectionString));

    builder.Services.AddScoped<ITopicRepository, TopicRepositoryImpl>();
    builder.Services.AddScoped<IIdeaRepository, IdeaRepositoryImpl>();
    builder.Services.AddScoped<IVoteRepository, VoteRepositoryImpl>();

    builder.Services.AddDatabaseSeeder(options =>
    {
        var seederConfig = builder.Configuration.GetSection("DatabaseSeeder");

        options.ContainerName = seederConfig["ContainerName"];
        options.HostPort = seederConfig.GetValue<int>("HostPort");
        options.RootPassword = seederConfig["RootPassword"];
        options.DatabaseName = seederConfig["DatabaseName"];
        options.ContainerStartDelayMs = seederConfig.GetValue<int>("ContainerStartDelayMs");
        options.ConnectionRetries = seederConfig.GetValue<int>("ConnectionRetries");
        options.RetryDelayMs = seederConfig.GetValue<int>("RetryDelayMs");
    });
}
else if (databaseType.Equals("MongoDB", StringComparison.OrdinalIgnoreCase))
{
    MongoDbMappingConfig.RegisterMappings();

    var mongoConnectionString = builder.Configuration.GetConnectionString("MongoConnection");
    builder.Services.AddSingleton<IMongoClient>(new MongoClient(mongoConnectionString));

    builder.Services.AddScoped<ITopicRepository, TopicRepositoryMongoImpl>();
    builder.Services.AddScoped<IIdeaRepository, IdeaRepositoryMongoImpl>();
    builder.Services.AddScoped<IVoteRepository, VoteRepositoryMongoImpl>();
}
var app = builder.Build();

if (databaseType.Equals("MySQL", StringComparison.OrdinalIgnoreCase))
{
    await app.Services.RunDatabaseSeederAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();
app.MapControllers();

await app.RunAsync();
