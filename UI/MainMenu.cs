using System;
using Spectre.Console;

namespace Flashcards.UI;

static public class MainMenu
{
    static Dictionary<string, int> menuChoices = new Dictionary<string, int>
{
    { "Stacks", 1 },
    { "Flashcards", 2 },
    { "Study Area", 3 },
    { "Quit", 4 }
};
    static public void Run()
    {
        while (true) // Main Menu, runs infinitely
        {
            PresetsUI.Title();

            var menuChoiceInput = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .AddChoices(menuChoices.Keys));

            var menuChoice = menuChoices[menuChoiceInput];

            if (menuChoice == 4) break; // Quit

            switch (menuChoice)
            {
                case 1:
                    StacksUI.Run();
                    break;
                case 2:
                    FlashcardsUI.Run();
                    break;
                case 3:
                    StudySessionsUI.Run();
                    break;
                default:
                    break;
            }
        }
    }
}
