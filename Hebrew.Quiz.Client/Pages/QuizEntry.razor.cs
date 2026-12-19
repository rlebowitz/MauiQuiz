using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;
using System.Runtime.Intrinsics.Arm;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

@page "/quiz-entry"
@using System.Text.Json
@using Hebrew.Quiz.Client.Models
@using Hebrew.Quiz.Client.Services
@inject QuizAdminClient Api

<div class= "container my-4" >
    < h2 class= "mb-3" > Hebrew / English Quiz Entry</h2>

    @if (!string.IsNullOrEmpty(statusMessage))
{
        < div class= "alert @(isError ? "alert - danger" : "alert - success")" > @statusMessage </ div >
    }

    < !--Create Category & Exercise-- >
    < div class= "row g-3 mb-4" >
        < div class= "col-md-5" >
            < div class= "card shadow-sm h-100" >
                < div class= "card-header bg-secondary text-white" > New Category </ div >
                < div class= "card-body" >
                    < div class= "input-group" >
                        < input class= "form-control" placeholder = "Description" @bind = "newCategoryDesc" />
                        < button class= "btn btn-primary" @onclick = "CreateCategoryAsync" > Add </ button >
                    </ div >
                </ div >
            </ div >
        </ div >

        < div class= "col-md-7" >
            < div class= "card shadow-sm h-100" >
                < div class= "card-header bg-secondary text-white" > New Exercise </ div >
                < div class= "card-body row g-2" >
                    < div class= "col-md-6" >
                        < input class= "form-control" placeholder = "English Title" @bind = "newExEnTitle" />
                    </ div >
                    < div class= "col-md-6" >
                        < input class= "form-control" dir = "rtl" lang = "he" placeholder = "כותרת בעברית" @bind = "newExHeTitle" />
                    </ div >
                    < div class= "col-md-4" >
                        < select class= "form-select" @bind = "newExType" >
                            @foreach(var t in Enum.GetValues<QuizType>())
                            {
                                < option value = "@t" > @t </ option >
                            }
                        </ select >
                    </ div >
                    < div class= "col-md-3" >
                        < input type = "number" class= "form-control" placeholder = "Sort" @bind = "newExSortOrder" />
                    </ div >
                    < div class= "col-md-5" >
                        < select class= "form-select" @bind = "newExCategoryId" >
                            < option value = "@Guid.Empty" > --Category(optional)-- </ option >
                            @foreach(var c in categories)
                            {
                                < option value = "@c.Id" > @c.Description </ option >
                            }
                        </ select >
                    </ div >
                    < div class= "col-12" >
                        < button class= "btn btn-primary btn-sm" @onclick = "CreateExerciseAsync" > Create Exercise </ button >
                    </ div >
                </ div >
            </ div >
        </ div >
    </ div >

    < !--Add Quiz Item -->
    <div class= "card shadow-sm mb-4" >
        < div class= "card-header bg-primary text-white d-flex justify-content-between align-items-center" >
            < span > Add Quiz Item</span>
            <div class= "form-check form-check-inline mb-0" >
                < input class= "form-check-input" type = "checkbox" id = "filterEx" @bind = "filterExercisesByType" />
                < label class= "form-check-label text-white" for= "filterEx" > Filter exercises by type </ label >
            </ div >
        </ div >
        < div class= "card-body" >
            < div class= "row g-3 mb-3" >
                < div class= "col-md-6" >
                    < label class= "form-label fw-bold" > Target Exercise </ label >
                    < select class= "form-select" value = "@selectedExerciseId" @onchange = "OnExerciseChanged" >
                        < option value = "@Guid.Empty" > --Select Exercise-- </ option >
                        @foreach(var ex in FilteredExercises)
                        {
                            < option value = "@ex.Id" > @ex.EnTitle / @ex.HeTitle(@ex.QuizType) </ option >
                        }
                    </ select >
                </ div >
                < div class= "col-md-4" >
                    < label class= "form-label fw-bold" > Item Type </ label >
                    < select class= "form-select" value = "@selectedType" @onchange = "OnTypeChanged" >
                        @foreach(var t in Enum.GetValues<QuizType>())
                        {
                            < option value = "@t" > @t </ option >
                        }
                    </ select >
                </ div >
                < div class= "col-md-2" >
                    < label class= "form-label fw-bold" > SortOrder </ label >
                    < input type = "number" class= "form-control" @bind = "sortOrder" />
                </ div >
            </ div >

            < hr />

            @switch(selectedType)
            {
                case QuizType.MultipleChoice:
                    < div class= "row g-2 mb-3" >
                        < div class= "col-md-6" >
                            < label class= "form-label" > EnPrompt </ label >
                            < input class= "form-control" @bind = "mcqEnPrompt" />
                        </ div >
                        < div class= "col-md-6" >
                            < label class= "form-label" > HePrompt </ label >
                            < input class= "form-control" dir = "rtl" lang = "he" @bind = "mcqHePrompt" />
                        </ div >
                    </ div >
                    @for(int i = 0; i < mcqOptions.Count; i++)
                    {
    var idx = i;
                        < div class= "row g-2 mb-2 align-items-center" >
                            < div class= "col-auto" >
                                < input class= "form-check-input" type = "radio" name = "mcqCorrect"
                                       checked= "@(mcqCorrectIndex == mcqOptions[idx].OptionIndex)"
                                       @onchange = "() => mcqCorrectIndex = mcqOptions[idx].OptionIndex"
                                       title = "CorrectIndex" />
                            </ div >
                            < div class= "col" >
                                < input class= "form-control" placeholder = "EnText (Option @idx)" @bind = "mcqOptions[idx].EnText" />
                            </ div >
                            < div class= "col" >
                                < input class= "form-control" dir = "rtl" lang = "he" placeholder = "HeText" @bind = "mcqOptions[idx].HeText" />
                            </ div >
                        </ div >
                    }
                    < div class= "mt-2 d-flex gap-2" >
                        < button class= "btn btn-sm btn-outline-secondary" @onclick = "AddMcqOption" > +Option </ button >
                        < button class= "btn btn-success" @onclick = "SaveMcqAsync" > Save MCQ </ button >
                    </ div >
                    break;

                case QuizType.MultiSelect:
                    < div class= "row g-2 mb-3" >
                        < div class= "col-md-6" >
                            < label class= "form-label" > EnPrompt </ label >
                            < input class= "form-control" @bind = "msEnPrompt" />
                        </ div >
                        < div class= "col-md-6" >
                            < label class= "form-label" > HePrompt </ label >
                            < input class= "form-control" dir = "rtl" lang = "he" @bind = "msHePrompt" />
                        </ div >
                    </ div >
                    @for(int i = 0; i < msOptions.Count; i++)
                    {
    var idx = i;
                        < div class= "row g-2 mb-2 align-items-center" >
                            < div class= "col-auto" >
                                < input class= "form-check-input" type = "checkbox" @bind = "msOptions[idx].IsCorrect" title = "IsCorrect" />
                            </ div >
                            < div class= "col" >
                                < input class= "form-control" placeholder = "EnText" @bind = "msOptions[idx].EnText" />
                            </ div >
                            < div class= "col" >
                                < input class= "form-control" dir = "rtl" lang = "he" placeholder = "HeText" @bind = "msOptions[idx].HeText" />
                            </ div >
                        </ div >
                    }
                    < div class= "mt-2 d-flex gap-2" >
                        < button class= "btn btn-sm btn-outline-secondary" @onclick = "AddMsOption" > +Option </ button >
                        < button class= "btn btn-success" @onclick = "SaveMultiSelectAsync" > Save Multi - Select </ button >
                    </ div >
                    break;

                case QuizType.TrueFalse:
                    < div class= "row g-2 mb-3" >
                        < div class= "col-md-6" >
                            < label class= "form-label" > EnStatement </ label >
                            < input class= "form-control" @bind = "tfEnStatement" />
                        </ div >
                        < div class= "col-md-6" >
                            < label class= "form-label" > HeStatement </ label >
                            < input class= "form-control" dir = "rtl" lang = "he" @bind = "tfHeStatement" />
                        </ div >
                    </ div >
                    < div class= "form-check mb-3" >
                        < input class= "form-check-input" type = "checkbox" id = "tfIsTrue" @bind = "tfIsTrue" />
                        < label class= "form-check-label" for= "tfIsTrue" > IsTrue </ label >
                    </ div >
                    < button class= "btn btn-success" @onclick = "SaveTrueFalseAsync" > Save True / False </ button >
                    break;

                case QuizType.FillIn:
                    < div class= "row g-2 mb-3" >
                        < div class= "col-md-6" >
                            < label class= "form-label" > EnPrompt </ label >
                            < input class= "form-control" @bind = "fiEnPrompt" />
                        </ div >
                        < div class= "col-md-6" >
                            < label class= "form-label" > HePrompt </ label >
                            < input class= "form-control" dir = "rtl" lang = "he" @bind = "fiHePrompt" />
                        </ div >
                        < div class= "col-md-6" >
                            < label class= "form-label" > AcceptedEn(comma - separated) </ label >
                            < input class= "form-control" placeholder = "hello, hi" @bind = "fiAcceptedEn" />
                        </ div >
                        < div class= "col-md-6" >
                            < label class= "form-label" > AcceptedHe(comma - separated) </ label >
                            < input class= "form-control" dir = "rtl" lang = "he" placeholder = "שלום, היי" @bind = "fiAcceptedHe" />
                        </ div >
                    </ div >
                    < button class= "btn btn-success" @onclick = "SaveFillInAsync" > Save Fill - In </ button >
                    break;

                case QuizType.Flashcard:
                    < div class= "row g-2 mb-3" >
                        < div class= "col-md-6" >
                            < label class= "form-label" > EnFront </ label >
                            < input class= "form-control" @bind = "fcEnFront" />
                        </ div >
                        < div class= "col-md-6" >
                            < label class= "form-label" > HeFront </ label >
                            < input class= "form-control" dir = "rtl" lang = "he" @bind = "fcHeFront" />
                        </ div >
                        < div class= "col-md-6" >
                            < label class= "form-label" > EnBack </ label >
                            < input class= "form-control" @bind = "fcEnBack" />
                        </ div >
                        < div class= "col-md-6" >
                            < label class= "form-label" > HeBack </ label >
                            < input class= "form-control" dir = "rtl" lang = "he" @bind = "fcHeBack" />
                        </ div >
                    </ div >
                    < button class= "btn btn-success" @onclick = "SaveFlashcardAsync" > Save Flashcard </ button >
                    break;

                case QuizType.Matching:
                    < div class= "row g-2 mb-3" >
                        < div class= "col-md-6" >
                            < label class= "form-label" > EnLeft </ label >
                            < input class= "form-control" @bind = "mpEnLeft" />
                        </ div >
                        < div class= "col-md-6" >
                            < label class= "form-label" > HeLeft </ label >
                            < input class= "form-control" dir = "rtl" lang = "he" @bind = "mpHeLeft" />
                        </ div >
                        < div class= "col-md-6" >
                            < label class= "form-label" > EnRight </ label >
                            < input class= "form-control" @bind = "mpEnRight" />
                        </ div >
                        < div class= "col-md-6" >
                            < label class= "form-label" > HeRight </ label >
                            < input class= "form-control" dir = "rtl" lang = "he" @bind = "mpHeRight" />
                        </ div >
                    </ div >
                    < button class= "btn btn-success" @onclick = "SaveMatchPairAsync" > Save Match Pair</button>
                    break;

                case QuizType.Ordering:
                    < div class= "row g-2 mb-3" >
                        < div class= "col-md-5" >
                            < label class= "form-label" > EnText </ label >
                            < input class= "form-control" @bind = "ordEnText" />
                        </ div >
                        < div class= "col-md-5" >
                            < label class= "form-label" > HeText </ label >
                            < input class= "form-control" dir = "rtl" lang = "he" @bind = "ordHeText" />
                        </ div >
                        < div class= "col-md-2" >
                            < label class= "form-label" > CorrectOrder </ label >
                            < input type = "number" class= "form-control" @bind = "ordCorrectOrder" />
                        </ div >
                    </ div >
                    < button class= "btn btn-success" @onclick = "SaveOrderingAsync" > Save Ordering Item</button>
                    break;
            }
        </ div >
    </ div >

    < !--Existing Items Preview for Selected Exercise -->
    @if (selectedExerciseId != Guid.Empty && existingItemsJson.Count > 0)
    {
        <div class= "card shadow-sm" >
            < div class= "card-header bg-light fw-bold" > Existing Items in Exercise (@existingItemsJson.Count)</div>
            <div class= "card-body" >
                < pre class= "mb-0 small" style = "max-height: 260px; overflow: auto;" > @JsonSerializer.Serialize(existingItemsJson, new JsonSerializerOptions { WriteIndented = true }) </ pre >
            </ div >
        </ div >
    }
