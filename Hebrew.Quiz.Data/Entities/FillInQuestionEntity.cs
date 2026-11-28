namespace Hebrew.Quiz.Data.Entities;

public class FillInQuestionEntity : QuizQuestionEntity
{
    public string EnPrompt { get; set; } = string.Empty;
    public string HePrompt { get; set; } = string.Empty;
    public List<string> AcceptedEn { get; set; } = [];
    public List<string> AcceptedHe { get; set; } = [];

    public ExerciseEntity? Exercise { get; set; }
}
