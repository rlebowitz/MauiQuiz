using Hebrew.Quiz.Data.Entities;

namespace Hebrew.Quiz.Winforms.Controls.Tabs;

internal static class QuizTabLayout
{
    public static FlowLayoutPanel CreateVerticalLayout() => new()
    {
        Dock = DockStyle.Fill,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        AutoScroll = true,
        Padding = new Padding(12)
    };

    public static void AddRow(Control parent, string label, Control control, int labelWidth = 135)
    {
        var row = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8)
        };
        row.Controls.Add(new Label
        {
            Text = label,
            Width = labelWidth,
            TextAlign = ContentAlignment.MiddleLeft
        });
        row.Controls.Add(control);
        parent.Controls.Add(row);
    }

    public static ComboBox CreateExerciseCombo(QuizType type) => new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 420,
        DisplayMember = nameof(ExerciseEntity.EnTitle),
        ValueMember = nameof(ExerciseEntity.Id),
        Tag = type
    };

    public static void BindExercises(ComboBox combo, IReadOnlyList<ExerciseEntity> allExercises, QuizType type)
    {
        var previousId = combo.SelectedValue is Guid g ? g : Guid.Empty;
        var filtered = allExercises.Where(e => e.QuizType == type).ToList();
        combo.DataSource = filtered;
        if (previousId != Guid.Empty && filtered.Any(e => e.Id == previousId))
            combo.SelectedValue = previousId;
    }

    public static Guid GetSelectedExerciseId(ComboBox combo, QuizType type) =>
        combo.SelectedValue is Guid id && id != Guid.Empty
            ? id
            : throw new InvalidOperationException($"Select a {type} exercise first.");

    public static List<(int Index, string En, string He, bool IsCorrect)> ReadOptionRows(
        DataGridView grid, bool includeCorrect)
    {
        var list = new List<(int, string, string, bool)>();
        foreach (DataGridViewRow row in grid.Rows)
        {
            if (row.IsNewRow) continue;
            var idx = int.TryParse(row.Cells[0].Value?.ToString(), out var i) ? i : list.Count;
            var en = row.Cells[1].Value?.ToString() ?? string.Empty;
            var he = row.Cells[2].Value?.ToString() ?? string.Empty;
            var ok = includeCorrect && row.Cells[3].Value is true;
            if (!string.IsNullOrWhiteSpace(en) || !string.IsNullOrWhiteSpace(he))
                list.Add((idx, en, he, ok));
        }
        return list;
    }

    public static async Task RunAsync(
        IWin32Window owner,
        Action<string, bool> setStatus,
        Func<Task> action,
        string successMessage)
    {
        try
        {
            await action();
            setStatus(successMessage, false);
        }
        catch (Exception ex)
        {
            setStatus($"Error: {ex.Message}", true);
            MessageBox.Show(owner, ex.Message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}