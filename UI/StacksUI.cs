using System;
using Microsoft.AspNetCore.Components.Web;
using Spectre.Console;

namespace Flashcards.UI;

public static class StacksUI
{
    static Dictionary<string, int> crudChoices = new Dictionary<string, int>
    {
        { "View Stacks", 1 },
        { "Add Stack", 2 },
        { "Update Stack", 3 },
        { "Remove Stack", 4 },
        { "Return to main menu", 4 }
    };
    public static void Run()
    {
        while (true)
        {
            PresetsUI.Title();
            AnsiConsole.MarkupLine("[#ADD8E6]Stacks[/]");

            var crudChoiceInput = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .AddChoices(crudChoices.Keys));

            var crudChoice = crudChoices[crudChoiceInput];

            if (crudChoice == 4) break; // Return to main menu

            switch (crudChoice)
            {
                case 1:
                    break;
                case 2:
                    AddUI();
                    break;
                case 3:
                    break;
                case 4:
                    break;
                default:
                    break;
            }
        }
    }

    public static void AddUI()
    {
        PresetsUI.Title();
        AnsiConsole.MarkupLine("[#ADD8E6]Add Stack[/]");
        PresetsUI.QToCancel();
        var name = AnsiConsole.Ask<string>("[green]Enter Stack name[/]:");
    }
}
