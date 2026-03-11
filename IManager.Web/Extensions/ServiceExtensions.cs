using IManager.Web.Interfaces.Services;
using IManager.Web.Models.Entities.User;
using IManager.Web.Services;
using Microsoft.AspNetCore.Identity;

namespace IManager.Web.Extensions;

public static class ServiceExtensions
{
    public static void AddServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IAccountService, AccountService>();
        builder.Services.AddScoped<IEmailService, EmailService>();
        builder.Services.AddScoped<IEmailSender<User>, IdentityEmailSender>();
    }
}