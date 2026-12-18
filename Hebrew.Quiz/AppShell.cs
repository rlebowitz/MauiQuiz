using Hebrew.Quiz.Views;

namespace Hebrew.Quiz;

public partial class AppShell : Shell
{
    public AppShell()
    {
        FlyoutBehavior = FlyoutBehavior.Disabled;

        // Primary page / tab
        Items.Add(new ShellContent
        {
            Title = "Home",
            Route = nameof(HomePage),
            ContentTemplate = new DataTemplate(() => new HomePage())
        });

        // Example: Additional tab or flyout item
        // var tabBar = new TabBar();
        // tabBar.Items.Add(new Tab
        // {
        //     Title = "Home",
        //     Items = { new ShellContent { ContentTemplate = new DataTemplate(() => new MainPage()) } }
        // });
        // Items.Add(tabBar);

        // Register secondary detail routes for Shell.Current.GoToAsync(...)

        Routing.RegisterRoute(nameof(MultipleChoiceQuizPage), typeof(MultipleChoiceQuizPage));
        Routing.RegisterRoute(nameof(MatchingQuizPage), typeof(MatchingQuizPage));
        Routing.RegisterRoute(nameof(TrueFalseQuizPage), typeof(TrueFalseQuizPage));
        Routing.RegisterRoute(nameof(MultiSelectQuizPage), typeof(MultiSelectQuizPage));
        Routing.RegisterRoute(nameof(FillInQuizPage), typeof(FillInQuizPage));
        Routing.RegisterRoute(nameof(FlashcardQuizPage), typeof(FlashcardQuizPage));
        Routing.RegisterRoute(nameof(OrderingQuizPage), typeof(OrderingQuizPage));
    }
}