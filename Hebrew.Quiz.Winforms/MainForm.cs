using Hebrew.Quiz.Data.Entities;
using Hebrew.Quiz.Winforms.Services;
using static Hebrew.Quiz.Winforms.Services.QuizDataService;

namespace Hebrew.Quiz.Winforms;

public sealed partial class MainForm : Form
{
    private readonly QuizDataService _data;
    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
    private readonly ToolStripStatusLabel _statusLabel = new("Ready");

    // Shared exercise dropdowns (one per quiz tab so each stays filtered to its QuizType)
    private readonly Dictionary<QuizType, ComboBox> _exerciseCombos = [];
    private readonly Dictionary<QuizType, NumericUpDown> _sortInputs = [];

    // Categories tab
    private readonly TextBox _catDesc = new() { Width = 320 };
    private readonly DataGridView _catGrid = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false };

    // Exercises tab
    private readonly TextBox _exEn = new() { Width = 240 };
    private readonly TextBox _exHe = new() { Width = 240, RightToLeft = RightToLeft.Yes };
    private readonly ComboBox _exType = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 160 };
    private readonly NumericUpDown _exSort = new() { Minimum = 0, Maximum = 9999, Value = 1, Width = 80 };
    private readonly ComboBox _exCategory = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
    private readonly DataGridView _exGrid = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false };

    // MCQ controls
    private readonly TextBox _mcqEn = new() { Width = 320 };
    private readonly TextBox _mcqHe = new() { Width = 320, RightToLeft = RightToLeft.Yes };
    private readonly NumericUpDown _mcqCorrect = new() { Minimum = 0, Maximum = 15, Width = 70 };
    private readonly DataGridView _mcqOpts = new() { Height = 170, Dock = DockStyle.Top };

    // MultiSelect controls
    private readonly TextBox _msEn = new() { Width = 320 };
    private readonly TextBox _msHe = new() { Width = 320, RightToLeft = RightToLeft.Yes };
    private readonly DataGridView _msOpts = new() { Height = 170, Dock = DockStyle.Top };

    // True/False controls
    private readonly TextBox _tfEn = new() { Width = 360 };
    private readonly TextBox _tfHe = new() { Width = 360, RightToLeft = RightToLeft.Yes };
    private readonly CheckBox _tfIsTrue = new() { Text = "Is True", Checked = true };

    // Fill-In controls
    private readonly TextBox _fiEn = new() { Width = 360 };
    private readonly TextBox _fiHe = new() { Width = 360, RightToLeft = RightToLeft.Yes };
    private readonly TextBox _fiAccEn = new() { Width = 360 };
    private readonly TextBox _fiAccHe = new() { Width = 360, RightToLeft = RightToLeft.Yes };

    // Flashcard controls
    private readonly TextBox _fcEnFront = new() { Width = 320 };
    private readonly TextBox _fcHeFront = new() { Width = 320, RightToLeft = RightToLeft.Yes };
    private readonly TextBox _fcEnBack = new() { Width = 320 };
    private readonly TextBox _fcHeBack = new() { Width = 320, RightToLeft = RightToLeft.Yes };

    // Match Pair controls
    private readonly TextBox _mpEnLeft = new() { Width = 320 };
    private readonly TextBox _mpHeLeft = new() { Width = 320, RightToLeft = RightToLeft.Yes };
    private readonly TextBox _mpEnRight = new() { Width = 320 };
    private readonly TextBox _mpHeRight = new() { Width = 320, RightToLeft = RightToLeft.Yes };

    // Ordering controls
    private readonly TextBox _ordEn = new() { Width = 320 };
    private readonly TextBox _ordHe = new() { Width = 320, RightToLeft = RightToLeft.Yes };
    private readonly NumericUpDown _ordCorrect = new() { Minimum = 1, Maximum = 999, Value = 1, Width = 80 };
    private readonly ComboBox _editExercise = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 340, DisplayMember = nameof(ExerciseEntity.EnTitle), ValueMember = nameof(ExerciseEntity.Id) };
    private readonly DataGridView _editGrid = new() { Height = 180, Dock = DockStyle.Top, ReadOnly = true, AutoGenerateColumns = false };
    private readonly TextBox _editEn1 = new() { Width = 340 };
    private readonly TextBox _editHe1 = new() { Width = 340, RightToLeft = RightToLeft.Yes };
    private readonly TextBox _editEn2 = new() { Width = 340 };
    private readonly TextBox _editHe2 = new() { Width = 340, RightToLeft = RightToLeft.Yes };
    private readonly NumericUpDown _editSort = new() { Minimum = 0, Maximum = 9999, Width = 90 };
    private readonly NumericUpDown _editIntFlag = new() { Minimum = 0, Maximum = 999, Width = 90 };
    private readonly CheckBox _editBoolFlag = new() { Text = "IsTrue / Flag" };
    private QuizItemSummary? _editingItem;

  

    public MainForm(QuizDataService data)
    {
        _data = data;
        Text = "Hebrew Quiz Editor (EF Core / SQLite)";
        Size = new Size(980, 680);

        var statusStrip = new StatusStrip { Dock = DockStyle.Bottom };
        statusStrip.Items.Add(_statusLabel);

        BuildCategoriesTab();
        BuildExercisesTab();
        BuildMcqTab();
        BuildMultiSelectTab();
        BuildTrueFalseTab();
        BuildFillInTab();
        BuildFlashcardTab();
        BuildMatchingTab();
        BuildOrderingTab();
        BuildEditQuizzesTab();

        Controls.Add(_tabs);
        Controls.Add(statusStrip);

        Shown += async (_, _) => await RefreshAllAsync();
    }

    private void BuildCategoriesTab()
    {
        var tab = new TabPage("Categories");
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(8) };
        var btn = new Button { Text = "Add Category", Width = 120 };
        btn.Click += async (_, _) => await RunActionAsync(async () =>
        {
            await _data.AddCategoryAsync(_catDesc.Text);
            _catDesc.Clear();
            await RefreshAllAsync();
        }, "Category saved.");

        top.Controls.AddRange([new Label { Text = "Description:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) }, _catDesc, btn]);

        _catGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Description", DataPropertyName = nameof(CategoryEntity.Description), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _catGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Id", DataPropertyName = nameof(CategoryEntity.Id), Width = 280 });

        tab.Controls.Add(_catGrid);
        tab.Controls.Add(top);
        _tabs.TabPages.Add(tab);
    }

    private void BuildExercisesTab()
    {
        var tab = new TabPage("Exercises");
        var panel = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 82, Padding = new Padding(8) };

        _exType.DataSource = Enum.GetValues<QuizType>();

        var btn = new Button { Text = "Create Exercise", Width = 130 };
        btn.Click += async (_, _) => await RunActionAsync(async () =>
        {
            var catId = _exCategory.SelectedValue is Guid g && g != Guid.Empty ? g : (Guid?)null;
            await _data.AddExerciseAsync(_exEn.Text, _exHe.Text, (QuizType)_exType.SelectedItem!, (int)_exSort.Value, catId);
            _exEn.Clear();
            _exHe.Clear();
            _exSort.Value++;
            await RefreshAllAsync();
        }, "Exercise saved.");

        panel.Controls.AddRange([
            new Label { Text = "EN Title:", AutoSize = true }, _exEn,
            new Label { Text = "HE Title:", AutoSize = true }, _exHe,
            new Label { Text = "Type:", AutoSize = true }, _exType,
            new Label { Text = "Sort:", AutoSize = true }, _exSort,
            new Label { Text = "Category:", AutoSize = true }, _exCategory,
            btn
        ]);

        _exGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "EN Title", DataPropertyName = nameof(ExerciseEntity.EnTitle), Width = 220 });
        _exGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "HE Title", DataPropertyName = nameof(ExerciseEntity.HeTitle), Width = 220 });
        _exGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Type", DataPropertyName = nameof(ExerciseEntity.QuizType), Width = 140 });
        _exGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sort", DataPropertyName = nameof(ExerciseEntity.SortOrder), Width = 70 });

        var deleteBtn = new Button { Text = "Delete Exercise", Width = 135 };
        deleteBtn.Click += async (_, _) => await RunActionAsync(async () =>
        {
            if (_exGrid.CurrentRow?.DataBoundItem is not ExerciseEntity selected)
                throw new InvalidOperationException("Select an exercise in the grid first.");

            var confirm = MessageBox.Show(
                this,
                $"Delete \"{selected.EnTitle}\" and ALL of its quiz items?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            await _data.DeleteExerciseAsync(selected.Id);
            await RefreshAllAsync();
        }, "Exercise and its quiz items deleted.");

        panel.Controls.Add(deleteBtn);

        tab.Controls.Add(_exGrid);
        tab.Controls.Add(panel);
        _tabs.TabPages.Add(tab);
    }

    private void BuildMcqTab()
    {
        var (tab, layout) = CreateQuizTab(QuizType.MultipleChoice, "Multiple Choice");

        _mcqOpts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Index", Width = 70 });
        _mcqOpts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "EN Option", Width = 260 });
        _mcqOpts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "HE Option", Width = 260 });
        for (int i = 0; i < 4; i++) _mcqOpts.Rows.Add(i, "", "");

        var saveBtn = new Button { Text = "Save MCQ", Width = 130 };
        saveBtn.Click += async (_, _) => await RunActionAsync(async () =>
        {
            var opts = ReadOptionRows(_mcqOpts, includeCorrect: false)
                .Select(o => (o.Index, o.En, o.He)).ToList();
            await _data.AddMcqAsync(SelectedExerciseId(QuizType.MultipleChoice), _mcqEn.Text, _mcqHe.Text, (int)_mcqCorrect.Value, SortValue(QuizType.MultipleChoice), opts);
            _mcqEn.Clear(); _mcqHe.Clear(); IncrementSort(QuizType.MultipleChoice);
        }, "MCQ saved.");

        AddRow(layout, "EN Prompt:", _mcqEn);
        AddRow(layout, "HE Prompt:", _mcqHe);
        AddRow(layout, "Correct Index:", _mcqCorrect);
        layout.Controls.Add(_mcqOpts);
        layout.Controls.Add(saveBtn);
        _tabs.TabPages.Add(tab);
    }

    private void BuildMultiSelectTab()
    {
        var (tab, layout) = CreateQuizTab(QuizType.MultiSelect, "Multi-Select");

        _msOpts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Index", Width = 70 });
        _msOpts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "EN Option", Width = 240 });
        _msOpts.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "HE Option", Width = 240 });
        _msOpts.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Correct", Width = 80 });
        for (int i = 0; i < 4; i++) _msOpts.Rows.Add(i, "", "", false);

        var saveBtn = new Button { Text = "Save Multi-Select", Width = 150 };
        saveBtn.Click += async (_, _) => await RunActionAsync(async () =>
        {
            var opts = ReadOptionRows(_msOpts, includeCorrect: true);
            await _data.AddMultiSelectAsync(SelectedExerciseId(QuizType.MultiSelect), _msEn.Text, _msHe.Text, SortValue(QuizType.MultiSelect), opts);
            _msEn.Clear(); _msHe.Clear(); IncrementSort(QuizType.MultiSelect);
        }, "Multi-select saved.");

        AddRow(layout, "EN Prompt:", _msEn);
        AddRow(layout, "HE Prompt:", _msHe);
        layout.Controls.Add(_msOpts);
        layout.Controls.Add(saveBtn);
        _tabs.TabPages.Add(tab);
    }

    private void BuildTrueFalseTab()
    {
        var (tab, layout) = CreateQuizTab(QuizType.TrueFalse, "True / False");
        var saveBtn = new Button { Text = "Save True/False", Width = 140 };
        saveBtn.Click += async (_, _) => await RunActionAsync(async () =>
        {
            await _data.AddTrueFalseAsync(SelectedExerciseId(QuizType.TrueFalse), _tfEn.Text, _tfHe.Text, _tfIsTrue.Checked, SortValue(QuizType.TrueFalse));
            _tfEn.Clear(); _tfHe.Clear(); IncrementSort(QuizType.TrueFalse);
        }, "True/False saved.");

        AddRow(layout, "EN Statement:", _tfEn);
        AddRow(layout, "HE Statement:", _tfHe);
        layout.Controls.Add(_tfIsTrue);
        layout.Controls.Add(saveBtn);
        _tabs.TabPages.Add(tab);
    }

    private void BuildFillInTab()
    {
        var (tab, layout) = CreateQuizTab(QuizType.FillIn, "Fill-In");
        var saveBtn = new Button { Text = "Save Fill-In", Width = 140 };
        saveBtn.Click += async (_, _) => await RunActionAsync(async () =>
        {
            static string[] Split(string s) => s.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            await _data.AddFillInAsync(SelectedExerciseId(QuizType.FillIn), _fiEn.Text, _fiHe.Text, SortValue(QuizType.FillIn), Split(_fiAccEn.Text), Split(_fiAccHe.Text));
            _fiEn.Clear(); _fiHe.Clear(); _fiAccEn.Clear(); _fiAccHe.Clear(); IncrementSort(QuizType.FillIn);
        }, "Fill-in saved.");

        AddRow(layout, "EN Prompt:", _fiEn);
        AddRow(layout, "HE Prompt:", _fiHe);
        AddRow(layout, "Accepted EN (,):", _fiAccEn);
        AddRow(layout, "Accepted HE (,):", _fiAccHe);
        layout.Controls.Add(saveBtn);
        _tabs.TabPages.Add(tab);
    }

    private void BuildFlashcardTab()
    {
        var (tab, layout) = CreateQuizTab(QuizType.Flashcard, "Flashcards");
        var saveBtn = new Button { Text = "Save Flashcard", Width = 140 };
        saveBtn.Click += async (_, _) => await RunActionAsync(async () =>
        {
            await _data.AddFlashcardAsync(SelectedExerciseId(QuizType.Flashcard), _fcEnFront.Text, _fcHeFront.Text, _fcEnBack.Text, _fcHeBack.Text, SortValue(QuizType.Flashcard));
            _fcEnFront.Clear(); _fcHeFront.Clear(); _fcEnBack.Clear(); _fcHeBack.Clear(); IncrementSort(QuizType.Flashcard);
        }, "Flashcard saved.");

        AddRow(layout, "EN Front:", _fcEnFront);
        AddRow(layout, "HE Front:", _fcHeFront);
        AddRow(layout, "EN Back:", _fcEnBack);
        AddRow(layout, "HE Back:", _fcHeBack);
        layout.Controls.Add(saveBtn);
        _tabs.TabPages.Add(tab);
    }

    private void BuildMatchingTab()
    {
        var (tab, layout) = CreateQuizTab(QuizType.Matching, "Matching");
        var saveBtn = new Button { Text = "Save Match Pair", Width = 140 };
        saveBtn.Click += async (_, _) => await RunActionAsync(async () =>
        {
            await _data.AddMatchPairAsync(SelectedExerciseId(QuizType.Matching), _mpEnLeft.Text, _mpHeLeft.Text, _mpEnRight.Text, _mpHeRight.Text, SortValue(QuizType.Matching));
            _mpEnLeft.Clear(); _mpHeLeft.Clear(); _mpEnRight.Clear(); _mpHeRight.Clear(); IncrementSort(QuizType.Matching);
        }, "Match pair saved.");

        AddRow(layout, "EN Left:", _mpEnLeft);
        AddRow(layout, "HE Left:", _mpHeLeft);
        AddRow(layout, "EN Right:", _mpEnRight);
        AddRow(layout, "HE Right:", _mpHeRight);
        layout.Controls.Add(saveBtn);
        _tabs.TabPages.Add(tab);
    }

    private void BuildOrderingTab()
    {
        var (tab, layout) = CreateQuizTab(QuizType.Ordering, "Ordering");
        var saveBtn = new Button { Text = "Save Ordering Item", Width = 160 };
        saveBtn.Click += async (_, _) => await RunActionAsync(async () =>
        {
            await _data.AddOrderingItemAsync(SelectedExerciseId(QuizType.Ordering), _ordEn.Text, _ordHe.Text, (int)_ordCorrect.Value, SortValue(QuizType.Ordering));
            _ordEn.Clear(); _ordHe.Clear(); _ordCorrect.Value++; IncrementSort(QuizType.Ordering);
        }, "Ordering item saved.");

        AddRow(layout, "EN Text:", _ordEn);
        AddRow(layout, "HE Text:", _ordHe);
        AddRow(layout, "Correct Order:", _ordCorrect);
        layout.Controls.Add(saveBtn);
        _tabs.TabPages.Add(tab);
    }

    private void BuildEditQuizzesTab()
    {
        var tab = new TabPage("Edit Quizzes");
        var layout = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(12) };

        var loadBtn = new Button { Text = "Load Items", Width = 110 };
        loadBtn.Click += async (_, _) => await LoadEditableItemsAsync();

        var topRow = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, Margin = new Padding(0, 0, 0, 8) };
        topRow.Controls.AddRange([new Label { Text = "Exercise:", Width = 80, TextAlign = ContentAlignment.MiddleLeft }, _editExercise, loadBtn]);

        _editGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Sort", DataPropertyName = nameof(QuizItemSummary.SortOrder), Width = 60 });
        _editGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "EN", DataPropertyName = nameof(QuizItemSummary.EnSummary), Width = 320 });
        _editGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "HE", DataPropertyName = nameof(QuizItemSummary.HeSummary), Width = 320 });
        _editGrid.SelectionChanged += (_, _) =>
        {
            if (_editGrid.CurrentRow?.DataBoundItem is QuizItemSummary item)
            {
                _editingItem = item;
                _editEn1.Text = item.EnSummary;
                _editHe1.Text = item.HeSummary;
                _editSort.Value = item.SortOrder;
            }
        };

        var saveBtn = new Button { Text = "Save Changes", Width = 130 };
        saveBtn.Click += async (_, _) => await RunActionAsync(async () =>
        {
            if (_editingItem is null)
                throw new InvalidOperationException("Select a quiz item to edit.");

            await _data.UpdateSimpleItemAsync(
                _editingItem.Id,
                _editingItem.QuizType,
                (int)_editSort.Value,
                _editEn1.Text,
                _editHe1.Text,
                _editEn2.Text,
                _editHe2.Text,
                _editBoolFlag.Checked,
                (int)_editIntFlag.Value);

            await LoadEditableItemsAsync();
        }, "Quiz item updated.");

        layout.Controls.Add(topRow);
        layout.Controls.Add(_editGrid);
        AddRow(layout, "EN Primary:", _editEn1);
        AddRow(layout, "HE Primary:", _editHe1);
        AddRow(layout, "EN Secondary / CSV:", _editEn2);
        AddRow(layout, "HE Secondary / CSV:", _editHe2);
        AddRow(layout, "Sort Order:", _editSort);
        AddRow(layout, "Int / CorrectOrder:", _editIntFlag);
        layout.Controls.Add(_editBoolFlag);
        layout.Controls.Add(saveBtn);

        tab.Controls.Add(layout);
        _tabs.TabPages.Add(tab);
    }

    private async Task LoadEditableItemsAsync()
    {
        if (_editExercise.SelectedItem is not ExerciseEntity ex) return;
        _editGrid.DataSource = await _data.GetItemsForExerciseAsync(ex.Id, ex.QuizType);
    }

    private (TabPage Tab, FlowLayoutPanel Layout) CreateQuizTab(QuizType type, string title)
    {
        var tab = new TabPage(title);
        var layout = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(12) };

        var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 420, DisplayMember = nameof(ExerciseEntity.EnTitle), ValueMember = nameof(ExerciseEntity.Id) };
        var sort = new NumericUpDown { Minimum = 0, Maximum = 9999, Value = 1, Width = 90 };

        _exerciseCombos[type] = combo;
        _sortInputs[type] = sort;

        AddRow(layout, "Exercise:", combo);
        AddRow(layout, "Sort Order:", sort);
        tab.Controls.Add(layout);
        return (tab, layout);
    }

    private static void AddRow(FlowLayoutPanel layout, string label, Control control)
    {
        var row = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, Margin = new Padding(0, 0, 0, 8) };
        row.Controls.Add(new Label { Text = label, Width = 130, TextAlign = ContentAlignment.MiddleLeft });
        row.Controls.Add(control);
        layout.Controls.Add(row);
    }

    private static List<(int Index, string En, string He, bool IsCorrect)> ReadOptionRows(DataGridView grid, bool includeCorrect)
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

    private Guid SelectedExerciseId(QuizType type) =>
        _exerciseCombos[type].SelectedValue is Guid id && id != Guid.Empty
            ? id
            : throw new InvalidOperationException($"Select a {type} exercise first.");

    private int SortValue(QuizType type) => (int)_sortInputs[type].Value;
    private void IncrementSort(QuizType type) => _sortInputs[type].Value++;

    private async Task RefreshAllAsync()
    {
        var categories = await _data.GetCategoriesAsync();
        _catGrid.DataSource = categories;

        var catItems = new List<CategoryEntity> { new() { Id = Guid.Empty, Description = "(None)" } };
        catItems.AddRange(categories);
        _exCategory.DataSource = catItems;
        _exCategory.DisplayMember = nameof(CategoryEntity.Description);
        _exCategory.ValueMember = nameof(CategoryEntity.Id);

        var allExercises = await _data.GetExercisesAsync();
        _exGrid.DataSource = allExercises;

        foreach (var (type, combo) in _exerciseCombos)
        {
            var filtered = allExercises.Where(e => e.QuizType == type).ToList();
            combo.DataSource = filtered;
        }

        _editExercise.DataSource = allExercises.ToList();
    }

    private async Task RunActionAsync(Func<Task> action, string successMessage)
    {
        try
        {
            await action();
            _statusLabel.Text = successMessage;
        }
        catch (Exception ex)
        {
            _statusLabel.Text = $"Error: {ex.Message}";
            MessageBox.Show(this, ex.Message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}