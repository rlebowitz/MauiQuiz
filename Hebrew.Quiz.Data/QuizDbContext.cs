using Hebrew.Quiz.Data.Configurations;
using Hebrew.Quiz.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Xml;

namespace Hebrew.Quiz.Data;

public class QuizDbContext(DbContextOptions<QuizDbContext> options) : DbContext(options)
{
    public DbSet<CategoryEntity> Categories => Set<CategoryEntity>();
    public DbSet<ExerciseEntity> Exercises => Set<ExerciseEntity>();

    public DbSet<MultipleChoiceQuestionEntity> MultipleChoiceQuestions => Set<MultipleChoiceQuestionEntity>();
    public DbSet<MultipleChoiceOptionEntity> MultipleChoiceOptions => Set<MultipleChoiceOptionEntity>();
    public DbSet<MultiSelectQuestionEntity> MultiSelectQuestions => Set<MultiSelectQuestionEntity>();
    public DbSet<MultiSelectOptionEntity> MultiSelectOptions => Set<MultiSelectOptionEntity>();
    public DbSet<TrueFalseQuestionEntity> TrueFalseQuestions => Set<TrueFalseQuestionEntity>();
    public DbSet<FillInQuestionEntity> FillInQuestions => Set<FillInQuestionEntity>();
    public DbSet<FlashcardEntity> Flashcards => Set<FlashcardEntity>();
    public DbSet<MatchPairEntity> MatchPairs => Set<MatchPairEntity>();
    public DbSet<OrderingItemEntity> OrderingItems => Set<OrderingItemEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //base.OnModelCreating(modelBuilder);
       //
       modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        //new FillInQuestionConfiguration().Configure(modelBuilder.Entity<FillInQuestionEntity>());
        //new FlashcardConfiguration().Configure(modelBuilder.Entity<FlashcardEntity>());
        //new MatchPairConfiguration().Configure(modelBuilder.Entity<MatchPairEntity>());
        //new MultipleChoiceQuestionConfiguration().Configure(modelBuilder.Entity<MultipleChoiceQuestionEntity>());
        //new MultiSelectQuestionConfiguration().Configure(modelBuilder.Entity<MultiSelectQuestionEntity>());
        //new MultipleChoiceOptionConfiguration().Configure(modelBuilder.Entity<MultipleChoiceOptionEntity>());
        //new MultiSelectOptionConfiguration().Configure(modelBuilder.Entity<MultiSelectOptionEntity>());
        //new OrderingItemConfiguration().Configure(modelBuilder.Entity<OrderingItemEntity>());
        //new TrueFalseQuestionConfiguration().Configure(modelBuilder.Entity<TrueFalseQuestionEntity>());
        //new CategoryConfiguration().Configure(modelBuilder.Entity<CategoryEntity>());
        //new ExerciseConfiguration().Configure(modelBuilder.Entity<ExerciseEntity>());
        
    }

}