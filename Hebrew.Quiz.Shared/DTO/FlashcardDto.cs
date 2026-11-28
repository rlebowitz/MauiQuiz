namespace Hebrew.Quiz.Shared.DTO
{
    public sealed record FlashcardDto(
        Guid Id,
        Guid ExerciseId,
        string EnFront,
        string HeFront,
        string EnBack,
        string HeBack
    );
}