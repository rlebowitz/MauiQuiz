namespace Hebrew.Quiz.Shared.DTO
{
    public sealed record MatchPairDto(
        Guid Id,
        Guid ExerciseId,
        string EnLeft,
        string HeLeft,
        string EnRight,
        string HeRight
    );
}