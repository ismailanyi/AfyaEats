using AfyaEats.Data;
using AfyaEats.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity; // Correct - Using statement for Identity
using Microsoft.EntityFrameworkCore;
using AfyaEats.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure DbContext
builder.Services.AddDbContext<AfyaEatsContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("DefaultConnection"))
);


// Configure Authentication (Cookie) - CORRECT and well-configured
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme) // Use CookieAuthenticationDefaults.AuthenticationScheme as default scheme
    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options => // Configure Cookie Authentication Handler
    {
        options.Cookie.Name = ".AfyaEatsAuth"; // Good practice
        options.LoginPath = "/User/Login";      // Correct
        options.LogoutPath = "/User/Logout";     // Correct
        options.AccessDeniedPath = "/User/AccessDenied"; // Correct
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Good
        options.SlidingExpiration = true;           // Good
        options.Cookie.HttpOnly = true;           // Good - Security
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Good - Security (use HTTPS)
        options.Cookie.SameSite = SameSiteMode.Lax;     // Good - Security (CSRF)
    });

// Configure Authorization Policies - CORRECT
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin")); // Correct
    // You can define other policies here if needed
});

builder.Services.AddTransient<IEmailSender, EmailSender>();


var app = builder.Build();

  // **CRITICAL: Add this line to enable Authorization logging**

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Correct order for Authentication and Authorization middleware
app.UseAuthentication(); // Correct placement
app.UseAuthorization();  // Correct placement

// Routing Configuration - CORRECT


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"); // Correct default route

app.Run();
