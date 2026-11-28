namespace Hebrew.Quiz.Data.Entities;

public class MultipleChoiceQuestionEntity : QuizQuestionEntity
{
    public string EnPrompt { get; set; } = string.Empty;
    public string HePrompt { get; set; } = string.Empty;
    public int CorrectIndex { get; set; }

    public ExerciseEntity? Exercise { get; set; }
    public List<MultipleChoiceOptionEntity> Options { get; set; } = [];
}
