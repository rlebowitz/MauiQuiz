namespace Hebrew.Quiz.Data.Entities;

public class OrderingItemEntity : QuizQuestionEntity
{
    public string EnText { get; set; } = string.Empty;
    public string HeText { get; set; } = string.Empty;
    public int CorrectOrder { get; set; }

    public ExerciseEntity? Exercise { get; set; }
}