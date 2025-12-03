using DocumentService.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Shared.Auth;
using System.Text;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);

// ======================================================
// ⭐ SHARED JWT CONSTANTS
// ======================================================
var key = JwtOptions.Key;
var issuer = JwtOptions.Issuer;
var audience = JwtOptions.Audience;

builder.Services.AddControllers();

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

        options.MapInboundClaims = false;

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

        // ======================================================
        // ⭐ EVENTS — EXTRACT, LOG, VALIDATE
        // ======================================================
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                // BEFORE ANY PROCESSING
                context.NoResult();

                if (context.Request.Headers.ContainsKey("Authorization"))
                {
                    var auth = context.Request.Headers["Authorization"].ToString();

                    if (auth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                        context.Token = auth.Substring("Bearer ".Length).Trim();
                    else
                        context.Token = auth.Trim();
                }

                Console.WriteLine("RECEIVED TOKEN: " + context.Token);
                return Task.CompletedTask;
            },

            OnTokenValidated = context =>
            {
                Console.WriteLine("TOKEN VALIDATED SUCCESS");
                Console.WriteLine("---- CLAIMS ----");

                foreach (var claim in context.Principal.Claims)
                {
                    Console.WriteLine($"{claim.Type} = {claim.Value}");
                }

                Console.WriteLine("----------------");
                return Task.CompletedTask;
            },

            OnAuthenticationFailed = context =>
            {
                Console.WriteLine("JWT ERROR: " + context.Exception.Message);
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// ======================================================
// ⭐ SWAGGER (Bearer support only ONCE)
// ======================================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Document Service API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste JWT as: Bearer {token}"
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
            new string[] {}
        }
    });
});

// ======================================================
// ⭐ DEPENDENCY INJECTION
// ======================================================
builder.Services.AddScoped<IDocumentService, DocumentService.Api.Services.DocumentService>();

var app = builder.Build();

// ======================================================
// ⭐ PIPELINE
// ======================================================
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();       // MUST be before Authorization
app.UseAuthorization();

app.MapControllers();

app.Run();