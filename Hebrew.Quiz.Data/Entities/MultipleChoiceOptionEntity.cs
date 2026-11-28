namespace Hebrew.Quiz.Data.Entities;

public class MultipleChoiceOptionEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MultipleChoiceQuestionId { get; set; }
    public int OptionIndex { get; set; }
    public string EnText { get; set; } = string.Empty;
    public string HeText { get; set; } = string.Empty;

    public MultipleChoiceQuestionEntity? Question { get; set; }
}
