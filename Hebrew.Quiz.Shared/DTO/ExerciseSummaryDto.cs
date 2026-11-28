namespace Hebrew.Quiz.Shared.DTO
{
    public sealed record ExerciseSummaryDto(
        Guid Id,
        string EnTitle,
        string HeTitle,
        string QuizType,
        int SortOrder,
        IReadOnlyList<CategoryDto> Categories
    );
}