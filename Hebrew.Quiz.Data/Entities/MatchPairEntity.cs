namespace Hebrew.Quiz.Data.Entities;

public class MatchPairEntity : QuizQuestionEntity
{
    public string EnLeft { get; set; } = string.Empty;
    public string HeLeft { get; set; } = string.Empty;
    public string EnRight { get; set; } = string.Empty;
    public string HeRight { get; set; } = string.Empty;

    public ExerciseEntity? Exercise { get; set; }
}
