using Hebrew.Quiz.Data;
using Hebrew.Quiz.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hebrew.Quiz.Winforms.Services;

public sealed class QuizDataService(IDbContextFactory<QuizDbContext> dbFactory)
{
    public async Task EnsureDatabaseAsync(CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        await db.Database.EnsureCreatedAsync(ct);
    }

    public async Task<List<CategoryEntity>> GetCategoriesAsync(CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        return await db.Categories.AsNoTracking().OrderBy(c => c.Description).ToListAsync(ct);
    }

    public async Task<List<ExerciseEntity>> GetExercisesAsync(QuizType? type = null, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var q = db.Exercises.AsNoTracking().Include(e => e.Categories).Where(e => e.IsActive);
        if (type.HasValue)
            q = q.Where(e => e.QuizType == type.Value);
        return await q.OrderBy(e => e.SortOrder).ToListAsync(ct);
    }

    public async Task<CategoryEntity> AddCategoryAsync(string description, CancellationToken ct = default)
    {
        var trimmed = description.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
            throw new InvalidOperationException("Category description is required.");

        await using var db = await dbFactory.CreateDbContextAsync(ct);
        if (await db.Categories.AnyAsync(c => c.Description == trimmed, ct))
            throw new InvalidOperationException("A category with this description already exists.");

        var entity = new CategoryEntity { Description = trimmed };
        db.Categories.Add(entity);
        await db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task<ExerciseEntity> AddExerciseAsync(
        string enTitle,
        string heTitle,
        QuizType quizType,
        int sortOrder,
        Guid? categoryId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(enTitle) || string.IsNullOrWhiteSpace(heTitle))
            throw new InvalidOperationException("Both English and Hebrew titles are required.");

        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var categories = new List<CategoryEntity>();
        if (categoryId.HasValue && categoryId.Value != Guid.Empty)
        {
            var cat = await db.Categories.FindAsync([categoryId.Value], ct);
            if (cat is not null) categories.Add(cat);
        }

        var entity = new ExerciseEntity
        {
            EnTitle = enTitle.Trim(),
            HeTitle = heTitle.Trim(),
            QuizType = quizType,
            SortOrder = sortOrder,
            IsActive = true,
            Categories = categories
        };
        db.Exercises.Add(entity);
        await db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task AddMcqAsync(
        Guid exerciseId, string enPrompt, string hePrompt, int correctIndex, int sortOrder,
        IReadOnlyList<(int Index, string En, string He)> options, CancellationToken ct = default)
    {
        if (options.Count < 2) throw new InvalidOperationException("At least two options are required.");
        if (correctIndex < 0 || correctIndex >= options.Count) throw new InvalidOperationException("CorrectIndex is out of range.");

        await using var db = await dbFactory.CreateDbContextAsync(ct);
        await EnsureExerciseAsync(db, exerciseId, QuizType.MultipleChoice, ct);

        db.MultipleChoiceQuestions.Add(new MultipleChoiceQuestionEntity
        {
            ExerciseId = exerciseId,
            EnPrompt = enPrompt.Trim(),
            HePrompt = hePrompt.Trim(),
            CorrectIndex = correctIndex,
            SortOrder = sortOrder,
            IsActive = true,
            Options = options.Select(o => new MultipleChoiceOptionEntity
            {
                OptionIndex = o.Index,
                EnText = o.En.Trim(),
                HeText = o.He.Trim()
            }).ToList()
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task AddMultiSelectAsync(
        Guid exerciseId, string enPrompt, string hePrompt, int sortOrder,
        IReadOnlyList<(int Index, string En, string He, bool IsCorrect)> options, CancellationToken ct = default)
    {
        if (options.Count < 2) throw new InvalidOperationException("At least two options are required.");
        if (!options.Any(o => o.IsCorrect)) throw new InvalidOperationException("At least one option must be marked IsCorrect.");

        await using var db = await dbFactory.CreateDbContextAsync(ct);
        await EnsureExerciseAsync(db, exerciseId, QuizType.MultiSelect, ct);

        db.MultiSelectQuestions.Add(new MultiSelectQuestionEntity
        {
            ExerciseId = exerciseId,
            EnPrompt = enPrompt.Trim(),
            HePrompt = hePrompt.Trim(),
            SortOrder = sortOrder,
            IsActive = true,
            Options = options.Select(o => new MultiSelectOptionEntity
            {
                OptionIndex = o.Index,
                EnText = o.En.Trim(),
                HeText = o.He.Trim(),
                IsCorrect = o.IsCorrect
            }).ToList()
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task AddTrueFalseAsync(
        Guid exerciseId, string enStatement, string heStatement, bool isTrue, int sortOrder, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        await EnsureExerciseAsync(db, exerciseId, QuizType.TrueFalse, ct);

        db.TrueFalseQuestions.Add(new TrueFalseQuestionEntity
        {
            ExerciseId = exerciseId,
            EnStatement = enStatement.Trim(),
            HeStatement = heStatement.Trim(),
            IsTrue = isTrue,
            SortOrder = sortOrder,
            IsActive = true
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task AddFillInAsync(
        Guid exerciseId, string enPrompt, string hePrompt, int sortOrder,
        IReadOnlyList<string> acceptedEn, IReadOnlyList<string> acceptedHe, CancellationToken ct = default)
    {
        var en = acceptedEn.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).ToList();
        var he = acceptedHe.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).ToList();
        if (en.Count == 0 && he.Count == 0)
            throw new InvalidOperationException("At least one accepted answer in English or Hebrew is required.");

        await using var db = await dbFactory.CreateDbContextAsync(ct);
        await EnsureExerciseAsync(db, exerciseId, QuizType.FillIn, ct);

        db.FillInQuestions.Add(new FillInQuestionEntity
        {
            ExerciseId = exerciseId,
            EnPrompt = enPrompt.Trim(),
            HePrompt = hePrompt.Trim(),
            AcceptedEn = en,
            AcceptedHe = he,
            SortOrder = sortOrder,
            IsActive = true
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task AddFlashcardAsync(
        Guid exerciseId, string enFront, string heFront, string enBack, string heBack, int sortOrder, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        await EnsureExerciseAsync(db, exerciseId, QuizType.Flashcard, ct);

        db.Flashcards.Add(new FlashcardEntity
        {
            ExerciseId = exerciseId,
            EnFront = enFront.Trim(),
            HeFront = heFront.Trim(),
            EnBack = enBack.Trim(),
            HeBack = heBack.Trim(),
            SortOrder = sortOrder,
            IsActive = true
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task AddMatchPairAsync(
        Guid exerciseId, string enLeft, string heLeft, string enRight, string heRight, int sortOrder, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        await EnsureExerciseAsync(db, exerciseId, QuizType.Matching, ct);

        db.MatchPairs.Add(new MatchPairEntity
        {
            ExerciseId = exerciseId,
            EnLeft = enLeft.Trim(),
            HeLeft = heLeft.Trim(),
            EnRight = enRight.Trim(),
            HeRight = heRight.Trim(),
            SortOrder = sortOrder,
            IsActive = true
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task AddOrderingItemAsync(
        Guid exerciseId, string enText, string heText, int correctOrder, int sortOrder, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        await EnsureExerciseAsync(db, exerciseId, QuizType.Ordering, ct);

        db.OrderingItems.Add(new OrderingItemEntity
        {
            ExerciseId = exerciseId,
            EnText = enText.Trim(),
            HeText = heText.Trim(),
            CorrectOrder = correctOrder,
            SortOrder = sortOrder,
            IsActive = true
        });
        await db.SaveChangesAsync(ct);
    }

    private static async Task EnsureExerciseAsync(QuizDbContext db, Guid exerciseId, QuizType expectedType, CancellationToken ct)
    {
        var exists = await db.Exercises.AnyAsync(
            e => e.Id == exerciseId && e.IsActive && e.QuizType == expectedType, ct);
        if (!exists)
            throw new InvalidOperationException($"Selected exercise is missing or not of type {expectedType}.");
    }
}