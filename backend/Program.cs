using GuessNumberApi.Endpoints;
using GuessNumberApi.Services;
using GuessNumberApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Dokumentasi OpenAPI (aktif saat Development)
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
        .UseSnakeCaseNamingConvention());

// 2. Daftarkan GameService sebagai Singleton agar memori sesi (_sessions) bertahan antar request
builder.Services.AddSingleton<GameService>();

// 3. Konfigurasi CORS agar SvelteKit (localhost:5173) diizinkan akses API ini
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// 4. Pipeline middleware HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    // Paksa HTTPS hanya di production agar dev lokal di http://localhost:5253 tidak bentrok
    app.UseHttpsRedirection();
}

// Pasang CORS sebelum endpoint dipetakan
app.UseCors("FrontendPolicy");

// 5. Daftarkan seluruh endpoint game (/api/game/start & /api/game/{id}/guess)
app.MapGameEndpoints();

app.Run();