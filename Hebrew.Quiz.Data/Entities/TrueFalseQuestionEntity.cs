namespace Hebrew.Quiz.Data.Entities;

public class TrueFalseQuestionEntity : QuizQuestionEntity
{
    public string EnStatement { get; set; } = string.Empty;
    public string HeStatement { get; set; } = string.Empty;
    public bool IsTrue { get; set; }

    public ExerciseEntity? Exercise { get; set; }
}
