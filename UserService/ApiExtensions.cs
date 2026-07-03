using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using UserService.Servises;

namespace UserService
{
    public static class ApiExtensions
    {
        public static void AddApiAuthentication(this IServiceCollection service, IConfiguration configuration, IOptions<JwtOptions> jwtOptions)
        {
            service.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, opt =>
                {
                    opt.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtOptions.Value.Issure,
                        ValidAudience = jwtOptions.Value.Audience,
                        IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                            System.Text.Encoding.UTF8.GetBytes(jwtOptions.Value.SecretKey))
                    };
                    opt.Events = new JwtBearerEvents
                    {

                        OnMessageReceived = context =>
                        {
                            context.Token = context.Request.Cookies["tasty-Cookies"];
                            return Task.CompletedTask;
                        }
                    };

                }).AddCookie(options =>
                {
                    options.Cookie.Name = "SharedAuthCookie";

                    options.Cookie.Domain = "localhost";
                    options.Cookie.HttpOnly = true;

                });

            service.AddAuthorization(options =>
            {
               
            });
        }
    } 
}
