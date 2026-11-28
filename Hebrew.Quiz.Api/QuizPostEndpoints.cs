using Hebrew.Quiz.Data;
using Hebrew.Quiz.Data.Entities;
using Hebrew.Quiz.Shared.DTO;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Hebrew.Quiz.Api;

public static class QuizPostEndpoints
{
    public static IEndpointRouteBuilder MapQuizPostEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");

        api.MapPost("/categories", CreateCategoryAsync);
        api.MapPost("/exercises", CreateExerciseAsync);

        var quizzes = api.MapGroup("/quizzes");
        quizzes.MapPost("/mcq", CreateMcqQuestionAsync);
        quizzes.MapPost("/multiselect", CreateMultiSelectQuestionAsync);
        quizzes.MapPost("/true-false", CreateTrueFalseQuestionAsync);
        quizzes.MapPost("/fill-in", CreateFillInQuestionAsync);
        quizzes.MapPost("/flashcards", CreateFlashcardAsync);
        quizzes.MapPost("/matching", CreateMatchPairAsync);
        quizzes.MapPost("/ordering", CreateOrderingItemAsync);

        return app;
    }

    private static async Task<Results<Created<CategoryDto>, BadRequest<string>>> CreateCategoryAsync(
        CreateCategoryRequest request,
        QuizDbContext db,
        CancellationToken ct)
    {
        var description = request.Description?.Trim();
        if (string.IsNullOrWhiteSpace(description))
            return TypedResults.BadRequest("Category description is required.");

        var exists = await db.Categories.AnyAsync(c => c.Description == description, ct);
        if (exists)
            return TypedResults.BadRequest("A category with this description already exists.");

        var entity = new CategoryEntity
        {
            Description = description
        };

        db.Categories.Add(entity);
        await db.SaveChangesAsync(ct);

        var dto = new CategoryDto(entity.Id, entity.Description);
        return TypedResults.Created($"/api/categories/{entity.Id}", dto);
    }

    private static async Task<Results<Created<ExerciseSummaryDto>, BadRequest<string>>> CreateExerciseAsync(
        CreateExerciseRequest request,
        QuizDbContext db,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.EnTitle) || string.IsNullOrWhiteSpace(request.HeTitle))
            return TypedResults.BadRequest("Both English and Hebrew titles are required.");

        var distinctCategoryIds = request.CategoryIds?.Distinct().ToArray() ?? [];
        var categories = distinctCategoryIds.Length == 0
            ? []
            : await db.Categories
                .Where(c => distinctCategoryIds.Contains(c.Id))
                .ToListAsync(ct);

        if (categories.Count != distinctCategoryIds.Length)
            return TypedResults.BadRequest("One or more specified category IDs do not exist.");

        var entity = new ExerciseEntity
        {
            EnTitle = request.EnTitle.Trim(),
            HeTitle = request.HeTitle.Trim(),
            QuizType = request.QuizType,
            SortOrder = request.SortOrder,
            IsActive = true,
            Categories = categories
        };

        db.Exercises.Add(entity);
        await db.SaveChangesAsync(ct);

        var dto = new ExerciseSummaryDto(
            entity.Id,
            entity.EnTitle,
            entity.HeTitle,
            entity.QuizType.ToString(),
            entity.SortOrder,
            entity.Categories
                .OrderBy(c => c.Description)
                .Select(c => new CategoryDto(c.Id, c.Description))
                .ToArray()
        );

        return TypedResults.Created($"/api/exercises/{entity.Id}", dto);
    }

    private static async Task<Results<Created<MultipleChoiceQuestionDto>, BadRequest<string>>> CreateMcqQuestionAsync(
        CreateMcqQuestionRequest request,
        QuizDbContext db,
        CancellationToken ct)
    {
        if (request.Options.Count < 2)
            return TypedResults.BadRequest("At least two options are required.");

        if (request.CorrectIndex < 0 || request.CorrectIndex >= request.Options.Count)
            return TypedResults.BadRequest("CorrectIndex is out of range.");

        var exercise = await FindValidExerciseAsync(db, request.ExerciseId, QuizType.MultipleChoice, ct);
        if (exercise is null)
            return TypedResults.BadRequest("Exercise not found or QuizType is not MultipleChoice.");

        var entity = new MultipleChoiceQuestionEntity
        {
            ExerciseId = exercise.Id,
            EnPrompt = request.EnPrompt.Trim(),
            HePrompt = request.HePrompt.Trim(),
            CorrectIndex = request.CorrectIndex,
            SortOrder = request.SortOrder,
            IsActive = true,
            Options = request.Options.Select(o => new MultipleChoiceOptionEntity
            {
                OptionIndex = o.OptionIndex,
                EnText = o.EnText.Trim(),
                HeText = o.HeText.Trim()
            }).ToList()
        };

        db.MultipleChoiceQuestions.Add(entity);
        await db.SaveChangesAsync(ct);

        var ordered = entity.Options.OrderBy(o => o.OptionIndex).ToList();
        var dto = new MultipleChoiceQuestionDto(
            entity.Id,
            entity.ExerciseId,
            entity.EnPrompt,
            entity.HePrompt,
            ordered.Select(o => o.EnText).ToArray(),
            ordered.Select(o => o.HeText).ToArray(),
            entity.CorrectIndex
        );

        return TypedResults.Created($"/api/quizzes/mcq/{entity.Id}", dto);
    }

    private static async Task<Results<Created<MultiSelectQuestionDto>, BadRequest<string>>> CreateMultiSelectQuestionAsync(
        CreateMultiSelectQuestionRequest request,
        QuizDbContext db,
        CancellationToken ct)
    {
        if (request.Options.Count < 2)
            return TypedResults.BadRequest("At least two options are required.");

        if (!request.Options.Any(o => o.IsCorrect))
            return TypedResults.BadRequest("At least one option must be marked IsCorrect.");

        var exercise = await FindValidExerciseAsync(db, request.ExerciseId, QuizType.MultiSelect, ct);
        if (exercise is null)
            return TypedResults.BadRequest("Exercise not found or QuizType is not MultiSelect.");

        var entity = new MultiSelectQuestionEntity
        {
            ExerciseId = exercise.Id,
            EnPrompt = request.EnPrompt.Trim(),
            HePrompt = request.HePrompt.Trim(),
            SortOrder = request.SortOrder,
            IsActive = true,
            Options = request.Options.Select(o => new MultiSelectOptionEntity
            {
                OptionIndex = o.OptionIndex,
                EnText = o.EnText.Trim(),
                HeText = o.HeText.Trim(),
                IsCorrect = o.IsCorrect
            }).ToList()
        };

        db.MultiSelectQuestions.Add(entity);
        await db.SaveChangesAsync(ct);

        var ordered = entity.Options.OrderBy(o => o.OptionIndex).ToList();
        var dto = new MultiSelectQuestionDto(
            entity.Id,
            entity.ExerciseId,
            entity.EnPrompt,
            entity.HePrompt,
            ordered.Select(o => o.EnText).ToArray(),
            ordered.Select(o => o.HeText).ToArray(),
            ordered.Where(o => o.IsCorrect).Select(o => o.OptionIndex).ToArray()
        );

        return TypedResults.Created($"/api/quizzes/multiselect/{entity.Id}", dto);
    }

    private static async Task<Results<Created<TrueFalseQuestionDto>, BadRequest<string>>> CreateTrueFalseQuestionAsync(
        CreateTrueFalseQuestionRequest request,
        QuizDbContext db,
        CancellationToken ct)
    {
        var exercise = await FindValidExerciseAsync(db, request.ExerciseId, QuizType.TrueFalse, ct);
        if (exercise is null)
            return TypedResults.BadRequest("Exercise not found or QuizType is not TrueFalse.");

        var entity = new TrueFalseQuestionEntity
        {
            ExerciseId = exercise.Id,
            EnStatement = request.EnStatement.Trim(),
            HeStatement = request.HeStatement.Trim(),
            IsTrue = request.IsTrue,
            SortOrder = request.SortOrder,
            IsActive = true
        };

        db.TrueFalseQuestions.Add(entity);
        await db.SaveChangesAsync(ct);

        var dto = new TrueFalseQuestionDto(
            entity.Id,
            entity.ExerciseId,
            entity.EnStatement,
            entity.HeStatement,
            entity.IsTrue
        );

        return TypedResults.Created($"/api/quizzes/true-false/{entity.Id}", dto);
    }

    private static async Task<Results<Created<FillInQuestionDto>, BadRequest<string>>> CreateFillInQuestionAsync(
        CreateFillInQuestionRequest request,
        QuizDbContext db,
        CancellationToken ct)
    {
        if (request.AcceptedEn.Count == 0 && request.AcceptedHe.Count == 0)
            return TypedResults.BadRequest("At least one accepted answer in English or Hebrew is required.");

        var exercise = await FindValidExerciseAsync(db, request.ExerciseId, QuizType.FillIn, ct);
        if (exercise is null)
            return TypedResults.BadRequest("Exercise not found or QuizType is not FillIn.");

        var entity = new FillInQuestionEntity
        {
            ExerciseId = exercise.Id,
            EnPrompt = request.EnPrompt.Trim(),
            HePrompt = request.HePrompt.Trim(),
            AcceptedEn = request.AcceptedEn.Where(a => !string.IsNullOrWhiteSpace(a)).Select(a => a.Trim()).ToList(),
            AcceptedHe = request.AcceptedHe.Where(a => !string.IsNullOrWhiteSpace(a)).Select(a => a.Trim()).ToList(),
            SortOrder = request.SortOrder,
            IsActive = true
        };

        db.FillInQuestions.Add(entity);
        await db.SaveChangesAsync(ct);

        var dto = new FillInQuestionDto(
            entity.Id,
            entity.ExerciseId,
            entity.EnPrompt,
            entity.HePrompt,
            entity.AcceptedEn.ToArray(),
            entity.AcceptedHe.ToArray()
        );

        return TypedResults.Created($"/api/quizzes/fill-in/{entity.Id}", dto);
    }

    private static async Task<Results<Created<FlashcardDto>, BadRequest<string>>> CreateFlashcardAsync(
        CreateFlashcardRequest request,
        QuizDbContext db,
        CancellationToken ct)
    {
        var exercise = await FindValidExerciseAsync(db, request.ExerciseId, QuizType.Flashcard, ct);
        if (exercise is null)
            return TypedResults.BadRequest("Exercise not found or QuizType is not Flashcard.");

        var entity = new FlashcardEntity
        {
            ExerciseId = exercise.Id,
            EnFront = request.EnFront.Trim(),
            HeFront = request.HeFront.Trim(),
            EnBack = request.EnBack.Trim(),
            HeBack = request.HeBack.Trim(),
            SortOrder = request.SortOrder,
            IsActive = true
        };

        db.Flashcards.Add(entity);
        await db.SaveChangesAsync(ct);

        var dto = new FlashcardDto(
            entity.Id,
            entity.ExerciseId,
            entity.EnFront,
            entity.HeFront,
            entity.EnBack,
            entity.HeBack
        );

        return TypedResults.Created($"/api/quizzes/flashcards/{entity.Id}", dto);
    }

    private static async Task<Results<Created<MatchPairDto>, BadRequest<string>>> CreateMatchPairAsync(
        CreateMatchPairRequest request,
        QuizDbContext db,
        CancellationToken ct)
    {
        var exercise = await FindValidExerciseAsync(db, request.ExerciseId, QuizType.Matching, ct);
        if (exercise is null)
            return TypedResults.BadRequest("Exercise not found or QuizType is not Matching.");

        var entity = new MatchPairEntity
        {
            ExerciseId = exercise.Id,
            EnLeft = request.EnLeft.Trim(),
            HeLeft = request.HeLeft.Trim(),
            EnRight = request.EnRight.Trim(),
            HeRight = request.HeRight.Trim(),
            SortOrder = request.SortOrder,
            IsActive = true
        };

        db.MatchPairs.Add(entity);
        await db.SaveChangesAsync(ct);

        var dto = new MatchPairDto(
            entity.Id,
            entity.ExerciseId,
            entity.EnLeft,
            entity.HeLeft,
            entity.EnRight,
            entity.HeRight
        );

        return TypedResults.Created($"/api/quizzes/matching/{entity.Id}", dto);
    }

    private static async Task<Results<Created<OrderingItemDto>, BadRequest<string>>> CreateOrderingItemAsync(
        CreateOrderingItemRequest request,
        QuizDbContext db,
        CancellationToken ct)
    {
        var exercise = await FindValidExerciseAsync(db, request.ExerciseId, QuizType.Ordering, ct);
        if (exercise is null)
            return TypedResults.BadRequest("Exercise not found or QuizType is not Ordering.");

        var entity = new OrderingItemEntity
        {
            ExerciseId = exercise.Id,
            EnText = request.EnText.Trim(),
            HeText = request.HeText.Trim(),
            CorrectOrder = request.CorrectOrder,
            SortOrder = request.SortOrder,
            IsActive = true
        };

        db.OrderingItems.Add(entity);
        await db.SaveChangesAsync(ct);

        var dto = new OrderingItemDto(
            entity.Id,
            entity.ExerciseId,
            entity.EnText,
            entity.HeText,
            entity.CorrectOrder
        );

        return TypedResults.Created($"/api/quizzes/ordering/{entity.Id}", dto);
    }

    private static Task<ExerciseEntity?> FindValidExerciseAsync(
        QuizDbContext db,
        Guid exerciseId,
        QuizType expectedType,
        CancellationToken ct)
        => db.Exercises.FirstOrDefaultAsync(
            e => e.Id == exerciseId && e.IsActive && e.QuizType == expectedType,
            ct);
}