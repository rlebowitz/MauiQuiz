namespace Hebrew.Quiz.Shared.DTO
{
    public sealed record TrueFalseQuestionDto(
        Guid Id,
        Guid ExerciseId,
        string EnStatement,
        string HeStatement,
        bool IsTrue
    );
}