using StarterTemplate.Web.Models.Configurations;
using StarterTemplate.Web.Models.Consts;
using StarterTemplate.Web.Models.Entities.User;
using StarterTemplate.Web.Models.ViewModels.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace StarterTemplate.Web.Data.Persistence;

public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    protected ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .AddJsonFile("appsettings.Development.json", optional: true)
                .Build();

            var postgresSettings = configuration.GetSection("Postgres").Get<PostgresSettings>()
                ?? throw new Exception("Postgres config not found");

            optionsBuilder.UseNpgsql(postgresSettings.ConnectionString);
        }
    }

    public DbSet<UserProfile> UserProfiles { get; set; }

    public async Task SeedDataAsync(UserManager<User> userManager, RoleManager<IdentityRole<Guid>> roleManager, RegisterViewModel adminRequest)
    {
        var retries = 1;
        while (true)
        {
            try
            {
                await Database.MigrateAsync();
                break;
            }
            catch (Npgsql.NpgsqlException ex)
            {
                Console.WriteLine($"# {retries} - Tentativa de conexão ao Postgres falha!  Error: {ex.Message}");
                retries++;
                if (retries >= 10) throw;
                await Task.Delay(2000);
            }
        }

        foreach (var role in Role.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }
        }

        var adminUser = await userManager.FindByEmailAsync(adminRequest.Email);

        if (adminUser == null)
        {
            using var transaction = Database.BeginTransaction();
            try
            {
                adminUser = new User { UserName = adminRequest.Email, Email = adminRequest.Email, EmailConfirmed = true };

                await userManager.CreateAsync(adminUser, adminRequest.Password);
                await userManager.AddToRoleAsync(adminUser, Role.Admin);

                var adminProfile = new UserProfile()
                {
                    Id = adminUser.Id,
                    FullName = "Admin User",
                    DocumentNumber = "123.456.789-09",
                    BirthDate = new DateOnly(2000, 01, 01)
                };

                var claims = new List<Claim>
            {
                new Claim("FullName", adminProfile?.FullName ?? "")
            };
                await userManager.AddClaimsAsync(adminUser, claims);

                await UserProfiles.AddAsync(adminProfile!);
                await SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                transaction.Rollback();
                throw;
            }
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Chave primária explícita para UserProfile
        modelBuilder.Entity<UserProfile>()
            .HasKey(u => u.Id);

        // 1:1 User -> UserProfile
        modelBuilder.Entity<User>()
            .HasOne(u => u.UserProfile)
            .WithOne()
            .HasForeignKey<UserProfile>(p => p.Id)
            .IsRequired();
    }
}
