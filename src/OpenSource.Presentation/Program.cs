#region Usings
using Microsoft.EntityFrameworkCore;
using System;
using OpenSource.Data.Context;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using OpenSource.Ioc;
using Microsoft.Extensions.Options;
using OpenSource.Application.Utilities;
using FluentValidation.AspNetCore;
using OpenSource.Data.Configurations.Common.Base;
using OpenSource.Data.Interceptors;
#endregion

const string SpaCorsPolicyName = "SpaCorsPolicy";

var builder = WebApplication.CreateBuilder(args);

#region Services
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<AuditableInterceptor>();

// Context
builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
    options
    .UseSqlServer(
        builder.Configuration.GetConnectionString("OpenSourceConnection"),
        sqlOptions =>
        {
            sqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", CommonSchema.Name);
        })
        .AddInterceptors(serviceProvider.GetRequiredService<AuditableInterceptor>())
);

// IOC
builder.Services.AddDependencies();

// Auth
var secrectKey = builder.Configuration.GetSection("Authentication:IssuerSigningKey");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = "your_issuer",
        ValidAudience = "your_audience",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secrectKey.Value)),
    };
});

// AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

// Controllers
builder.Services.AddControllersWithViews()
    .AddFluentValidation(options =>
    {
        options.ImplicitlyValidateChildProperties = true;
        options.ImplicitlyValidateRootCollectionElements = true;
        options.RegisterValidatorsFromAssembly(System.Reflection.Assembly.GetExecutingAssembly());
    })
    .AddNewtonsoftJson(options =>
        options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
    );

builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});

builder.Services.AddMemoryCache();

builder.Services.AddCors(options =>
{
    options.AddPolicy(SpaCorsPolicyName, policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "OpenSourceProject", Version = "v1", Description = "OpenSourceProject Rest Api Services - 2025 " });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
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
#endregion

#region Build and Middleware
var app = builder.Build();

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseRouting();

app.UseCors(SpaCorsPolicyName);

app.UseAuthorization();

app.MapControllers();

app.Run();
#endregion
