using IManager.Web.Data.Repositories;
using IManager.Web.Interfaces.Repositories;

namespace IManager.Web.Extensions;

public static class RepositoryExtensions
{
    public static void AddRepositories(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IUserProfileRepository, UserProfileRepository>();
    }
}