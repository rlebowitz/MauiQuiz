namespace Hebrew.Quiz.Shared.DTO
{
    public sealed record MultiSelectQuestionDto(
        Guid Id,
        Guid ExerciseId,
        string EnPrompt,
        string HePrompt,
        IReadOnlyList<string> EnOptions,
        IReadOnlyList<string> HeOptions,
        IReadOnlyList<int> CorrectIndices
    );
}