</ div >

@code {
    private class MutableOption
{
    public int OptionIndex { get; set; }
    public string EnText { get; set; } = string.Empty;
    public string HeText { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    }

    private List<CategoryDto> categories = [];
    private List<ExerciseSummaryDto> exercises = [];
    private bool filterExercisesByType = true;

    private IEnumerable<ExerciseSummaryDto> FilteredExercises =>
        filterExercisesByType
            ? exercises.Where(e => string.Equals(e.QuizType, selectedType.ToString(), StringComparison.OrdinalIgnoreCase))
            : exercises;

    private string newCategoryDesc = string.Empty;
    private string newExEnTitle = string.Empty;
    private string newExHeTitle = string.Empty;
    private QuizType newExType = QuizType.Flashcard;
    private int newExSortOrder = 1;
    private Guid newExCategoryId;

    private Guid selectedExerciseId;
    private QuizType selectedType = QuizType.Flashcard;
    private int sortOrder = 1;
    private List<object> existingItemsJson = [];

    // MCQ
    private string mcqEnPrompt = string.Empty;
    private string mcqHePrompt = string.Empty;
    private int mcqCorrectIndex;
    private List<MutableOption> mcqOptions =
    [
        new() { OptionIndex = 0 },
        new() { OptionIndex = 1 },
        new() { OptionIndex = 2 },
        new() { OptionIndex = 3 }
    ];

    // MultiSelect
    private string msEnPrompt = string.Empty;
    private string msHePrompt = string.Empty;
    private List<MutableOption> msOptions =
    [
        new() { OptionIndex = 0 },
        new() { OptionIndex = 1 },
        new() { OptionIndex = 2 },
        new() { OptionIndex = 3 }
    ];

    // True/False
    private string tfEnStatement = string.Empty;
    private string tfHeStatement = string.Empty;
    private bool tfIsTrue = true;

    // FillIn
    private string fiEnPrompt = string.Empty;
    private string fiHePrompt = string.Empty;
    private string fiAcceptedEn = string.Empty;
    private string fiAcceptedHe = string.Empty;

    // Flashcard
    private string fcEnFront = string.Empty;
    private string fcHeFront = string.Empty;
    private string fcEnBack = string.Empty;
    private string fcHeBack = string.Empty;

    // MatchPair
    private string mpEnLeft = string.Empty;
    private string mpHeLeft = string.Empty;
    private string mpEnRight = string.Empty;
    private string mpHeRight = string.Empty;

    // Ordering
    private string ordEnText = string.Empty;
    private string ordHeText = string.Empty;
    private int ordCorrectOrder = 1;

    private string? statusMessage;
    private bool isError;

    protected override async Task OnInitializedAsync() => await LoadLookupsAsync();

    private async Task LoadLookupsAsync()
{
    try
    {
        categories = (await Api.GetCategoriesAsync()).ToList();
        exercises = (await Api.GetExercisesAsync()).ToList();
    }
    catch (Exception ex)
    {
        SetStatus($"Failed to load categories/exercises: {ex.Message}", true);
    }
}

private async Task OnExerciseChanged(ChangeEventArgs e)
{
    selectedExerciseId = Guid.TryParse(e.Value?.ToString(), out var id) ? id : Guid.Empty;
    await LoadExistingItemsAsync();
}

private async Task OnTypeChanged(ChangeEventArgs e)
{
    if (Enum.TryParse<QuizType>(e.Value?.ToString(), out var parsed))
        selectedType = parsed;
    await LoadExistingItemsAsync();
}

private async Task LoadExistingItemsAsync()
{
    existingItemsJson.Clear();
    if (selectedExerciseId == Guid.Empty) return;

    existingItemsJson = selectedType switch
    {
        QuizType.MultipleChoice => (await Api.GetMcqQuestionsAsync(selectedExerciseId)).Cast<object>().ToList(),
        QuizType.MultiSelect => (await Api.GetMultiSelectQuestionsAsync(selectedExerciseId)).Cast<object>().ToList(),
        QuizType.TrueFalse => (await Api.GetTrueFalseQuestionsAsync(selectedExerciseId)).Cast<object>().ToList(),
        QuizType.FillIn => (await Api.GetFillInQuestionsAsync(selectedExerciseId)).Cast<object>().ToList(),
        QuizType.Flashcard => (await Api.GetFlashcardsAsync(selectedExerciseId)).Cast<object>().ToList(),
        QuizType.Matching => (await Api.GetMatchPairsAsync(selectedExerciseId)).Cast<object>().ToList(),
        QuizType.Ordering => (await Api.GetOrderingItemsAsync(selectedExerciseId)).Cast<object>().ToList(),
        _ => []
    };
}

private void AddMcqOption() => mcqOptions.Add(new() { OptionIndex = mcqOptions.Count });
private void AddMsOption() => msOptions.Add(new() { OptionIndex = msOptions.Count });

private async Task CreateCategoryAsync()
{
    var res = await Api.CreateCategoryAsync(new CreateCategoryRequest(newCategoryDesc));
    if (await HandleResponseAsync(res, "Category created."))
    {
        newCategoryDesc = string.Empty;
        await LoadLookupsAsync();
    }
}

private async Task CreateExerciseAsync()
{
    var catIds = newExCategoryId != Guid.Empty ? new List<Guid> { newExCategoryId } : [];
    var res = await Api.CreateExerciseAsync(new CreateExerciseRequest(
        newExEnTitle, newExHeTitle, newExType, newExSortOrder, catIds));
    if (await HandleResponseAsync(res, "Exercise created."))
    {
        newExEnTitle = newExHeTitle = string.Empty;
        newExSortOrder++;
        await LoadLookupsAsync();
    }
}

private async Task SaveMcqAsync()
{
    var req = new CreateMcqQuestionRequest(
        selectedExerciseId, mcqEnPrompt, mcqHePrompt, mcqCorrectIndex, sortOrder,
        mcqOptions.Select(o => new CreateMcqOptionRequest(o.OptionIndex, o.EnText, o.HeText)).ToList());
    var res = await Api.CreateMcqAsync(req);
    if (await HandleResponseAsync(res, "MCQ saved."))
    {
        mcqEnPrompt = mcqHePrompt = string.Empty;
        sortOrder++;
        await LoadExistingItemsAsync();
    }
}

private async Task SaveMultiSelectAsync()
{
    var req = new CreateMultiSelectQuestionRequest(
        selectedExerciseId, msEnPrompt, msHePrompt, sortOrder,
        msOptions.Select(o => new CreateMultiSelectOptionRequest(o.OptionIndex, o.EnText, o.HeText, o.IsCorrect)).ToList());
    var res = await Api.CreateMultiSelectAsync(req);
    if (await HandleResponseAsync(res, "Multi-select question saved."))
    {
        msEnPrompt = msHePrompt = string.Empty;
        sortOrder++;
        await LoadExistingItemsAsync();
    }
}

private async Task SaveTrueFalseAsync()
{
    var res = await Api.CreateTrueFalseAsync(new CreateTrueFalseQuestionRequest(
        selectedExerciseId, tfEnStatement, tfHeStatement, tfIsTrue, sortOrder));
    if (await HandleResponseAsync(res, "True/False question saved."))
    {
        tfEnStatement = tfHeStatement = string.Empty;
        sortOrder++;
        await LoadExistingItemsAsync();
    }
}

private async Task SaveFillInAsync()
{
    static List<string> SplitCsv(string s) =>
        s.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    var res = await Api.CreateFillInAsync(new CreateFillInQuestionRequest(
        selectedExerciseId, fiEnPrompt, fiHePrompt, sortOrder,
        SplitCsv(fiAcceptedEn), SplitCsv(fiAcceptedHe)));
    if (await HandleResponseAsync(res, "Fill-in question saved."))
    {
        fiEnPrompt = fiHePrompt = fiAcceptedEn = fiAcceptedHe = string.Empty;
        sortOrder++;
        await LoadExistingItemsAsync();
    }
}

private async Task SaveFlashcardAsync()
{
    var res = await Api.CreateFlashcardAsync(new CreateFlashcardRequest(
        selectedExerciseId, fcEnFront, fcHeFront, fcEnBack, fcHeBack, sortOrder));
    if (await HandleResponseAsync(res, "Flashcard saved."))
    {
        fcEnFront = fcHeFront = fcEnBack = fcHeBack = string.Empty;
        sortOrder++;
        await LoadExistingItemsAsync();
    }
}

private async Task SaveMatchPairAsync()
{
    var res = await Api.CreateMatchPairAsync(new CreateMatchPairRequest(
        selectedExerciseId, mpEnLeft, mpHeLeft, mpEnRight, mpHeRight, sortOrder));
    if (await HandleResponseAsync(res, "Match pair saved."))
    {
        mpEnLeft = mpHeLeft = mpEnRight = mpHeRight = string.Empty;
        sortOrder++;
        await LoadExistingItemsAsync();
    }
}

private async Task SaveOrderingAsync()
{
    var res = await Api.CreateOrderingItemAsync(new CreateOrderingItemRequest(
        selectedExerciseId, ordEnText, ordHeText, ordCorrectOrder, sortOrder));
    if (await HandleResponseAsync(res, "Ordering item saved."))
    {
        ordEnText = ordHeText = string.Empty;
        ordCorrectOrder++;
        sortOrder++;
        await LoadExistingItemsAsync();
    }
}

private async Task<bool> HandleResponseAsync(HttpResponseMessage res, string okMsg)
{
    if (res.IsSuccessStatusCode)
    {
        SetStatus(okMsg, false);
        return true;
    }

    var detail = await res.Content.ReadAsStringAsync();
    var msg = string.IsNullOrWhiteSpace(detail)
        ? $"API error: {(int)res.StatusCode} {res.ReasonPhrase}"
        : $"API error ({(int)res.StatusCode}): {detail}";
    SetStatus(msg, true);
    return false;
}

private void SetStatus(string msg, bool error)
{
    statusMessage = msg;
    isError = error;
}
}