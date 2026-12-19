using System.Net.Http.Json;
using Hebrew.Quiz.Data.Entities;
using Hebrew.Quiz.Shared.DTO;

namespace Hebrew.Quiz.Client;

public class QuizAdminClient(HttpClient http)
{
    // -----------------------------------------
    // GET (QuizEndpoints.cs)
    // -----------------------------------------
    public async Task<CategoryDto[]> GetCategoriesAsync(CancellationToken ct = default) =>
        await http.GetFromJsonAsync<CategoryDto[]>("api/categories", ct) ?? [];

    public async Task<ExerciseSummaryDto[]> GetExercisesAsync(
        Guid? categoryId = null,
        QuizType? quizType = null,
        CancellationToken ct = default)
    {
        var query = new List<string>();
        if (categoryId.HasValue) query.Add($"categoryId={categoryId.Value}");
        if (quizType.HasValue) query.Add($"quizType={quizType.Value}");

        var url = query.Count > 0 ? $"api/exercises?{string.Join("&", query)}" : "api/exercises";
        return await http.GetFromJsonAsync<ExerciseSummaryDto[]>(url, ct) ?? [];
    }

    public async Task<MultipleChoiceQuestionDto[]> GetMcqQuestionsAsync(Guid? exerciseId = null, CancellationToken ct = default) =>
        await http.GetFromJsonAsync<MultipleChoiceQuestionDto[]>(WithExerciseId("api/quizzes/multiplechoice", exerciseId), ct) ?? [];

    public async Task<MultiSelectQuestionDto[]> GetMultiSelectQuestionsAsync(Guid? exerciseId = null, CancellationToken ct = default) =>
        await http.GetFromJsonAsync<MultiSelectQuestionDto[]>(WithExerciseId("api/quizzes/multiselect", exerciseId), ct) ?? [];

    public async Task<TrueFalseQuestionDto[]> GetTrueFalseQuestionsAsync(Guid? exerciseId = null, CancellationToken ct = default) =>
        await http.GetFromJsonAsync<TrueFalseQuestionDto[]>(WithExerciseId("api/quizzes/true-false", exerciseId), ct) ?? [];

    public async Task<FillInQuestionDto[]> GetFillInQuestionsAsync(Guid? exerciseId = null, CancellationToken ct = default) =>
        await http.GetFromJsonAsync<FillInQuestionDto[]>(WithExerciseId("api/quizzes/fill-in", exerciseId), ct) ?? [];

    public async Task<FlashcardDto[]> GetFlashcardsAsync(Guid? exerciseId = null, CancellationToken ct = default) =>
        await http.GetFromJsonAsync<FlashcardDto[]>(WithExerciseId("api/quizzes/flashcards", exerciseId), ct) ?? [];

    public async Task<MatchPairDto[]> GetMatchPairsAsync(Guid? exerciseId = null, CancellationToken ct = default) =>
        await http.GetFromJsonAsync<MatchPairDto[]>(WithExerciseId("api/quizzes/matching", exerciseId), ct) ?? [];

    public async Task<OrderingItemDto[]> GetOrderingItemsAsync(Guid? exerciseId = null, CancellationToken ct = default) =>
        await http.GetFromJsonAsync<OrderingItemDto[]>(WithExerciseId("api/quizzes/ordering", exerciseId), ct) ?? [];

    // -----------------------------------------
    // POST (QuizPostEndpoints.cs)
    // -----------------------------------------
    public Task<HttpResponseMessage> CreateCategoryAsync(CreateCategoryRequest req, CancellationToken ct = default) =>
        http.PostAsJsonAsync("api/categories", req, ct);

    public Task<HttpResponseMessage> CreateExerciseAsync(CreateExerciseRequest req, CancellationToken ct = default) =>
        http.PostAsJsonAsync("api/exercises", req, ct);

    public Task<HttpResponseMessage> CreateMcqAsync(CreateMcqQuestionRequest req, CancellationToken ct = default) =>
        http.PostAsJsonAsync("api/quizzes/mcq", req, ct);

    public Task<HttpResponseMessage> CreateMultiSelectAsync(CreateMultiSelectQuestionRequest req, CancellationToken ct = default) =>
        http.PostAsJsonAsync("api/quizzes/multiselect", req, ct);

    public Task<HttpResponseMessage> CreateTrueFalseAsync(CreateTrueFalseQuestionRequest req, CancellationToken ct = default) =>
        http.PostAsJsonAsync("api/quizzes/true-false", req, ct);

    public Task<HttpResponseMessage> CreateFillInAsync(CreateFillInQuestionRequest req, CancellationToken ct = default) =>
        http.PostAsJsonAsync("api/quizzes/fill-in", req, ct);

    public Task<HttpResponseMessage> CreateFlashcardAsync(CreateFlashcardRequest req, CancellationToken ct = default) =>
        http.PostAsJsonAsync("api/quizzes/flashcards", req, ct);

    public Task<HttpResponseMessage> CreateMatchPairAsync(CreateMatchPairRequest req, CancellationToken ct = default) =>
        http.PostAsJsonAsync("api/quizzes/matching", req, ct);

    public Task<HttpResponseMessage> CreateOrderingItemAsync(CreateOrderingItemRequest req, CancellationToken ct = default) =>
        http.PostAsJsonAsync("api/quizzes/ordering", req, ct);

    private static string WithExerciseId(string path, Guid? exerciseId) =>
        exerciseId.HasValue ? $"{path}?exerciseId={exerciseId.Value}" : path;
}