using StarterTemplate.Web.Interfaces.Services;
using StarterTemplate.Web.Models.Entities.User;
using StarterTemplate.Web.Services;
using Microsoft.AspNetCore.Identity;

namespace StarterTemplate.Web.Extensions;

public static class ServiceExtensions
{
    public static void AddServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IAccountService, AccountService>();
        builder.Services.AddScoped<IEmailService, EmailService>();
        builder.Services.AddScoped<IEmailSender<User>, IdentityEmailSender>();
    }
}