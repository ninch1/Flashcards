using Flashcards.Models;
using Flashcards.Services;
using Spectre.Console;

namespace Flashcards.UI;

public static class StudySessionsUI
{
    public static void Run()
    {
        while (true)
        {
            ShowTitle();
            string choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .AddChoices("Start Study Session", "View Study History", "Return to main menu"));

            switch (choice)
            {
                case "Start Study Session":
                    StartSession();
                    break;
                case "View Study History":
                    ViewHistory();
                    break;
                default:
                    return;
            }
        }
    }

    private static void StartSession()
    {
        ShowTitle();
        List<Stacks> stacks = StudySessionServices.ViewStacks();
        if (stacks.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No stacks found![/]");
            WaitForMenu();
            return;
        }

        const string returnChoice = "Return to study menu";
        var stackChoices = new Dictionary<string, Stacks>();
        for (int i = 0; i < stacks.Count; i++)
        {
            stackChoices.Add($"{i + 1}. {stacks[i].Name}", stacks[i]);
        }

        string choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title("Choose a stack to study")
            .UseConverter(Markup.Escape)
            .AddChoices(stackChoices.Keys.Append(returnChoice)));
        if (choice == returnChoice)
        {
            return;
        }

        Stacks stack = stackChoices[choice];
        List<Flashcard> cards = StudySessionServices.ViewFlashcards(stack.Id);
        if (cards.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]This stack has no flashcards![/]");
            WaitForMenu();
            return;
        }

        int score = 0;
        for (int i = 0; i < cards.Count; i++)
        {
            ShowTitle();
            AnsiConsole.WriteLine($"{stack.Name} | Card {i + 1} of {cards.Count}");
            AnsiConsole.WriteLine($"Question: {cards[i].Question}");

            string action = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .AddChoices("Flip flashcard", "Cancel study session"));
            if (action == "Cancel study session")
            {
                return;
            }

            AnsiConsole.WriteLine($"Answer: {cards[i].Answer}");
            string result = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("Did you get it right?")
                .AddChoices("Yes", "No"));
            if (result == "Yes")
            {
                score++;
            }
        }

        StudySessionServices.SaveSession(stack.Id, score, cards.Count);
        ShowTitle();
        AnsiConsole.MarkupLine($"[green]Session complete! Score: {score}/{cards.Count}[/]");
        WaitForMenu();
    }

    private static void ViewHistory()
    {
        ShowTitle();
        List<StudySession> sessions = StudySessionServices.ViewHistory();
        if (sessions.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No study sessions found![/]");
        }
        else
        {
            var table = new Table();
            table.AddColumn("Date");
            table.AddColumn("Stack");
            table.AddColumn("Score");

            foreach (StudySession session in sessions)
            {
                table.AddRow(session.CompletedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                    Markup.Escape(session.StackName), $"{session.Score}/{session.TotalCards}");
            }

            AnsiConsole.Write(table);
        }

        WaitForMenu();
    }

    private static void ShowTitle()
    {
        PresetsUI.Title();
        AnsiConsole.MarkupLine("[#ADD8E6]Study Area[/]");
    }

    private static void WaitForMenu()
    {
        AnsiConsole.MarkupLine("[yellow]Press any key to return to the study menu...[/]");
        Console.ReadKey(true);
    }
}
