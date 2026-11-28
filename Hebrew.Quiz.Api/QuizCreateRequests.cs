using Hebrew.Quiz.Data.Entities;
namespace Hebrew.Quiz.Api;

public sealed record CreateCategoryRequest(string Description);

public sealed record CreateExerciseRequest(
    string EnTitle,
    string HeTitle,
    QuizType QuizType,
    int SortOrder,
    IReadOnlyList<Guid> CategoryIds
);

public sealed record CreateMcqOptionRequest(
    int OptionIndex,
    string EnText,
    string HeText
);

public sealed record CreateMcqQuestionRequest(
    Guid ExerciseId,
    string EnPrompt,
    string HePrompt,
    int CorrectIndex,
    int SortOrder,
    IReadOnlyList<CreateMcqOptionRequest> Options
);

public sealed record CreateMultiSelectOptionRequest(
    int OptionIndex,
    string EnText,
    string HeText,
    bool IsCorrect
);

public sealed record CreateMultiSelectQuestionRequest(
    Guid ExerciseId,
    string EnPrompt,
    string HePrompt,
    int SortOrder,
    IReadOnlyList<CreateMultiSelectOptionRequest> Options
);

public sealed record CreateTrueFalseQuestionRequest(
    Guid ExerciseId,
    string EnStatement,
    string HeStatement,
    bool IsTrue,
    int SortOrder
);

public sealed record CreateFillInQuestionRequest(
    Guid ExerciseId,
    string EnPrompt,
    string HePrompt,
    int SortOrder,
    IReadOnlyList<string> AcceptedEn,
    IReadOnlyList<string> AcceptedHe
);

public sealed record CreateFlashcardRequest(
    Guid ExerciseId,
    string EnFront,
    string HeFront,
    string EnBack,
    string HeBack,
    int SortOrder
);

public sealed record CreateMatchPairRequest(
    Guid ExerciseId,
    string EnLeft,
    string HeLeft,
    string EnRight,
    string HeRight,
    int SortOrder
);

public sealed record CreateOrderingItemRequest(
    Guid ExerciseId,
    string EnText,
    string HeText,
    int CorrectOrder,
    int SortOrder
);