using StarterTemplate.Web.Data.Repositories;
using StarterTemplate.Web.Interfaces.Repositories;

namespace StarterTemplate.Web.Extensions;

public static class RepositoryExtensions
{
    public static void AddRepositories(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IUserProfileRepository, UserProfileRepository>();
    }
}