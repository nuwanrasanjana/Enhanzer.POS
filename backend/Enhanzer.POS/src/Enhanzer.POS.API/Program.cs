using Enhanzer.POS.Application.Interfaces.Repositories;
using Enhanzer.POS.Application.Interfaces.Services;
using Enhanzer.POS.Application.Services;
using Enhanzer.POS.Infrastructure.Data;
using Enhanzer.POS.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);

    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;

    // Allow the cookie in cross-site requests
    options.Cookie.SameSite = SameSiteMode.None;

    // SameSite=None requires Secure
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

builder.Services.AddScoped<ILocationDetailRepository, LocationDetailRepository>();
builder.Services.AddScoped<IItemRepository, ItemRepository>();
builder.Services.AddScoped<ILocationDetailService, LocationDetailService>();
builder.Services.AddScoped<IItemService, ItemService>();
builder.Services.AddHttpClient<IAuthService, AuthService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("AngularPolicy");

app.UseSession();

app.UseAuthorization();

app.MapControllers();

app.Run();