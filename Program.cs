using System.Text;
using AuctionHouse_labb.Auth;
using AuctionHouse_labb.Core.Interfaces;
using AuctionHouse_labb.Core.Services;
using AuctionHouse_labb.Infrastructure.Data;
using AuctionHouse_labb.Infrastructure.Interfaces;
using AuctionHouse_labb.Infrastructure.Repos;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repos
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuctionRepository, AuctionRepository>();
builder.Services.AddScoped<IBidRepository, BidRepository>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAuctionService, AuctionService>();
builder.Services.AddScoped<IAdminService, AdminService>();

// JWT service
builder.Services.AddScoped<JwtTokenService>();

// JWT Authentication (för Postman)
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwt = builder.Configuration.GetSection("Jwt");
        var key = jwt["Key"]!;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
        };

        // Extra validering (som redan finns i din refactor)
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                try
                {
                    var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();

                    var userIdStr = context.Principal?
                        .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                    if (!int.TryParse(userIdStr, out var userId))
                    {
                        context.Fail("Invalid token.");
                        return;
                    }

                    var user = await db.Users.FindAsync(userId);

                    if (user is null || !user.IsActive)
                    {
                        context.Fail("Account is disabled.");
                    }
                }
                catch
                {
                    // Viktigt: ALDRIG 500 från auth pipeline
                    context.Fail("Auth validation failed.");
                }
            }
        };
    });

builder.Services.AddCors(opt =>
{
    opt.AddPolicy("frontend", p =>
        p.AllowAnyHeader()
         .AllowAnyMethod()
         .AllowCredentials()
         .SetIsOriginAllowed(_ => true));
});

builder.Services.AddAuthorization();

// Swagger (simpel, ingen auth-knapp)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("frontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();