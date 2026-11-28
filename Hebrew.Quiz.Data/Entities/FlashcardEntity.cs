namespace Hebrew.Quiz.Data.Entities;

public class FlashcardEntity : QuizQuestionEntity
{
    public string EnFront { get; set; } = string.Empty;
    public string HeFront { get; set; } = string.Empty;
    public string EnBack { get; set; } = string.Empty;
    public string HeBack { get; set; } = string.Empty;

    public ExerciseEntity? Exercise { get; set; }
}
