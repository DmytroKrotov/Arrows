using Arrows.API.Extentions;
using Arrows.BLL.Interfaces;
using Arrows.BLL.Services;
using Arrows.DAL;
using Arrows.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Arrows.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services
                .AddControllers();
            builder.Services
                .AddDbContext<ArrowsDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("MSSQLServerString"))
                );
            
            builder.Services
                .AddIdentity<UserEntity,IdentityRole>(options=>
                {
                    options.Password.RequireDigit = true;
                    options.Password.RequiredLength = 8;
                })
                .AddEntityFrameworkStores<ArrowsDbContext>()
                .AddDefaultTokenProviders();
            builder.Services
                .AddScoped<IAuthService, AuthService>();
            builder.Services
                .AddScoped<IJwtTokenService,JwtTokenService>();
            builder.Services
                .AddScoped<IUserService, UserService>();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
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
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
                };
            });

            builder.Services.AddAuthorization();


            var app = builder.Build();

            
            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();

            await app.SeedRolesAsync();
            await app.SeedAdminAsync();


            app.Run();
        }
    }
}
