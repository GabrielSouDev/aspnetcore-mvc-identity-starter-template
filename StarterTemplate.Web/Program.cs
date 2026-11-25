using StarterTemplate.Web.Extensions;
using StarterTemplate.Web.Middlewares;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.AddLogging();
Log.Information("Iniciando Aplicação...");

builder.AddConfigurations();
builder.AddContext();
builder.AddAuth();
builder.AddServices();
builder.AddRepositories();
builder.AddFluentValidation();
builder.AddDataProtectionConfig();
builder.AddRateLimitConfig();

var app = builder.Build();

await app.Initialize();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (!app.Environment.IsDevelopment())
    app.UseHsts();
else
    app.UseDeveloperExceptionPage();

app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");

app.UseHttpsRedirection();
app.UseRouting();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();