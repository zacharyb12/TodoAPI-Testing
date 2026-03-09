
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;
using TodoAPI.Domain.Data;
using TodoAPI.Repository.AuthServices;
using TodoAPI.Repository.TodoServices;
using TodoAPI.Repository.UserServices;

namespace TodoAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            // Configuration Pour Entity Framework Core

            // Recuperation de la chaine de connexion du fichier appsettings.json
            var connectionString = builder.Configuration.GetConnectionString("MyConnection");

            // Configuration de Entity Framework
            builder.Services.AddDbContext<TodoContext>(option =>
            option.UseSqlServer(connectionString)
            );

            builder.Services.AddScoped<IAuthService , AuthService>();
            builder.Services.AddScoped<IUserService,UserService>();
            builder.Services.AddScoped<ITodoService , TodoService>();


            // Add services to the container.
            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // Configuration JWT 
            // Recuperation de la clé secrète du fichier appsettings.json
            var secretKey = builder.Configuration["Jwt:SecretKey"];

            // Configuration de l'authentification JWT
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                        ValidateIssuer = false,
                        ValidateAudience = false,

                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero,

                        // Verifie le role
                        RoleClaimType = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"


                    };
                }
                );

            builder.Services.AddAuthorization();

            // Permet d'eviter les risques d'un appel circulaires entre modèles
            // Extra
            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.ReferenceHandler =
                    System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                });



            var app = builder.Build();



            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.UseAuthentication();


            app.MapControllers();

            app.Run();
        }
    }
}
