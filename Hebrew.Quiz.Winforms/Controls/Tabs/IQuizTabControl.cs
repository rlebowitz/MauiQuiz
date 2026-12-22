using Hebrew.Quiz.Data.Entities;

namespace Hebrew.Quiz.Winforms.Controls.Tabs;

public interface IQuizTabControl
{
    Task RefreshDataAsync(IReadOnlyList<CategoryEntity> categories, IReadOnlyList<ExerciseEntity> exercises);
}
