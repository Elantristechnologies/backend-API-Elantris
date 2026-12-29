using HRPortal.API.Data;
using HRPortal.API.Models;
using HRPortal.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
using static HRPortal.API.Controllers.TravelMasterController;
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseWebRoot("wwwroot");

// allow localhost + LAN IP
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5000);
});


builder.Services.AddControllers();

// 🔐 JWT setup
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);



// Program.cs அல்லது Startup.cs
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // 1. முக்கியம்: Audience check-ஐ false பண்ண வேண்டும் (இதுதான் இப்போது error தருகிறது)
            ValidateAudience = false,

            // 2. Issuer check-ஐயும் false பண்ணலாம் (அல்லது Suite Backend-ன் Issuer-ஐ அனுமதிக்கலாம்)
            ValidateIssuer = false,

            // 3. Token expiry check
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,

            // 4. Suite Backend-ல் என்ன Secret Key வைத்திருக்கிறார்களோ, அதே Key-ஐ இங்கும் வைக்க வேண்டும்
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });
builder.Services.AddAuthorization();


// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
//----for Distonse api ---//

builder.Services.AddHttpClient();




// DB - CHANGED FROM Npgsql TO SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddDbContext<CommonDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("CommonDb")));

// Task_Manager Database
builder.Services.AddDbContext<TaskManagerDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("TaskManagerConnection")));

//----------Email setUp----//

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddScoped<EmailService>();

builder.Services.AddScoped<CommonEmailService>();

// Swagger
builder.Services.AddEndpointsApiExplorer();

//builder.Services.AddSwaggerGen(c =>
//{
//    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
//});

builder.Services.AddSwaggerGen(options =>
{
    options.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());


    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
        });
});


var app = builder.Build();
app.UseSwagger(c =>
{
    c.PreSerializeFilters.Add((swagger, httpReq) =>
    {
        swagger.Servers = new List<OpenApiServer>
        {
            new OpenApiServer
            {
                Url = $"{httpReq.Scheme}://{httpReq.Host.Value}"
            }
        };
    });
});



app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "HRPortal API v1");
    c.RoutePrefix = "swagger";
});




app.UseStaticFiles();
app.UseRouting();

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();



//using HRPortal.API.Data;
//using HRPortal.API.Models;
//using HRPortal.API.Services;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.SqlServer;
//using Microsoft.IdentityModel.Tokens;
//using Microsoft.OpenApi;
//using System.Text;
//using static HRPortal.API.Controllers.TravelMasterController;

//var builder = WebApplication.CreateBuilder(args);

//builder.WebHost.UseWebRoot("wwwroot");

//// ==========================================
//// KESTREL CONFIGURATION
//// ==========================================

//builder.WebHost.ConfigureKestrel(options =>
//{
//    options.ListenAnyIP(5000);
//});

//builder.Services.AddControllers();

//// ==========================================
//// JWT AUTHENTICATION
//// ==========================================

//var jwtKey = builder.Configuration["Jwt:Key"];
//var jwtIssuer = builder.Configuration["Jwt:Issuer"];
//var jwtAudience = builder.Configuration["Jwt:Audience"];

//if (string.IsNullOrWhiteSpace(jwtKey) ||
//    string.IsNullOrWhiteSpace(jwtIssuer) ||
//    string.IsNullOrWhiteSpace(jwtAudience))
//{
//    throw new InvalidOperationException(
//        "JWT configuration is missing in appsettings.json."
//    );
//}

//builder.Services
//    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//    .AddJwtBearer(options =>
//    {
//        options.TokenValidationParameters =
//            new TokenValidationParameters
//            {
//                ValidateIssuerSigningKey = true,

//                IssuerSigningKey = new SymmetricSecurityKey(
//                    Encoding.UTF8.GetBytes(jwtKey)
//                ),

//                ValidateIssuer = true,
//                ValidIssuer = jwtIssuer,

//                ValidateAudience = true,
//                ValidAudience = jwtAudience,

//                ValidateLifetime = true,

//                ClockSkew = TimeSpan.FromMinutes(1)
//            };

//        options.Events = new JwtBearerEvents
//        {
//            OnAuthenticationFailed = context =>
//            {
//                Console.WriteLine(
//                    "JWT Authentication Failed: " +
//                    context.Exception.Message
//                );

//                return Task.CompletedTask;
//            }
//        };
//    });

//builder.Services.AddAuthorization();

//// ==========================================
//// CORS
//// ==========================================

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowFrontend", policy =>
//    {
//        policy.AllowAnyOrigin()
//              .AllowAnyHeader()
//              .AllowAnyMethod();
//    });
//});

//// ==========================================
//// HTTP CLIENT
//// ==========================================

//builder.Services.AddHttpClient();

//// ==========================================
//// DATABASE CONFIGURATION
//// ==========================================

//builder.Services.AddDbContext<ApplicationDbContext>(options =>
//    options.UseSqlServer(
//        builder.Configuration.GetConnectionString("DefaultConnection")
//    )
//);

//builder.Services.AddDbContext<CommonDbContext>(options =>
//    options.UseSqlServer(
//        builder.Configuration.GetConnectionString("CommonDb")
//    ));

//// Task Manager Database

//builder.Services.AddDbContext<TaskManagerDbContext>(options =>
//    options.UseSqlServer(
//        builder.Configuration.GetConnectionString("TaskManagerConnection")
//    )
//);

//// ==========================================
//// EMAIL CONFIGURATION
//// ==========================================

//builder.Services.Configure<EmailSettings>(
//    builder.Configuration.GetSection("EmailSettings")
//);

//builder.Services.AddScoped<EmailService>();

//builder.Services.AddScoped<CommonEmailService>();

//// ==========================================
//// SWAGGER
//// ==========================================

//builder.Services.AddEndpointsApiExplorer();

//builder.Services.AddSwaggerGen(options =>
//{
//    options.ResolveConflictingActions(
//        apiDescriptions => apiDescriptions.First()
//    );

//    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//    {
//        Name = "Authorization",
//        Type = SecuritySchemeType.Http,
//        Scheme = "bearer",
//        BearerFormat = "JWT",
//        In = ParameterLocation.Header,
//        Description = "Enter your JWT token"
//    });

//    options.AddSecurityRequirement(document =>
//        new OpenApiSecurityRequirement
//        {
//            [new OpenApiSecuritySchemeReference("Bearer", document)] =
//                new List<string>()
//        });
//});

//// ==========================================
//// BUILD APPLICATION
//// ==========================================

//var app = builder.Build();

//// ==========================================
//// SWAGGER MIDDLEWARE
//// ==========================================

//app.UseSwagger(c =>
//{
//    c.PreSerializeFilters.Add((swagger, httpReq) =>
//    {
//        swagger.Servers = new List<OpenApiServer>
//        {
//            new OpenApiServer
//            {
//                Url = $"{httpReq.Scheme}://{httpReq.Host.Value}"
//            }
//        };
//    });
//});

//app.UseSwaggerUI(c =>
//{
//    c.SwaggerEndpoint(
//        "/swagger/v1/swagger.json",
//        "HRPortal API v1"
//    );

//    c.RoutePrefix = "swagger";
//});

//// ==========================================
//// MIDDLEWARE
//// ==========================================

//app.UseStaticFiles();

//app.UseRouting();

//app.UseCors("AllowFrontend");

//app.UseAuthentication();

//app.UseAuthorization();

//app.MapControllers();

//app.Run();