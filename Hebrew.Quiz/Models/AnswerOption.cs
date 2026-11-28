using CommunityToolkit.Mvvm.ComponentModel;

namespace Hebrew.Quiz.Models;

public partial class MultipleChoiceAnswerOption : ObservableObject
{
    public string Text { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsSelected {get; set; }
}
