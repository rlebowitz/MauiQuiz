using Hebrew.Quiz.Data.Entities;
using Hebrew.Quiz.Winforms.Controls.Tabs;
using Hebrew.Quiz.Winforms.Services;

namespace Hebrew.Quiz.WinForms.Controls.Tabs;

public sealed class OrderingTabControl : UserControl, IQuizTabControl
{
    private readonly QuizDataService _data;
    private readonly ComboBox _exercise = QuizTabLayout.CreateExerciseCombo(QuizType.Ordering);
    private readonly NumericUpDown _sort = new() { Minimum = 0, Maximum = 9999, Value = 1, Width = 90 };
    private readonly TextBox _en = new() { Width = 340 };
    private readonly TextBox _he = new() { Width = 340, RightToLeft = RightToLeft.Yes };
    private readonly NumericUpDown _correctOrder = new() { Minimum = 1, Maximum = 999, Value = 1, Width = 80 };

    public event Action<string, bool>? StatusReported;

    public OrderingTabControl(QuizDataService data)
    {
        _data = data;
        var layout = QuizTabLayout.CreateVerticalLayout();

        var saveBtn = new Button { Text = "Save Ordering Item", Width = 160 };
        saveBtn.Click += async (_, _) => await QuizTabLayout.RunAsync(this, Report, async () =>
        {
            var exId = QuizTabLayout.GetSelectedExerciseId(_exercise, QuizType.Ordering);
            await _data.AddOrderingItemAsync(exId, _en.Text, _he.Text, (int)_correctOrder.Value, (int)_sort.Value);
            _en.Clear(); _he.Clear();
            _correctOrder.Value++;
            _sort.Value++;
        }, "Ordering item saved.");

        QuizTabLayout.AddRow(layout, "Exercise:", _exercise);
        QuizTabLayout.AddRow(layout, "Sort Order:", _sort);
        QuizTabLayout.AddRow(layout, "EN Text:", _en);
        QuizTabLayout.AddRow(layout, "HE Text:", _he);
        QuizTabLayout.AddRow(layout, "Correct Order:", _correctOrder);
        layout.Controls.Add(saveBtn);
        Controls.Add(layout);
    }

    public Task RefreshDataAsync(IReadOnlyList<CategoryEntity> categories, IReadOnlyList<ExerciseEntity> exercises)
    {
        QuizTabLayout.BindExercises(_exercise, exercises, QuizType.Ordering);
        return Task.CompletedTask;
    }

    private void Report(string msg, bool isError) => StatusReported?.Invoke(msg, isError);
}