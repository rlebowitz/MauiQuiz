using Hebrew.Quiz.Api;
using Hebrew.Quiz.Shared.DTO;

namespace Hebrew.Quiz.Services;

public sealed class QuizApiClient(HttpClient http)
{
    private readonly HttpClient _http = http;

    // --- Categories & Exercises ---

    public async Task<CategoryDto[]> GetCategoriesAsync(CancellationToken ct = default)
        => await _http.GetFromJsonAsync<CategoryDto[]>("/api/categories", ct) ?? [];

    public async Task<CategoryDto> CreateCategoryAsync(string description, CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("/api/categories", new CreateCategoryRequest(description), ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CategoryDto>(ct)
            ?? throw new InvalidOperationException("Failed to deserialize created category.");
    }

    public async Task<ExerciseSummaryDto[]> GetExercisesAsync(
        Guid? categoryId = null,
        string? quizType = null,
        CancellationToken ct = default)
    {
        var query = new List<string>();
        if (categoryId.HasValue)
            query.Add($"categoryId={Uri.EscapeDataString(categoryId.Value.ToString())}");
        if (!string.IsNullOrWhiteSpace(quizType))
            query.Add($"quizType={Uri.EscapeDataString(quizType)}");

        var url = query.Count == 0
            ? "/api/exercises"
            : $"/api/exercises?{string.Join("&", query)}";

        return await _http.GetFromJsonAsync<ExerciseSummaryDto[]>(url, ct) ?? [];
    }

    public async Task<ExerciseSummaryDto> CreateExerciseAsync(
        CreateExerciseRequest request,
        CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("/api/exercises", request, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ExerciseSummaryDto>(ct)
            ?? throw new InvalidOperationException("Failed to deserialize created exercise.");
    }

    // --- Multiple Choice ---

    public Task<MultipleChoiceQuestionDto[]> GetMcqQuestionsAsync(Guid? exerciseId = null, CancellationToken ct = default)
        => GetQuizItemsAsync<MultipleChoiceQuestionDto>("/api/quizzes/mcq", exerciseId, ct);

    public Task<MultipleChoiceQuestionDto> CreateMcqQuestionAsync(CreateMcqQuestionRequest request, CancellationToken ct = default)
        => PostQuizItemAsync<CreateMcqQuestionRequest, MultipleChoiceQuestionDto>("/api/quizzes/mcq", request, ct);

    // --- Multi-Select ---

    public Task<MultiSelectQuestionDto[]> GetMultiSelectQuestionsAsync(Guid? exerciseId = null, CancellationToken ct = default)
        => GetQuizItemsAsync<MultiSelectQuestionDto>("/api/quizzes/multiselect", exerciseId, ct);

    public Task<MultiSelectQuestionDto> CreateMultiSelectQuestionAsync(CreateMultiSelectQuestionRequest request, CancellationToken ct = default)
        => PostQuizItemAsync<CreateMultiSelectQuestionRequest, MultiSelectQuestionDto>("/api/quizzes/multiselect", request, ct);

    // --- True / False ---

    public Task<TrueFalseQuestionDto[]> GetTrueFalseQuestionsAsync(Guid? exerciseId = null, CancellationToken ct = default)
        => GetQuizItemsAsync<TrueFalseQuestionDto>("/api/quizzes/true-false", exerciseId, ct);

    public Task<TrueFalseQuestionDto> CreateTrueFalseQuestionAsync(CreateTrueFalseQuestionRequest request, CancellationToken ct = default)
        => PostQuizItemAsync<CreateTrueFalseQuestionRequest, TrueFalseQuestionDto>("/api/quizzes/true-false", request, ct);

    // --- Fill In the Blank ---

    public Task<FillInQuestionDto[]> GetFillInQuestionsAsync(Guid? exerciseId = null, CancellationToken ct = default)
        => GetQuizItemsAsync<FillInQuestionDto>("/api/quizzes/fill-in", exerciseId, ct);

    public Task<FillInQuestionDto> CreateFillInQuestionAsync(CreateFillInQuestionRequest request, CancellationToken ct = default)
        => PostQuizItemAsync<CreateFillInQuestionRequest, FillInQuestionDto>("/api/quizzes/fill-in", request, ct);

    // --- Flashcards ---

    public Task<FlashcardDto[]> GetFlashcardsAsync(Guid? exerciseId = null, CancellationToken ct = default)
        => GetQuizItemsAsync<FlashcardDto>("/api/quizzes/flashcards", exerciseId, ct);

    public Task<FlashcardDto> CreateFlashcardAsync(CreateFlashcardRequest request, CancellationToken ct = default)
        => PostQuizItemAsync<CreateFlashcardRequest, FlashcardDto>("/api/quizzes/flashcards", request, ct);

    // --- Matching ---

    public Task<MatchPairDto[]> GetMatchPairsAsync(Guid? exerciseId = null, CancellationToken ct = default)
        => GetQuizItemsAsync<MatchPairDto>("/api/quizzes/matching", exerciseId, ct);

    public Task<MatchPairDto> CreateMatchPairAsync(CreateMatchPairRequest request, CancellationToken ct = default)
        => PostQuizItemAsync<CreateMatchPairRequest, MatchPairDto>("/api/quizzes/matching", request, ct);

    // --- Ordering ---

    public Task<OrderingItemDto[]> GetOrderingItemsAsync(Guid? exerciseId = null, CancellationToken ct = default)
        => GetQuizItemsAsync<OrderingItemDto>("/api/quizzes/ordering", exerciseId, ct);

    public Task<OrderingItemDto> CreateOrderingItemAsync(CreateOrderingItemRequest request, CancellationToken ct = default)
        => PostQuizItemAsync<CreateOrderingItemRequest, OrderingItemDto>("/api/quizzes/ordering", request, ct);

    // --- Shared Helpers ---

    private async Task<T[]> GetQuizItemsAsync<T>(string basePath, Guid? exerciseId, CancellationToken ct)
    {
        var url = exerciseId.HasValue
            ? $"{basePath}?exerciseId={Uri.EscapeDataString(exerciseId.Value.ToString())}"
            : basePath;

        return await _http.GetFromJsonAsync<T[]>(url, ct) ?? [];
    }

    private async Task<TResponse> PostQuizItemAsync<TRequest, TResponse>(
        string path,
        TRequest request,
        CancellationToken ct)
    {
        var response = await _http.PostAsJsonAsync(path, request, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TResponse>(ct)
            ?? throw new InvalidOperationException($"Failed to deserialize response from {path}.");
    }
}