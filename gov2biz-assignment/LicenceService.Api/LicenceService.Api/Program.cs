using LicenceService.Api.Data;
using LicenceService.Api.Repositories;
using LicenceService.Api.Services;
using LicenceService.Api.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Shared.Auth;               
using MediatR;
using System.Text;
using Hangfire;

var builder = WebApplication.CreateBuilder(args);

// ======================================================
// ⭐ JWT FROM SHARED AUTH (no appsettings)
// ======================================================
var key = JwtOptions.Key;
var issuer = JwtOptions.Issuer;
var audience = JwtOptions.Audience;

// ======================================================
// SERVICES
// ======================================================


builder.Services.AddControllers();

builder.Services.AddHangfire(x =>
    x.UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection"))
);

builder.Services.AddHangfireServer();

// ======================================================
// ⭐ AUTHENTICATION + JWT
// ======================================================
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,

            ValidateAudience = true,
            ValidAudience = audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

// ======================================================
// ⭐ SWAGGER (Bearer support)
// ======================================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "License Service API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste token as `Bearer {your JWT}`"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
            new string[]{}
        }
    });
});

// ======================================================
// DATABASE + DI
// ======================================================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<NotificationClient>();

// ⭐ KEEP THIS (CQRS)
builder.Services.AddMediatR(typeof(Program));    // <-- added back
builder.Services.AddHttpClient();


var app = builder.Build();

// ======================================================
// PIPELINE
// ======================================================
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.UseHangfireDashboard();

RecurringJob.AddOrUpdate(
    "license-renewal-job",
    () => Console.WriteLine("Renewal job executed " + DateTime.Now),
    Cron.MinuteInterval(1)  // Every 1 minute
);

app.MapControllers();

app.Run();