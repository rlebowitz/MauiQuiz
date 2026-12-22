using Hebrew.Quiz.Winforms.Controls.Tabs;
using Hebrew.Quiz.Winforms.Services;
using Hebrew.Quiz.WinForms.Controls.Tabs;

namespace Hebrew.Quiz.Winforms
{
    public partial class MainForm : Form
    {
        private readonly QuizDataService _data;
        private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
        private readonly ToolStripStatusLabel _statusLabel = new("Ready");
        private readonly List<IQuizTabControl> _tabControls = [];

        public MainForm(QuizDataService data)
        {
            _data = data;
            Text = "Hebrew Quiz Editor (EF Core / SQLite)";
            Size = new Size(980, 680);

            var categoriesTab = new CategoriesTabControl(_data);
            categoriesTab.DataChanged += RefreshAllAsync;

            var exercisesTab = new ExercisesTabControl(_data);
            exercisesTab.DataChanged += RefreshAllAsync;

            var mcqTab = new MultipleChoiceTabControl(_data);
            var multiSelectTab = new MultiSelectTabControl(_data);
            var trueFalseTab = new TrueFalseTabControl(_data);
            var fillInTab = new FillInTabControl(_data);
            var flashcardsTab = new FlashcardsTabControl(_data);
            var matchingTab = new MatchingTabControl(_data);
            var orderingTab = new OrderingTabControl(_data);
            var editTab = new EditQuizzesTabControl(_data);

            AddTab("Categories", categoriesTab);
            AddTab("Exercises", exercisesTab);
            AddTab("Multiple Choice", mcqTab);
            AddTab("Multi-Select", multiSelectTab);
            AddTab("True / False", trueFalseTab);
            AddTab("Fill-In", fillInTab);
            AddTab("Flashcards", flashcardsTab);
            AddTab("Matching", matchingTab);
            AddTab("Ordering", orderingTab);
            AddTab("Edit Quizzes", editTab);

            foreach (var ctrl in ControlsOfType<UserControl>(categoriesTab, exercisesTab, mcqTab, multiSelectTab, trueFalseTab, fillInTab, flashcardsTab, matchingTab, orderingTab, editTab))
            {
                var evt = ctrl.GetType().GetEvent(nameof(CategoriesTabControl.StatusReported));
                evt?.AddEventHandler(ctrl, (Action<string, bool>)SetStatus);
            }

            var statusStrip = new StatusStrip { Dock = DockStyle.Bottom };
            statusStrip.Items.Add(_statusLabel);

            Controls.Add(_tabs);
            Controls.Add(statusStrip);

            Shown += async (_, _) => await RefreshAllAsync();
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

        private async Task RefreshAllAsync()
        {
            var categories = await _data.GetCategoriesAsync();
            var exercises = await _data.GetExercisesAsync();

            foreach (var tab in _tabControls)
                await tab.RefreshDataAsync(categories, exercises);
        }

        private void SetStatus(string message, bool isError)
        {
            _statusLabel.Text = message;
            _statusLabel.ForeColor = isError ? Color.DarkRed : SystemColors.ControlText;
        }

        private static T[] ControlsOfType<T>(params T[] items) => items;
    }
}
