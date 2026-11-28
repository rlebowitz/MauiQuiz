namespace Hebrew.Quiz.Shared.DTO
{

    public sealed record OrderingItemDto(
        Guid Id,
        Guid ExerciseId,
        string EnText,
        string HeText,
        int CorrectOrder
    );
}