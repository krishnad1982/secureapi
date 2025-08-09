
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace MySecureApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var azureAdB2CConfig = builder.Configuration.GetSection("Jwt");
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("UiOnly", p =>
                    p.WithOrigins(azureAdB2CConfig["Domain"])
                     .AllowAnyHeader()
                     .AllowAnyMethod()
                     .AllowCredentials());
            });
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = azureAdB2CConfig["Authority"];
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidAudience = azureAdB2CConfig["Audience"],
                    ValidateAudience = true,
                    ValidateIssuer = true
                };
            });
            builder.Services.AddAuthorization();

            var app = builder.Build();


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors("UiOnly");
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
