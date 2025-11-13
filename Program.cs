using Filme.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// -------------------------------------------------------------
// 🔧 CONFIGURARE BAZĂ DE DATE (SQLite local)
// -------------------------------------------------------------
var path = Path.Combine(Directory.GetCurrentDirectory(), "filme.db");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={Path.Combine(Directory.GetCurrentDirectory(), "filme.db")}"));
// -------------------------------------------------------------
// 🔐 AUTENTIFICARE ȘI AUTORIZARE (bazată pe cookie-uri)
// -------------------------------------------------------------
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.Cookie.Name = "FilmeAuth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.None;

        options.Events.OnRedirectToLogin = context =>
        {
            // Evită redirect pe API — trimite 401
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = 401;
                return Task.CompletedTask;
            }

            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ClientPolicy", policy => policy.RequireRole("Client"));
    options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));
});

// -------------------------------------------------------------
// 🧱 CONTROLLERE ȘI SERVICII
// -------------------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// -------------------------------------------------------------
// 🚀 CONSTRUIREA APLICAȚIEI
// -------------------------------------------------------------
var app = builder.Build();







using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    Console.WriteLine($"📁 Baza de date folosită: {context.Database.GetConnectionString()}");

    // ✅ Creează tabelele dacă nu există
    context.Database.EnsureCreated();

    // ✅ Populează baza cu date (o singură dată)
    DatabaseSeeder.Seed(context);
}




// 🌐 CONFIGURARE PIPELINE (la rulare)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseStaticFiles(); // dacă ai fișiere HTML/CSS/JS
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// -------------------------------------------------------------
// 🏠 Redirecționează rădăcina către index.htm (dacă există)
// -------------------------------------------------------------
app.MapGet("/", context =>
{
    context.Response.Redirect("/index.htm");
    return Task.CompletedTask;
});
// -------------------------------------------------------------
// ▶️ PORNIRE APLICAȚIE
// -------------------------------------------------------------
app.Run();
