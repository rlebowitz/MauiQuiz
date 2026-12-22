using Hebrew.Quiz.Data.Entities;
using Hebrew.Quiz.Winforms.Controls.Tabs;
using Hebrew.Quiz.Winforms.Services;

namespace Hebrew.Quiz.WinForms.Controls.Tabs;

public sealed class ExercisesTabControl : UserControl, IQuizTabControl
{
    private readonly QuizDataService _data;
    private readonly TextBox _en = new() { Width = 220 };
    private readonly TextBox _he = new() { Width = 220, RightToLeft = RightToLeft.Yes };
    private readonly ComboBox _type = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
    private readonly NumericUpDown _sort = new() { Minimum = 0, Maximum = 9999, Value = 1, Width = 75 };
    private readonly ComboBox _category = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false };

    public event Func<Task>? DataChanged;
    public event Action<string, bool>? StatusReported;

    public ExercisesTabControl(QuizDataService data)
    {
        _data = data;
        _type.DataSource = Enum.GetValues<QuizType>();

        var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 82, Padding = new Padding(8) };

        var createBtn = new Button { Text = "Create Exercise", Width = 130 };
        createBtn.Click += async (_, _) => await QuizTabLayout.RunAsync(this, Report, async () =>
        {
            var catId = _category.SelectedValue is Guid g && g != Guid.Empty ? g : (Guid?)null;
            await _data.AddExerciseAsync(_en.Text, _he.Text, (QuizType)_type.SelectedItem!, (int)_sort.Value, catId);
            _en.Clear();
            _he.Clear();
            _sort.Value++;
            if (DataChanged is not null) await DataChanged();
        }, "Exercise saved.");

        var deleteBtn = new Button { Text = "Delete Exercise", Width = 130 };
        deleteBtn.Click += async (_, _) => await QuizTabLayout.RunAsync(this, Report, async () =>
        {
            if (_grid.CurrentRow?.DataBoundItem is not ExerciseEntity selected)
                throw new InvalidOperationException("Select an exercise in the grid first.");

            var confirm = MessageBox.Show(
                this,
                $"Delete \"{selected.EnTitle}\" and ALL of its quiz items?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            await _data.DeleteExerciseAsync(selected.Id);
            if (DataChanged is not null) await DataChanged();
        }, "Exercise and its quiz items deleted.");

        panel.Controls.AddRange([
            new Label { Text = "EN:", AutoSize = true }, _en,
            new Label { Text = "HE:", AutoSize = true }, _he,
            new Label { Text = "Type:", AutoSize = true }, _type,
            new Label { Text = "Sort:", AutoSize = true }, _sort,
            new Label { Text = "Category:", AutoSize = true }, _category,
            createBtn,
            deleteBtn
        ]);

        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "EN Title", DataPropertyName = nameof(ExerciseEntity.EnTitle), Width = 240 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "HE Title", DataPropertyName = nameof(ExerciseEntity.HeTitle), Width = 240 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Type", DataPropertyName = nameof(ExerciseEntity.QuizType), Width = 140 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sort", DataPropertyName = nameof(ExerciseEntity.SortOrder), Width = 70 });

        Controls.Add(_grid);
        Controls.Add(panel);
    }

    public Task RefreshDataAsync(IReadOnlyList<CategoryEntity> categories, IReadOnlyList<ExerciseEntity> exercises)
    {
        var items = new List<CategoryEntity> { new() { Id = Guid.Empty, Description = "(None)" } };
        items.AddRange(categories);
        _category.DataSource = items;
        _category.DisplayMember = nameof(CategoryEntity.Description);
        _category.ValueMember = nameof(CategoryEntity.Id);

        _grid.DataSource = exercises.ToList();
        return Task.CompletedTask;
    }

    private void Report(string msg, bool isError) => StatusReported?.Invoke(msg, isError);
}