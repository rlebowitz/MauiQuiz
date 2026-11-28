namespace Hebrew.Quiz.Shared.DTO
{
    public sealed record MultipleChoiceQuestionDto(
        Guid Id,
        Guid ExerciseId,
        string EnPrompt,
        string HePrompt,
        IReadOnlyList<string> EnOptions,
        IReadOnlyList<string> HeOptions,
        int CorrectIndex
    );
}