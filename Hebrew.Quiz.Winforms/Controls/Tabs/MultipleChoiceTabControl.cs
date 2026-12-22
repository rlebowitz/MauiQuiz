using Hebrew.Quiz.Data.Entities;
using Hebrew.Quiz.Winforms.Controls.Tabs;
using Hebrew.Quiz.Winforms.Services;

namespace Hebrew.Quiz.WinForms.Controls.Tabs;

public sealed class MultipleChoiceTabControl : UserControl, IQuizTabControl
{
    private readonly QuizDataService _data;
    private readonly ComboBox _exercise = QuizTabLayout.CreateExerciseCombo(QuizType.MultipleChoice);
    private readonly NumericUpDown _sort = new() { Minimum = 0, Maximum = 9999, Value = 1, Width = 90 };
    private readonly TextBox _enPrompt = new() { Width = 340 };
    private readonly TextBox _hePrompt = new() { Width = 340, RightToLeft = RightToLeft.Yes };
    private readonly NumericUpDown _correctIndex = new() { Minimum = 0, Maximum = 15, Width = 70 };
    private readonly DataGridView _options = new() { Height = 175, Width = 660 };

    public event Action<string, bool>? StatusReported;

    public MultipleChoiceTabControl(QuizDataService data)
    {
        _data = data;
        var layout = QuizTabLayout.CreateVerticalLayout();

        _options.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Index", Width = 70 });
        _options.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "EN Option", Width = 280 });
        _options.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "HE Option", Width = 280 });
        for (var i = 0; i < 4; i++) _options.Rows.Add(i, "", "");

        var saveBtn = new Button { Text = "Save MCQ", Width = 130 };
        saveBtn.Click += async (_, _) => await QuizTabLayout.RunAsync(this, Report, async () =>
        {
            var exId = QuizTabLayout.GetSelectedExerciseId(_exercise, QuizType.MultipleChoice);
            var opts = QuizTabLayout.ReadOptionRows(_options, includeCorrect: false)
                .Select(o => (o.Index, o.En, o.He)).ToList();

            await _data.AddMcqAsync(exId, _enPrompt.Text, _hePrompt.Text, (int)_correctIndex.Value, (int)_sort.Value, opts);
            _enPrompt.Clear();
            _hePrompt.Clear();
            _sort.Value++;
        }, "MCQ saved.");

        QuizTabLayout.AddRow(layout, "Exercise:", _exercise);
        QuizTabLayout.AddRow(layout, "Sort Order:", _sort);
        QuizTabLayout.AddRow(layout, "EN Prompt:", _enPrompt);
        QuizTabLayout.AddRow(layout, "HE Prompt:", _hePrompt);
        QuizTabLayout.AddRow(layout, "Correct Index:", _correctIndex);
        layout.Controls.Add(_options);
        layout.Controls.Add(saveBtn);
        Controls.Add(layout);
    }

    public Task RefreshDataAsync(IReadOnlyList<CategoryEntity> categories, IReadOnlyList<ExerciseEntity> exercises)
    {
        QuizTabLayout.BindExercises(_exercise, exercises, QuizType.MultipleChoice);
        return Task.CompletedTask;
    }

    private void Report(string msg, bool isError) => StatusReported?.Invoke(msg, isError);
}
