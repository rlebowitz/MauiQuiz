using Hebrew.Quiz.Data.Entities;
using Hebrew.Quiz.Winforms.Controls.Tabs;
using Hebrew.Quiz.Winforms.Services;

namespace Hebrew.Quiz.WinForms.Controls.Tabs;

public sealed class CategoriesTabControl : UserControl, IQuizTabControl
{
    private readonly QuizDataService _data;
    private readonly TextBox _desc = new() { Width = 320 };
    private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false };

    public event Func<Task>? DataChanged;
    public event Action<string, bool>? StatusReported;

    public CategoriesTabControl(QuizDataService data)
    {
        _data = data;

        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(8) };
        var addBtn = new Button { Text = "Add Category", Width = 120 };
        addBtn.Click += async (_, _) => await QuizTabLayout.RunAsync(this, Report, async () =>
        {
            await _data.AddCategoryAsync(_desc.Text);
            _desc.Clear();
            if (DataChanged is not null) await DataChanged();
        }, "Category saved.");

        top.Controls.AddRange([
            new Label { Text = "Description:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) },
            _desc,
            addBtn
        ]);

        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Description",
            DataPropertyName = nameof(CategoryEntity.Description),
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Id",
            DataPropertyName = nameof(CategoryEntity.Id),
            Width = 280
        });

        Controls.Add(_grid);
        Controls.Add(top);
    }

    public Task RefreshDataAsync(IReadOnlyList<CategoryEntity> categories, IReadOnlyList<ExerciseEntity> exercises)
    {
        _grid.DataSource = categories.ToList();
        return Task.CompletedTask;
    }

    private void Report(string msg, bool isError) => StatusReported?.Invoke(msg, isError);
}
