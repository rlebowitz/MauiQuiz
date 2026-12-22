using Hebrew.Quiz.Data.Entities;
using Hebrew.Quiz.Winforms.Controls.Tabs;
using Hebrew.Quiz.Winforms.Services;

namespace Hebrew.Quiz.WinForms.Controls.Tabs;

public sealed class MultiSelectTabControl : UserControl, IQuizTabControl
{
    private readonly QuizDataService _data;
    private readonly ComboBox _exercise = QuizTabLayout.CreateExerciseCombo(QuizType.MultiSelect);
    private readonly NumericUpDown _sort = new() { Minimum = 0, Maximum = 9999, Value = 1, Width = 90 };
    private readonly TextBox _enPrompt = new() { Width = 340 };
    private readonly TextBox _hePrompt = new() { Width = 340, RightToLeft = RightToLeft.Yes };
    private readonly DataGridView _options = new() { Height = 175, Width = 700 };

    public event Action<string, bool>? StatusReported;

    public MultiSelectTabControl(QuizDataService data)
    {
        _data = data;
        var layout = QuizTabLayout.CreateVerticalLayout();

        _options.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Index", Width = 70 });
        _options.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "EN Option", Width = 260 });
        _options.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "HE Option", Width = 260 });
        _options.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Correct", Width = 80 });
        for (var i = 0; i < 4; i++) _options.Rows.Add(i, "", "", false);

        var saveBtn = new Button { Text = "Save Multi-Select", Width = 150 };
        saveBtn.Click += async (_, _) => await QuizTabLayout.RunAsync(this, Report, async () =>
        {
            var exId = QuizTabLayout.GetSelectedExerciseId(_exercise, QuizType.MultiSelect);
            var opts = QuizTabLayout.ReadOptionRows(_options, includeCorrect: true);

            await _data.AddMultiSelectAsync(exId, _enPrompt.Text, _hePrompt.Text, (int)_sort.Value, opts);
            _enPrompt.Clear();
            _hePrompt.Clear();
            _sort.Value++;
        }, "Multi-select saved.");

        QuizTabLayout.AddRow(layout, "Exercise:", _exercise);
        QuizTabLayout.AddRow(layout, "Sort Order:", _sort);
        QuizTabLayout.AddRow(layout, "EN Prompt:", _enPrompt);
        QuizTabLayout.AddRow(layout, "HE Prompt:", _hePrompt);
        layout.Controls.Add(_options);
        layout.Controls.Add(saveBtn);
        Controls.Add(layout);
    }

    public Task RefreshDataAsync(IReadOnlyList<CategoryEntity> categories, IReadOnlyList<ExerciseEntity> exercises)
    {
        QuizTabLayout.BindExercises(_exercise, exercises, QuizType.MultiSelect);
        return Task.CompletedTask;
    }

    private void Report(string msg, bool isError) => StatusReported?.Invoke(msg, isError);
}
