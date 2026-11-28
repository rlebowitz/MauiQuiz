using Hebrew.Quiz.Data;
using Hebrew.Quiz.Data.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Hebrew.Quiz.Shared.DTO;   

namespace Hebrew.Quiz.Api;

public static class QuizEndpoints
{
    public static IEndpointRouteBuilder MapQuizEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");

        // Categories & Exercises
        api.MapGet("/categories", GetCategoriesAsync);
        api.MapGet("/exercises", GetExercisesAsync);

        // Per-Type Quiz Endpoints
        var quizzes = api.MapGroup("/quizzes");
        quizzes.MapGet("/multiplechoice", GetMcqQuestionsAsync);
        quizzes.MapGet("/multiselect", GetMultiSelectQuestionsAsync);
        quizzes.MapGet("/true-false", GetTrueFalseQuestionsAsync);
        quizzes.MapGet("/fill-in", GetFillInQuestionsAsync);
        quizzes.MapGet("/flashcards", GetFlashcardsAsync);
        quizzes.MapGet("/matching", GetMatchPairsAsync);
        quizzes.MapGet("/ordering", GetOrderingItemsAsync);

        return app;
    }

    private static async Task<Ok<CategoryDto[]>> GetCategoriesAsync(
        QuizDbContext db,
        CancellationToken ct)
    {
        var items = await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Description)
            .Select(c => new CategoryDto(c.Id, c.Description))
            .ToArrayAsync(ct);

        return TypedResults.Ok(items);
    }

    private static async Task<Ok<ExerciseSummaryDto[]>> GetExercisesAsync(
        QuizDbContext db,
        Guid? categoryId,
        QuizType? quizType,
        CancellationToken ct)
    {
        var query = db.Exercises
            .AsNoTracking()
            .Where(e => e.IsActive);

        if (categoryId.HasValue)
            query = query.Where(e => e.Categories.Any(c => c.Id == categoryId.Value));

        if (quizType.HasValue)
            query = query.Where(e => e.QuizType == quizType.Value);

        var items = await query
            .OrderBy(e => e.SortOrder)
            .Select(e => new ExerciseSummaryDto(
                e.Id,
                e.EnTitle,
                e.HeTitle,
                e.QuizType.ToString(),
                e.SortOrder,
                e.Categories
                    .OrderBy(c => c.Description)
                    .Select(c => new CategoryDto(c.Id, c.Description))
                    .ToArray()
            ))
            .ToArrayAsync(ct);

        return TypedResults.Ok(items);
    }

    private static async Task<Ok<MultipleChoiceQuestionDto[]>> GetMcqQuestionsAsync(
        QuizDbContext db,
        Guid? exerciseId,
        CancellationToken ct)
    {
        var query = db.MultipleChoiceQuestions
            .AsNoTracking()
            .Where(q => q.IsActive && q.Exercise != null && q.Exercise.IsActive && q.Exercise.QuizType == QuizType.MultipleChoice);

        if (exerciseId.HasValue)
            query = query.Where(q => q.ExerciseId == exerciseId.Value);

        var items = await query
            .OrderBy(q => q.SortOrder)
            .Select(q => new MultipleChoiceQuestionDto(
                q.Id,
                q.ExerciseId,
                q.EnPrompt,
                q.HePrompt,
                q.Options.OrderBy(o => o.OptionIndex).Select(o => o.EnText).ToArray(),
                q.Options.OrderBy(o => o.OptionIndex).Select(o => o.HeText).ToArray(),
                q.CorrectIndex
            ))
            .ToArrayAsync(ct);

        return TypedResults.Ok(items);
    }

    private static async Task<Ok<MultiSelectQuestionDto[]>> GetMultiSelectQuestionsAsync(
        QuizDbContext db,
        Guid? exerciseId,
        CancellationToken ct)
    {
        var query = db.MultiSelectQuestions
            .AsNoTracking()
            .Where(q => q.IsActive && q.Exercise != null && q.Exercise.IsActive && q.Exercise.QuizType == QuizType.MultiSelect);

        if (exerciseId.HasValue)
            query = query.Where(q => q.ExerciseId == exerciseId.Value);

        var items = await query
            .OrderBy(q => q.SortOrder)
            .Select(q => new MultiSelectQuestionDto(
                q.Id,
                q.ExerciseId,
                q.EnPrompt,
                q.HePrompt,
                q.Options.OrderBy(o => o.OptionIndex).Select(o => o.EnText).ToArray(),
                q.Options.OrderBy(o => o.OptionIndex).Select(o => o.HeText).ToArray(),
                q.Options
                    .Where(o => o.IsCorrect)
                    .OrderBy(o => o.OptionIndex)
                    .Select(o => o.OptionIndex)
                    .ToArray()
            ))
            .ToArrayAsync(ct);

        return TypedResults.Ok(items);
    }

    private static async Task<Ok<TrueFalseQuestionDto[]>> GetTrueFalseQuestionsAsync(
        QuizDbContext db,
        Guid? exerciseId,
        CancellationToken ct)
    {
        var query = db.TrueFalseQuestions
            .AsNoTracking()
            .Where(q => q.IsActive && q.Exercise != null && q.Exercise.IsActive && q.Exercise.QuizType == QuizType.TrueFalse);

        if (exerciseId.HasValue)
            query = query.Where(q => q.ExerciseId == exerciseId.Value);

        var items = await query
            .OrderBy(q => q.SortOrder)
            .Select(q => new TrueFalseQuestionDto(
                q.Id,
                q.ExerciseId,
                q.EnStatement,
                q.HeStatement,
                q.IsTrue
            ))
            .ToArrayAsync(ct);

        return TypedResults.Ok(items);
    }

    private static async Task<Ok<FillInQuestionDto[]>> GetFillInQuestionsAsync(
        QuizDbContext db,
        Guid? exerciseId,
        CancellationToken ct)
    {
        var query = db.FillInQuestions
            .AsNoTracking()
            .Where(q => q.IsActive && q.Exercise != null && q.Exercise.IsActive && q.Exercise.QuizType == QuizType.FillIn);

        if (exerciseId.HasValue)
            query = query.Where(q => q.ExerciseId == exerciseId.Value);

        var items = await query
            .OrderBy(q => q.SortOrder)
            .Select(q => new FillInQuestionDto(
                q.Id,
                q.ExerciseId,
                q.EnPrompt,
                q.HePrompt,
                q.AcceptedEn.ToArray(),
                q.AcceptedHe.ToArray()
            ))
            .ToArrayAsync(ct);

        return TypedResults.Ok(items);
    }

    private static async Task<Ok<FlashcardDto[]>> GetFlashcardsAsync(
        QuizDbContext db,
        Guid? exerciseId,
        CancellationToken ct)
    {
        var query = db.Flashcards
            .AsNoTracking()
            .Where(c => c.IsActive && c.Exercise != null && c.Exercise.IsActive && c.Exercise.QuizType == QuizType.Flashcard);

        if (exerciseId.HasValue)
            query = query.Where(c => c.ExerciseId == exerciseId.Value);

        var items = await query
            .OrderBy(c => c.SortOrder)
            .Select(c => new FlashcardDto(
                c.Id,
                c.ExerciseId,
                c.EnFront,
                c.HeFront,
                c.EnBack,
                c.HeBack
            ))
            .ToArrayAsync(ct);

        return TypedResults.Ok(items);
    }

    private static async Task<Ok<MatchPairDto[]>> GetMatchPairsAsync(
        QuizDbContext db,
        Guid? exerciseId,
        CancellationToken ct)
    {
        var query = db.MatchPairs
            .AsNoTracking()
            .Where(p => p.IsActive && p.Exercise != null && p.Exercise.IsActive && p.Exercise.QuizType == QuizType.Matching);

        if (exerciseId.HasValue)
            query = query.Where(p => p.ExerciseId == exerciseId.Value);

        var items = await query
            .OrderBy(p => p.SortOrder)
            .Select(p => new MatchPairDto(
                p.Id,
                p.ExerciseId,
                p.EnLeft,
                p.HeLeft,
                p.EnRight,
                p.HeRight
            ))
            .ToArrayAsync(ct);

        return TypedResults.Ok(items);
    }

    private static async Task<Ok<OrderingItemDto[]>> GetOrderingItemsAsync(
        QuizDbContext db,
        Guid? exerciseId,
        CancellationToken ct)
    {
        var query = db.OrderingItems
            .AsNoTracking()
            .Where(i => i.IsActive && i.Exercise != null && i.Exercise.IsActive && i.Exercise.QuizType == QuizType.Ordering);

        if (exerciseId.HasValue)
            query = query.Where(i => i.ExerciseId == exerciseId.Value);

        var items = await query
            .OrderBy(i => i.SortOrder)
            .Select(i => new OrderingItemDto(
                i.Id,
                i.ExerciseId,
                i.EnText,
                i.HeText,
                i.CorrectOrder
            ))
            .ToArrayAsync(ct);

        return TypedResults.Ok(items);
    }
}