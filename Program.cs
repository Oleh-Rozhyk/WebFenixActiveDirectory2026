using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection;
using WebFenixActiveDirectory2026.Models;
using WebFenixActiveDirectory2026.Services;
using System.IO;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);


// ключи шифровання
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo("/DataProtection-Keys"))

    .SetApplicationName("MyApp");



// Add services to the container.
builder.Services.AddControllersWithViews();

// ---
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(3); //  час життя сесії

                options.Cookie.Name = ".WebFenix.Session";

                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true; //  потрібно для GDPR

                // 🔥 ОЦЕ ВАЖЛИВО ДЛЯ DOCKER + HTTP
                // options.Cookie.SecurePolicy = CookieSecurePolicy.None;
                // options.Cookie.SameSite = SameSiteMode.Lax;
            });



// --- Cookie authentication для форми логіну
// builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//     .AddCookie(options =>
//     {
//         options.LoginPath = "Home/LogIn";
//         options.ExpireTimeSpan = TimeSpan.FromHours(1);
//     });



builder.Services.AddScoped<ILdapService, LdapService>();

builder.Services.AddScoped<ILdapSettingsService, LdapSettingsService>();







var app = builder.Build();



// Configure the HTTP request pipeline.
// if (!app.Environment.IsDevelopment())
// {
//     app.UseExceptionHandler("/Home/Error");
//     // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//     app.UseHsts();
// }

// app.UseHttpsRedirection();

app.UseStaticFiles();

// Перехоплення CryptographicException для session cookie
// app.Use(async (context, next) =>
// {
//     try
//     {
//         await next();
//     }
//     catch (CryptographicException)
//     {
//         // Видаляємо биту сесійну cookie
//         context.Response.Cookies.Delete(".AspNetCore.Session");
//         context.Response.Cookies.Delete(".AspNetCore.Antiforgery.N96TiKu3c0M");

//         // Перенаправляємо на головну
//         context.Response.Redirect("/Home/LogIn");
//         return;
//     }
// });




app.UseRouting();

app.UseSession();

// ---
app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
