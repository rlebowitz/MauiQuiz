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
        string lessonId,
        bool isHebrew = true,
        CancellationToken ct = default)
    {
        //if (string.IsNullOrWhiteSpace(enTitle) || string.IsNullOrWhiteSpace(heTitle))
        //    throw new InvalidOperationException("Both English and Hebrew titles are required.");
        if (string.IsNullOrWhiteSpace(enTitle) && string.IsNullOrWhiteSpace(heTitle))
            throw new InvalidOperationException("Either an English or Hebrew title is required.");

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
            Categories = categories,
            LessonId = lessonId.Trim(),
            IsHebrew = isHebrew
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

    public sealed record QuizItemSummary(
    Guid Id,
    Guid ExerciseId,
    QuizType QuizType,
    int SortOrder,
    string EnSummary,
    string HeSummary
);

    public async Task DeleteExerciseAsync(Guid exerciseId, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var exercise = await db.Exercises.FindAsync([exerciseId], ct);
        if (exercise is null)
            throw new InvalidOperationException("Exercise not found.");

        // Remove child options first (in case FK cascade is not enabled in SQLite)
        var mcqIds = await db.MultipleChoiceQuestions
            .Where(q => q.ExerciseId == exerciseId)
            .Select(q => q.Id)
            .ToListAsync(ct);
        if (mcqIds.Count > 0)
            await db.MultipleChoiceOptions.Where(o => mcqIds.Contains(o.Id)).ExecuteDeleteAsync(ct);

        var msIds = await db.MultiSelectQuestions
            .Where(q => q.ExerciseId == exerciseId)
            .Select(q => q.Id)
            .ToListAsync(ct);
        if (msIds.Count > 0)
            await db.MultiSelectOptions.Where(o => msIds.Contains(o.Id)).ExecuteDeleteAsync(ct);

        await db.MultipleChoiceQuestions.Where(q => q.ExerciseId == exerciseId).ExecuteDeleteAsync(ct);
        await db.MultiSelectQuestions.Where(q => q.ExerciseId == exerciseId).ExecuteDeleteAsync(ct);
        await db.TrueFalseQuestions.Where(q => q.ExerciseId == exerciseId).ExecuteDeleteAsync(ct);
        await db.FillInQuestions.Where(q => q.ExerciseId == exerciseId).ExecuteDeleteAsync(ct);
        await db.Flashcards.Where(q => q.ExerciseId == exerciseId).ExecuteDeleteAsync(ct);
        await db.MatchPairs.Where(q => q.ExerciseId == exerciseId).ExecuteDeleteAsync(ct);
        await db.OrderingItems.Where(q => q.ExerciseId == exerciseId).ExecuteDeleteAsync(ct);

        db.Exercises.Remove(exercise);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    }

    public async Task<List<QuizItemSummary>> GetItemsForExerciseAsync(Guid exerciseId, QuizType type, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);

        return type switch
        {
            QuizType.MultipleChoice => (await db.MultipleChoiceQuestions.AsNoTracking()
                .Where(q => q.ExerciseId == exerciseId).OrderBy(q => q.SortOrder)
                .Select(q => new QuizItemSummary(q.Id, q.ExerciseId, type, q.SortOrder, q.EnPrompt, q.HePrompt))
                .ToListAsync(ct)),

            QuizType.MultiSelect => (await db.MultiSelectQuestions.AsNoTracking()
                .Where(q => q.ExerciseId == exerciseId).OrderBy(q => q.SortOrder)
                .Select(q => new QuizItemSummary(q.Id, q.ExerciseId, type, q.SortOrder, q.EnPrompt, q.HePrompt))
                .ToListAsync(ct)),

            QuizType.TrueFalse => (await db.TrueFalseQuestions.AsNoTracking()
                .Where(q => q.ExerciseId == exerciseId).OrderBy(q => q.SortOrder)
                .Select(q => new QuizItemSummary(q.Id, q.ExerciseId, type, q.SortOrder, q.EnStatement, q.HeStatement))
                .ToListAsync(ct)),

            QuizType.FillIn => (await db.FillInQuestions.AsNoTracking()
                .Where(q => q.ExerciseId == exerciseId).OrderBy(q => q.SortOrder)
                .Select(q => new QuizItemSummary(q.Id, q.ExerciseId, type, q.SortOrder, q.EnPrompt, q.HePrompt))
                .ToListAsync(ct)),

            QuizType.Flashcard => (await db.Flashcards.AsNoTracking()
                .Where(q => q.ExerciseId == exerciseId).OrderBy(q => q.SortOrder)
                .Select(q => new QuizItemSummary(q.Id, q.ExerciseId, type, q.SortOrder, q.EnFront, q.HeFront))
                .ToListAsync(ct)),

            QuizType.Matching => (await db.MatchPairs.AsNoTracking()
                .Where(q => q.ExerciseId == exerciseId).OrderBy(q => q.SortOrder)
                .Select(q => new QuizItemSummary(q.Id, q.ExerciseId, type, q.SortOrder, q.EnLeft, q.HeLeft))
                .ToListAsync(ct)),

            QuizType.Ordering => (await db.OrderingItems.AsNoTracking()
                .Where(q => q.ExerciseId == exerciseId).OrderBy(q => q.SortOrder)
                .Select(q => new QuizItemSummary(q.Id, q.ExerciseId, type, q.SortOrder, q.EnText, q.HeText))
                .ToListAsync(ct)),

            _ => []
        };
    }

    public async Task UpdateSimpleItemAsync(
        Guid id,
        QuizType type,
        int sortOrder,
        string enPrimary,
        string hePrimary,
        string? enSecondary = null,
        string? heSecondary = null,
        bool? boolFlag = null,
        int? intFlag = null,
        CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);

        switch (type)
        {
            case QuizType.TrueFalse:
                var tf = await db.TrueFalseQuestions.FindAsync([id], ct) ?? throw new InvalidOperationException("Item not found.");
                tf.EnStatement = enPrimary.Trim();
                tf.HeStatement = hePrimary.Trim();
                tf.IsTrue = boolFlag ?? tf.IsTrue;
                tf.SortOrder = sortOrder;
                break;

            case QuizType.FillIn:
                var fi = await db.FillInQuestions.FindAsync([id], ct) ?? throw new InvalidOperationException("Item not found.");
                fi.EnPrompt = enPrimary.Trim();
                fi.HePrompt = hePrimary.Trim();
                fi.AcceptedEn = SplitCsv(enSecondary);
                fi.AcceptedHe = SplitCsv(heSecondary);
                fi.SortOrder = sortOrder;
                break;

            case QuizType.Flashcard:
                var fc = await db.Flashcards.FindAsync([id], ct) ?? throw new InvalidOperationException("Item not found.");
                fc.EnFront = enPrimary.Trim();
                fc.HeFront = hePrimary.Trim();
                fc.EnBack = (enSecondary ?? string.Empty).Trim();
                fc.HeBack = (heSecondary ?? string.Empty).Trim();
                fc.SortOrder = sortOrder;
                break;

            case QuizType.Matching:
                var mp = await db.MatchPairs.FindAsync([id], ct) ?? throw new InvalidOperationException("Item not found.");
                mp.EnLeft = enPrimary.Trim();
                mp.HeLeft = hePrimary.Trim();
                mp.EnRight = (enSecondary ?? string.Empty).Trim();
                mp.HeRight = (heSecondary ?? string.Empty).Trim();
                mp.SortOrder = sortOrder;
                break;

            case QuizType.Ordering:
                var ord = await db.OrderingItems.FindAsync([id], ct) ?? throw new InvalidOperationException("Item not found.");
                ord.EnText = enPrimary.Trim();
                ord.HeText = hePrimary.Trim();
                ord.CorrectOrder = intFlag ?? ord.CorrectOrder;
                ord.SortOrder = sortOrder;
                break;

            default:
                throw new NotSupportedException($"Use UpdateMcqAsync / UpdateMultiSelectAsync for {type}.");
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateMcqAsync(
        Guid id, string enPrompt, string hePrompt, int correctIndex, int sortOrder,
        IReadOnlyList<(int Index, string En, string He)> options, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var q = await db.MultipleChoiceQuestions.Include(x => x.Options).FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new InvalidOperationException("MCQ not found.");

        q.EnPrompt = enPrompt.Trim();
        q.HePrompt = hePrompt.Trim();
        q.CorrectIndex = correctIndex;
        q.SortOrder = sortOrder;

        db.MultipleChoiceOptions.RemoveRange(q.Options);
        q.Options = options.Select(o => new MultipleChoiceOptionEntity
        {
            OptionIndex = o.Index,
            EnText = o.En.Trim(),
            HeText = o.He.Trim()
        }).ToList();

        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateMultiSelectAsync(
        Guid id, string enPrompt, string hePrompt, int sortOrder,
        IReadOnlyList<(int Index, string En, string He, bool IsCorrect)> options, CancellationToken ct = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        var q = await db.MultiSelectQuestions.Include(x => x.Options).FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new InvalidOperationException("Multi-select question not found.");

        q.EnPrompt = enPrompt.Trim();
        q.HePrompt = hePrompt.Trim();
        q.SortOrder = sortOrder;

        db.MultiSelectOptions.RemoveRange(q.Options);
        q.Options = options.Select(o => new MultiSelectOptionEntity
        {
            OptionIndex = o.Index,
            EnText = o.En.Trim(),
            HeText = o.He.Trim(),
            IsCorrect = o.IsCorrect
        }).ToList();

        await db.SaveChangesAsync(ct);
    }

    private static List<string> SplitCsv(string? input) =>
        string.IsNullOrWhiteSpace(input)
            ? []
            : input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
}