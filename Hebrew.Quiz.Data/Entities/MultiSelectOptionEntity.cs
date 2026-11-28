namespace Hebrew.Quiz.Data.Entities;

public class MultiSelectOptionEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MultiSelectQuestionId { get; set; }
    public int OptionIndex { get; set; }
    public string EnText { get; set; } = string.Empty;
    public string HeText { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }

    public MultiSelectQuestionEntity? Question { get; set; }
}
