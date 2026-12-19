using Hebrew.Quiz.Data;
using Hebrew.Quiz.Winforms.Services;
using Microsoft.EntityFrameworkCore;

namespace Hebrew.Quiz.Winforms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var dbPath = Path.Combine(AppContext.BaseDirectory, "quiz.db");
        var options = new DbContextOptionsBuilder<QuizDbContext>()
            .UseSqlite($"Data Source={dbPath}")
            .Options;

        var factory = new SimpleDbContextFactory(options);
        var dataService = new QuizDataService(factory);

        dataService.EnsureDatabaseAsync().GetAwaiter().GetResult();

        Application.Run(new MainForm(dataService));
    }

    private sealed class SimpleDbContextFactory(DbContextOptions<QuizDbContext> options)
        : IDbContextFactory<QuizDbContext>
    {
        public QuizDbContext CreateDbContext() => new(options);
    }
}