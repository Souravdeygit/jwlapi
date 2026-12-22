using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
using WebApplication1.Data;

var builder = WebApplication.CreateBuilder(args);

// ✅ 1. ADD CORS SERVICE HERE
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy
            .WithOrigins(
                "https://vercel.app",
                "https://*.vercel.app",
                "http://10.71.81.183:5174",
                "http://localhost:5174",
                "http://localhost:5173",
                "http://localhost:3000"
            )
            .SetIsOriginAllowedToAllowWildcardSubdomains()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ✅ Allow larger photo uploads (up to 10 MB)
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 10 * 1024 * 1024;
});

builder.Services.AddControllers();

// Updated AddOpenApi with JWT Bearer support for Swagger UI
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        var securityScheme = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Name = "Authorization",
            Description = "Paste your JWT token below (without the 'Bearer ' prefix)."
        };

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = securityScheme;

        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });

        return Task.CompletedTask;
    });
});

// Database Context (SQLite)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 1. Add JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

// 2. Add Authorization
builder.Services.AddAuthorization();

var app = builder.Build();

// ✅ 4. AUTO-CREATE & APPLY MIGRATIONS ON STARTUP
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}

// ✅ 2. Serve uploaded photos from wwwroot/uploads
var uploadsPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "uploads");
Directory.CreateDirectory(uploadsPath);

app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads"
});

// ✅ 3. ENABLE CORS HERE (Must be before UseAuthentication & MapControllers)
app.UseCors("AllowReactApp");

// Enable Authentication BEFORE Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();


////////////////////////////////////////////////////////////////////////////////////

//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.Http.Features;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using Microsoft.OpenApi;
//using System.Text;
//using WebApplication1.Data;
//using Microsoft.Extensions.FileProviders;

//var builder = WebApplication.CreateBuilder(args);

//// ✅ 1. ADD CORS SERVICE HERE
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowReactApp", policy =>
//    {
//        policy
//            .WithOrigins(
//                "http://10.71.81.183:5174",
//                "http://localhost:5174",
//                "http://localhost:5173",
//                "http://localhost:3000"
//            )
//            .AllowAnyHeader()
//            .AllowAnyMethod();
//    });
//});

//// ✅ Allow larger photo uploads (up to 10 MB)
//builder.Services.Configure<FormOptions>(options =>
//{
//    options.MultipartBodyLengthLimit = 10 * 1024 * 1024;
//});

//builder.Services.AddControllers();

//// Updated AddOpenApi with JWT Bearer support for Swagger UI
//builder.Services.AddOpenApi(options =>
//{
//    options.AddDocumentTransformer((document, context, cancellationToken) =>
//    {
//        var securityScheme = new OpenApiSecurityScheme
//        {
//            Type = SecuritySchemeType.Http,
//            Scheme = "bearer",
//            BearerFormat = "JWT",
//            In = ParameterLocation.Header,
//            Name = "Authorization",
//            Description = "Paste your JWT token below (without the 'Bearer ' prefix)."
//        };

//        document.Components ??= new OpenApiComponents();
//        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
//        document.Components.SecuritySchemes["Bearer"] = securityScheme;

//        document.Security ??= [];
//        document.Security.Add(new OpenApiSecurityRequirement
//        {
//            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
//        });

//        return Task.CompletedTask;
//    });
//});

//// Database Context
//builder.Services.AddDbContext<AppDbContext>(options =>
//    //options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
//    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
//// 1. Add JWT Authentication
//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuer = true,
//            ValidateAudience = true,
//            ValidateLifetime = true,
//            ValidateIssuerSigningKey = true,
//            ValidIssuer = builder.Configuration["Jwt:Issuer"],
//            ValidAudience = builder.Configuration["Jwt:Audience"],
//            IssuerSigningKey = new SymmetricSecurityKey(
//                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
//        };
//    });

//// 2. Add Authorization
//builder.Services.AddAuthorization();

//var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//    app.UseSwaggerUI(options =>
//    {
//        options.SwaggerEndpoint("/openapi/v1.json", "v1");
//    });
//}

//// ✅ 2. Serve uploaded photos from wwwroot/uploads
////app.UseStaticFiles();
//var uploadsPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "uploads");
//Directory.CreateDirectory(uploadsPath);

//app.UseStaticFiles();
//app.UseStaticFiles(new StaticFileOptions
//{
//    FileProvider = new PhysicalFileProvider(uploadsPath),
//    RequestPath = "/uploads"
//});

//// ✅ 3. ENABLE CORS HERE (Must be before UseAuthentication & MapControllers)
//app.UseCors("AllowReactApp");

//// Enable Authentication BEFORE Authorization
//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();

//app.Run();
