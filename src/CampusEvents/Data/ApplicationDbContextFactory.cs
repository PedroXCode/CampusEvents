using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace CampusEvents.Data;

public sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var env = args.SkipWhile(x => x != "--environment").Skip(1).FirstOrDefault()
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";
        var dir = Directory.GetCurrentDirectory();
        var appDir = Path.Combine(dir, "src", "CampusEvents");
        if (!File.Exists(Path.Combine(dir, "CampusEvents.csproj")) && Directory.Exists(appDir)) dir = appDir;
        var config = new ConfigurationBuilder().SetBasePath(dir)
            .AddJsonFile("appsettings.json", optional:true)
            .AddJsonFile($"appsettings.{env}.json", optional:true);
        if (env == "Development") config.AddUserSecrets<Program>(optional:true);
        var cs = config.AddEnvironmentVariables().Build().GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Configure the authorized DefaultConnection for EF migrations.");
        return new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer(cs).Options);
    }
}
