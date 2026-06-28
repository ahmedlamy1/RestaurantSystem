using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RestaurantSystem.Core.Interfaces;
using RestaurantSystem.Infrastructure.Data;
using RestaurantSystem.Infrastructure.Repositories;
using RestaurantSystem.Infrastructure.Services;
using System.Text;
using RestaurantSystem.API.Middleware;
using RestaurantSystem.API.Services;
using RestaurantSystem.API.Hubs;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Auth Service
builder.Services.AddScoped<IAuthService, AuthService>();

// Category Service
builder.Services.AddScoped<ICategoryService, CategoryService>();

// MenuItem Service
builder.Services.AddScoped<IMenuItemService, MenuItemService>();

// Order Service
builder.Services.AddScoped<IOrderService, OrderService>();

// Payment Service
builder.Services.AddScoped<IPaymentService, PaymentService>();

// Review Service
builder.Services.AddScoped<IReviewService, ReviewService>();

// Dashboard Service
builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddScoped<FileUploadService>();

// SignalR
builder.Services.AddSignalR();

// JWT Authentication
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

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseMiddleware<ExceptionMiddleware>();
app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.MapHub<NotificationHub>("/hubs/notification");

app.Run();