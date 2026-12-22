using Hebrew.Quiz.Data.Entities;
using Hebrew.Quiz.Winforms.Controls.Tabs;
using Hebrew.Quiz.Winforms.Services;

namespace Hebrew.Quiz.WinForms.Controls.Tabs;

public sealed class MatchingTabControl : UserControl, IQuizTabControl
{
    private readonly QuizDataService _data;
    private readonly ComboBox _exercise = QuizTabLayout.CreateExerciseCombo(QuizType.Matching);
    private readonly NumericUpDown _sort = new() { Minimum = 0, Maximum = 9999, Value = 1, Width = 90 };
    private readonly TextBox _enLeft = new() { Width = 340 };
    private readonly TextBox _heLeft = new() { Width = 340, RightToLeft = RightToLeft.Yes };
    private readonly TextBox _enRight = new() { Width = 340 };
    private readonly TextBox _heRight = new() { Width = 340, RightToLeft = RightToLeft.Yes };

    public event Action<string, bool>? StatusReported;

    public MatchingTabControl(QuizDataService data)
    {
        _data = data;
        var layout = QuizTabLayout.CreateVerticalLayout();

        var saveBtn = new Button { Text = "Save Match Pair", Width = 140 };
        saveBtn.Click += async (_, _) => await QuizTabLayout.RunAsync(this, Report, async () =>
        {
            var exId = QuizTabLayout.GetSelectedExerciseId(_exercise, QuizType.Matching);
            await _data.AddMatchPairAsync(exId, _enLeft.Text, _heLeft.Text, _enRight.Text, _heRight.Text, (int)_sort.Value);
            _enLeft.Clear(); _heLeft.Clear(); _enRight.Clear(); _heRight.Clear();
            _sort.Value++;
        }, "Match pair saved.");

        QuizTabLayout.AddRow(layout, "Exercise:", _exercise);
        QuizTabLayout.AddRow(layout, "Sort Order:", _sort);
        QuizTabLayout.AddRow(layout, "EN Left:", _enLeft);
        QuizTabLayout.AddRow(layout, "HE Left:", _heLeft);
        QuizTabLayout.AddRow(layout, "EN Right:", _enRight);
        QuizTabLayout.AddRow(layout, "HE Right:", _heRight);
        layout.Controls.Add(saveBtn);
        Controls.Add(layout);
    }

    public Task RefreshDataAsync(IReadOnlyList<CategoryEntity> categories, IReadOnlyList<ExerciseEntity> exercises)
    {
        QuizTabLayout.BindExercises(_exercise, exercises, QuizType.Matching);
        return Task.CompletedTask;
    }

    private void Report(string msg, bool isError) => StatusReported?.Invoke(msg, isError);
}
