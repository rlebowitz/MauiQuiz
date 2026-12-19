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
   
    }

}