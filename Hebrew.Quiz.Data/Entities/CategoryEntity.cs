namespace Hebrew.Quiz.Data.Entities;

public class CategoryEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Description { get; set; } = string.Empty;

    public List<ExerciseEntity> Exercises { get; set; } = [];
}
