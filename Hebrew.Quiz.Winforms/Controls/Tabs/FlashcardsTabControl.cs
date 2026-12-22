using Hebrew.Quiz.Data.Entities;
using Hebrew.Quiz.Winforms.Controls.Tabs;
using Hebrew.Quiz.Winforms.Services;

namespace Hebrew.Quiz.WinForms.Controls.Tabs;

public sealed class FlashcardsTabControl : UserControl, IQuizTabControl
{
    private readonly QuizDataService _data;
    private readonly ComboBox _exercise = QuizTabLayout.CreateExerciseCombo(QuizType.Flashcard);
    private readonly NumericUpDown _sort = new() { Minimum = 0, Maximum = 9999, Value = 1, Width = 90 };
    private readonly TextBox _enFront = new() { Width = 340 };
    private readonly TextBox _heFront = new() { Width = 340, RightToLeft = RightToLeft.Yes };
    private readonly TextBox _enBack = new() { Width = 340 };
    private readonly TextBox _heBack = new() { Width = 340, RightToLeft = RightToLeft.Yes };

    public event Action<string, bool>? StatusReported;

    public FlashcardsTabControl(QuizDataService data)
    {
        _data = data;
        var layout = QuizTabLayout.CreateVerticalLayout();

        var saveBtn = new Button { Text = "Save Flashcard", Width = 140 };
        saveBtn.Click += async (_, _) => await QuizTabLayout.RunAsync(this, Report, async () =>
        {
            var exId = QuizTabLayout.GetSelectedExerciseId(_exercise, QuizType.Flashcard);
            await _data.AddFlashcardAsync(exId, _enFront.Text, _heFront.Text, _enBack.Text, _heBack.Text, (int)_sort.Value);
            _enFront.Clear(); _heFront.Clear(); _enBack.Clear(); _heBack.Clear();
            _sort.Value++;
        }, "Flashcard saved.");

        QuizTabLayout.AddRow(layout, "Exercise:", _exercise);
        QuizTabLayout.AddRow(layout, "Sort Order:", _sort);
        QuizTabLayout.AddRow(layout, "EN Front:", _enFront);
        QuizTabLayout.AddRow(layout, "HE Front:", _heFront);
        QuizTabLayout.AddRow(layout, "EN Back:", _enBack);
        QuizTabLayout.AddRow(layout, "HE Back:", _heBack);
        layout.Controls.Add(saveBtn);
        Controls.Add(layout);
    }

    public Task RefreshDataAsync(IReadOnlyList<CategoryEntity> categories, IReadOnlyList<ExerciseEntity> exercises)
    {
        QuizTabLayout.BindExercises(_exercise, exercises, QuizType.Flashcard);
        return Task.CompletedTask;
    }

    private void Report(string msg, bool isError) => StatusReported?.Invoke(msg, isError);
}
