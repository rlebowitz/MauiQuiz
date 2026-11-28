namespace Hebrew.Quiz.Shared.DTO
{
    public sealed record FillInQuestionDto(
        Guid Id,
        Guid ExerciseId,
        string EnPrompt,
        string HePrompt,
        IReadOnlyList<string> AcceptedEn,
        IReadOnlyList<string> AcceptedHe
    );
}