using Hebrew.Quiz.Data.Entities;
using Hebrew.Quiz.Winforms.Controls.Tabs;
using Hebrew.Quiz.Winforms.Services;

namespace Hebrew.Quiz.WinForms.Controls.Tabs;

public sealed class FillInTabControl : UserControl, IQuizTabControl
{
    private readonly QuizDataService _data;
    private readonly ComboBox _exercise = QuizTabLayout.CreateExerciseCombo(QuizType.FillIn);
    private readonly NumericUpDown _sort = new() { Minimum = 0, Maximum = 9999, Value = 1, Width = 90 };
    private readonly TextBox _en = new() { Width = 360 };
    private readonly TextBox _he = new() { Width = 360, RightToLeft = RightToLeft.Yes };
    private readonly TextBox _accEn = new() { Width = 360 };
    private readonly TextBox _accHe = new() { Width = 360, RightToLeft = RightToLeft.Yes };

    public event Action<string, bool>? StatusReported;

    public FillInTabControl(QuizDataService data)
    {
        _data = data;
        var layout = QuizTabLayout.CreateVerticalLayout();

        var saveBtn = new Button { Text = "Save Fill-In", Width = 140 };
        saveBtn.Click += async (_, _) => await QuizTabLayout.RunAsync(this, Report, async () =>
        {
            static string[] Split(string s) => s.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var exId = QuizTabLayout.GetSelectedExerciseId(_exercise, QuizType.FillIn);
            await _data.AddFillInAsync(exId, _en.Text, _he.Text, (int)_sort.Value, Split(_accEn.Text), Split(_accHe.Text));
            _en.Clear(); _he.Clear(); _accEn.Clear(); _accHe.Clear();
            _sort.Value++;
        }, "Fill-in saved.");

        QuizTabLayout.AddRow(layout, "Exercise:", _exercise);
        QuizTabLayout.AddRow(layout, "Sort Order:", _sort);
        QuizTabLayout.AddRow(layout, "EN Prompt:", _en);
        QuizTabLayout.AddRow(layout, "HE Prompt:", _he);
        QuizTabLayout.AddRow(layout, "Accepted EN (,):", _accEn);
        QuizTabLayout.AddRow(layout, "Accepted HE (,):", _accHe);
        layout.Controls.Add(saveBtn);
        Controls.Add(layout);
    }

    public Task RefreshDataAsync(IReadOnlyList<CategoryEntity> categories, IReadOnlyList<ExerciseEntity> exercises)
    {
        QuizTabLayout.BindExercises(_exercise, exercises, QuizType.FillIn);
        return Task.CompletedTask;
    }

    private void Report(string msg, bool isError) => StatusReported?.Invoke(msg, isError);
}
