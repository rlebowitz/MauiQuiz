namespace Hebrew.Quiz.Data.Entities;

public class MultiSelectQuestionEntity : QuizQuestionEntity
{
    public string EnPrompt { get; set; } = string.Empty;
    public string HePrompt { get; set; } = string.Empty;

    public ExerciseEntity? Exercise { get; set; }
    public List<MultiSelectOptionEntity> Options { get; set; } = [];
}
