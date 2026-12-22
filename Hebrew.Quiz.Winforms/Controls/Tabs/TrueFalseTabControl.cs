using Hebrew.Quiz.Data.Entities;
using Hebrew.Quiz.Winforms.Controls.Tabs;
using Hebrew.Quiz.Winforms.Services;

namespace Hebrew.Quiz.WinForms.Controls.Tabs;

public sealed class TrueFalseTabControl : UserControl, IQuizTabControl
{
    private readonly QuizDataService _data;
    private readonly ComboBox _exercise = QuizTabLayout.CreateExerciseCombo(QuizType.TrueFalse);
    private readonly NumericUpDown _sort = new() { Minimum = 0, Maximum = 9999, Value = 1, Width = 90 };
    private readonly TextBox _en = new() { Width = 360 };
    private readonly TextBox _he = new() { Width = 360, RightToLeft = RightToLeft.Yes };
    private readonly CheckBox _isTrue = new() { Text = "Is True", Checked = true };

    public event Action<string, bool>? StatusReported;

    public TrueFalseTabControl(QuizDataService data)
    {
        _data = data;
        var layout = QuizTabLayout.CreateVerticalLayout();

        var saveBtn = new Button { Text = "Save True/False", Width = 140 };
        saveBtn.Click += async (_, _) => await QuizTabLayout.RunAsync(this, Report, async () =>
        {
            var exId = QuizTabLayout.GetSelectedExerciseId(_exercise, QuizType.TrueFalse);
            await _data.AddTrueFalseAsync(exId, _en.Text, _he.Text, _isTrue.Checked, (int)_sort.Value);
            _en.Clear();
            _he.Clear();
            _sort.Value++;
        }, "True/False saved.");

        QuizTabLayout.AddRow(layout, "Exercise:", _exercise);
        QuizTabLayout.AddRow(layout, "Sort Order:", _sort);
        QuizTabLayout.AddRow(layout, "EN Statement:", _en);
        QuizTabLayout.AddRow(layout, "HE Statement:", _he);
        layout.Controls.Add(_isTrue);
        layout.Controls.Add(saveBtn);
        Controls.Add(layout);
    }

    public Task RefreshDataAsync(IReadOnlyList<CategoryEntity> categories, IReadOnlyList<ExerciseEntity> exercises)
    {
        QuizTabLayout.BindExercises(_exercise, exercises, QuizType.TrueFalse);
        return Task.CompletedTask;
    }

    private void Report(string msg, bool isError) => StatusReported?.Invoke(msg, isError);
}
