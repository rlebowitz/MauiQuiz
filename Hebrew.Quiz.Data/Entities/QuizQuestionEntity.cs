namespace Hebrew.Quiz.Data.Entities;

public abstract class QuizQuestionEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ExerciseId { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
