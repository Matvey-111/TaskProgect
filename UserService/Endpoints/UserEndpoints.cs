using MassTransit;
using Microsoft.Win32;
using UserService.DTOs;
using UserService.Models;
using UserService.Servises;


namespace UserService.Endpoints
{
    public static class UserEndpoints
    {
        public static IEndpointRouteBuilder MapUserEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapPost("regist", Register);
            app.MapPost("login", Login);

            return app;
        }

       
        private static async Task<IResult> Register(UserRequest userRequest,UserService.Servises.UserService userService, IPublishEndpoint publishEndpoint)
        {
            var user = await userService.Register(userRequest.UserName, userRequest.Email, userRequest.Password);

            await publishEndpoint.Publish(new UserRegisteredIntegrationEvent(user.Id, user.Email));

            return Results.Ok();
        }
        private static async Task<IResult> Login(UserLogin userLogin, UserService.Servises.UserService userService, HttpContext httpContext)
        {
            var token = await userService.Login(userLogin.Email, userLogin.Password);

            httpContext.Response.Cookies.Append("tasty-Cookies",token);


            return Results.Ok(token);
        }
    }
}
