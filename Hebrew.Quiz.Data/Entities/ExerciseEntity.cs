namespace Hebrew.Quiz.Data.Entities;

public class ExerciseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string EnTitle { get; set; } = string.Empty;
    public string HeTitle { get; set; } = string.Empty;
    public QuizType QuizType { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsHebrew { get; set; } = true;
    public string LessonId { get; set; } = string.Empty;

    public List<CategoryEntity> Categories { get; set; } = [];

    // Questions belonging to this exercise (only the collection matching QuizType is populated)
    public List<MultipleChoiceQuestionEntity> McqQuestions { get; set; } = [];
    public List<MultiSelectQuestionEntity> MultiSelectQuestions { get; set; } = [];
    public List<TrueFalseQuestionEntity> TrueFalseQuestions { get; set; } = [];
    public List<FillInQuestionEntity> FillInQuestions { get; set; } = [];
    public List<FlashcardEntity> Flashcards { get; set; } = [];
    public List<MatchPairEntity> MatchPairs { get; set; } = [];
    public List<OrderingItemEntity> OrderingItems { get; set; } = [];
}
