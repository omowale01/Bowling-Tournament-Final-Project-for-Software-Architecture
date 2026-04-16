using BowlingTournamentSystem.App.Domain.Interfaces;
using BowlingTournamentSystem.App.Domain.Services;
using BowlingTournamentSystem.App.Persistence;
using BowlingTournamentSystem.App.Persistence.Queries;
using BowlingTournamentSystem.App.Persistence.Repositories;
using BowlingTournamentSystem.App.Queries;
using Microsoft.EntityFrameworkCore;

namespace BowlingTournamentSystem.Web;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllersWithViews();

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(connectionString));

        // Register Domain Services
        builder.Services.AddScoped<ITournamentService, TournamentService>();
        builder.Services.AddScoped<ITeamService, TeamService>();
        builder.Services.AddScoped<IRegistrationService, RegistrationService>();

        // Register Repositories
        builder.Services.AddScoped<ITournamentRepository, TournamentRepository>();
        builder.Services.AddScoped<ITeamRepository, TeamRepository>();
        builder.Services.AddScoped<IRegistrationRepository, RegistrationRepository>();

        // Register Query Handlers
        builder.Services.AddScoped<IGetTournamentListQuery, GetTournamentListQuery>();
        builder.Services.AddScoped<IGetTournamentDetailsQuery, GetTournamentDetailsQuery>();
        builder.Services.AddScoped<IGetTournamentTeamsQuery, GetTournamentTeamsQuery>();
        builder.Services.AddScoped<IGetRegistrationsListQuery, GetRegistrationsListQuery>();
        builder.Services.AddScoped<IGetTournamentSummaryQuery, GetTournamentSummaryQuery>();

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");

        // Ensure database is created
        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            dbContext.Database.EnsureCreated();
        }

        app.Run();
    }
}