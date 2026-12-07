using System.Text;
using KoperasiAPI.Data;
using KoperasiAPI.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using KoperasiAPI.Services;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
// Aktivasi lisensi gratis Community untuk QuestPDF & daftarkan service laporan
QuestPDF.Settings.License = LicenseType.Community;
builder.Services.AddScoped<LaporanExportService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 1. Konfigurasi Swagger agar ada tombol "Authorize" (gembok) untuk tes JWT Token
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Koperasi Digital API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Tempelkan token JWT hasil login di sini (tanpa kata 'Bearer')."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// 2. Daftarkan PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Daftarkan Autentikasi JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key belum diatur di appsettings.Development.json");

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
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// 4. Auto-Seed 1 akun Admin default saat pertama kali jalan (jika belum ada)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Pengguna.Any(p => p.Peran == "Admin"))
    {
        db.Pengguna.Add(new Pengguna
        {
            Email = "admin@koperasi.id",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            Peran = "Admin",
            Aktif = true,
            DibuatPada = DateTime.UtcNow
        });
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReact");
app.UseAuthentication(); // WAJIB sebelum UseAuthorization!
app.UseAuthorization();
app.MapControllers();

app.Run();