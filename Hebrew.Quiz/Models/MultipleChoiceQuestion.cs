using System.Collections.ObjectModel;

namespace Hebrew.Quiz.Models;

public class MultipleChoiceQuestion
{
    public string Text { get; set; } = string.Empty;
    public ObservableCollection<MultipleChoiceAnswerOption> Options { get; set; } = [];
}
