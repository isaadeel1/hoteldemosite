using HotelBookingSystem.Core.DataLayer;
using HotelBookingSystem.Core.Infrastructure;
using HotelBookingSystem.Core.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// Cookie auth – 1 hour session timeout
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(1);
        options.SlidingExpiration = true;
        options.Cookie.Name = "HotelBooking.Auth";
    });
builder.Services.AddAuthorization();

// API base URL and HTTP client with JWT handler
var apiBaseUrl = builder.Configuration["BookingApi:BaseUrl"] ?? "https://localhost:7226";
var baseAddress = new Uri(apiBaseUrl.TrimEnd('/') + "/");

builder.Services.AddTransient<JwtBearerHandler>();
builder.Services.AddHttpClient<IBookingDataAccess, BookingApiDataAccess>(client =>
{
    client.BaseAddress = baseAddress;
}).AddHttpMessageHandler<JwtBearerHandler>();

builder.Services.AddHttpClient<IAuthDataAccess, AuthApiDataAccess>(client =>
{
    client.BaseAddress = baseAddress;
}).AddHttpMessageHandler<JwtBearerHandler>();

builder.Services.AddHttpClient<IHotelDataAccess, HotelApiDataAccess>(client =>
{
    client.BaseAddress = baseAddress;
});

builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IHotelService, HotelService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
