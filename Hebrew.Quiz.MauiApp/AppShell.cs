namespace Hebrew.Quiz.MauiApp
{
    public class AppShell : Shell
    {
        public AppShell()
        {
            Title = "Hebrew.Quiz.MauiApp";

            Items.Add(new ShellContent
            {
                Title = "Home",
                Route = nameof(MainPage),
                ContentTemplate = new DataTemplate(typeof(MainPage))
            });
        }
    }
}
