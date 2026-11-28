using Microsoft.EntityFrameworkCore;

namespace Hebrew.Quiz.Data;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Starting QuizDbContext setup...");
        var optionsBuilder = new DbContextOptionsBuilder<QuizDbContext>();
        optionsBuilder.UseSqlite("Data Source=quiz.db"); // Use SQLite for simplicity
        using var context = new QuizDbContext(optionsBuilder.Options);

        context.Database.EnsureDeleted();
        Console.WriteLine("QuizDb deleted.");
        context.Database.EnsureCreated(); // Creates the DB if it doesn't exist
        Console.WriteLine("QuizDbContext setup complete.");
    }
}