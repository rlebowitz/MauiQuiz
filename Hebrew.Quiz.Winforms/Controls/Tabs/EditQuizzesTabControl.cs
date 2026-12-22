using Hebrew.Quiz.Data.Entities;
using Hebrew.Quiz.Winforms.Services;

namespace Hebrew.Quiz.Winforms.Controls.Tabs;

public sealed class EditQuizzesTabControl : UserControl, IQuizTabControl
{
    private readonly QuizDataService _data;
    private readonly ComboBox _exercise = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 360,
        DisplayMember = nameof(ExerciseEntity.EnTitle),
        ValueMember = nameof(ExerciseEntity.Id)
    };
    private readonly DataGridView _grid = new() { Height = 180, Width = 860, ReadOnly = true, AutoGenerateColumns = false };
    private readonly TextBox _en1 = new() { Width = 340 };
    private readonly TextBox _he1 = new() { Width = 340, RightToLeft = RightToLeft.Yes };
    private readonly TextBox _en2 = new() { Width = 340 };
    private readonly TextBox _he2 = new() { Width = 340, RightToLeft = RightToLeft.Yes };
    private readonly NumericUpDown _sort = new() { Minimum = 0, Maximum = 9999, Width = 90 };
    private readonly NumericUpDown _intFlag = new() { Minimum = 0, Maximum = 999, Width = 90 };
    private readonly CheckBox _boolFlag = new() { Text = "IsTrue / Flag" };
    private QuizDataService.QuizItemSummary? _editingItem;

    public event Action<string, bool>? StatusReported;

    public EditQuizzesTabControl(QuizDataService data)
    {
        _data = data;
        var layout = QuizTabLayout.CreateVerticalLayout();

        var loadBtn = new Button { Text = "Load Items", Width = 110 };
        loadBtn.Click += async (_, _) => await LoadItemsAsync();

        var topRow = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, Margin = new Padding(0, 0, 0, 8) };
        topRow.Controls.AddRange([new Label { Text = "Exercise:", Width = 80, TextAlign = ContentAlignment.MiddleLeft }, _exercise, loadBtn]);

        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sort", DataPropertyName = nameof(QuizDataService.QuizItemSummary.SortOrder), Width = 60 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "EN", DataPropertyName = nameof(QuizDataService.QuizItemSummary.EnSummary), Width = 360 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "HE", DataPropertyName = nameof(QuizDataService.QuizItemSummary.HeSummary), Width = 360 });
        _grid.SelectionChanged += (_, _) =>
        {
            if (_grid.CurrentRow?.DataBoundItem is QuizDataService.QuizItemSummary item)
            {
                _editingItem = item;
                _en1.Text = item.EnSummary;
                _he1.Text = item.HeSummary;
                _sort.Value = item.SortOrder;
            }
        };

        var saveBtn = new Button { Text = "Save Changes", Width = 130 };
        saveBtn.Click += async (_, _) => await QuizTabLayout.RunAsync(this, Report, async () =>
        {
            if (_editingItem is null)
                throw new InvalidOperationException("Select a quiz item to edit.");

            await _data.UpdateSimpleItemAsync(
                _editingItem.Id,
                _editingItem.QuizType,
                (int)_sort.Value,
                _en1.Text,
                _he1.Text,
                _en2.Text,
                _he2.Text,
                _boolFlag.Checked,
                (int)_intFlag.Value);

            await LoadItemsAsync();
        }, "Quiz item updated.");

        layout.Controls.Add(topRow);
        layout.Controls.Add(_grid);
        QuizTabLayout.AddRow(layout, "EN Primary:", _en1);
        QuizTabLayout.AddRow(layout, "HE Primary:", _he1);
        QuizTabLayout.AddRow(layout, "EN Secondary / CSV:", _en2);
        QuizTabLayout.AddRow(layout, "HE Secondary / CSV:", _he2);
        QuizTabLayout.AddRow(layout, "Sort Order:", _sort);
        QuizTabLayout.AddRow(layout, "Int / CorrectOrder:", _intFlag);
        layout.Controls.Add(_boolFlag);
        layout.Controls.Add(saveBtn);
        Controls.Add(layout);
    }

    public Task RefreshDataAsync(IReadOnlyList<CategoryEntity> categories, IReadOnlyList<ExerciseEntity> exercises)
    {
        var previousId = _exercise.SelectedValue is Guid g ? g : Guid.Empty;
        var list = exercises.ToList();
        _exercise.DataSource = list;
        if (previousId != Guid.Empty && list.Any(e => e.Id == previousId))
            _exercise.SelectedValue = previousId;
        return Task.CompletedTask;
    }

    private async Task LoadItemsAsync()
    {
        if (_exercise.SelectedItem is not ExerciseEntity ex) return;
        _grid.DataSource = await _data.GetItemsForExerciseAsync(ex.Id, ex.QuizType);
    }

    private void Report(string msg, bool isError) => StatusReported?.Invoke(msg, isError);
}