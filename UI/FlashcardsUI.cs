using System;
using Flashcards.DTOs.Flashcard;
using Flashcards.DTOs.Stack;
using Flashcards.Models;
using Flashcards.Services;
using Flashcards.UI.Input;
using Microsoft.AspNetCore.Components.Web;
using Spectre.Console;

namespace Flashcards.UI;

public static class FlashcardsUI
{
    static Dictionary<string, int> crudChoices = new Dictionary<string, int>
    {
        { "View Flashcards", 1 },
        { "Add Flashcard", 2 },
        { "Update Flashcard", 3 },
        { "Remove Flashcard", 4 },
        { "Return to main menu", 5 }
    };
    public static void Run()
    {
        while (true)
        {
            PresetsUI.Title();
            AnsiConsole.MarkupLine("[#ADD8E6]Flashcards[/]");

            var crudChoiceInput = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .AddChoices(crudChoices.Keys));

            var crudChoice = crudChoices[crudChoiceInput];

            if (crudChoice == 5) break; // Return to main menu

            switch (crudChoice)
            {
                case 1:
                    ViewFlashcardsUI();
                    break;
                case 2:
                    AddFlashcardsUI();
                    break;
                case 3:
                    UpdateStackUI();
                    break;
                case 4:
                    RemoveStackUI();
                    break;
                default:
                    break;
            }
        }
    }

    public static void AddFlashcardsUI()
    {
        PresetsUI.Title();
        AnsiConsole.MarkupLine("[#ADD8E6]Add Flashcard[/]");
        PresetsUI.QToCancel();
        string question = FlashcardInput.Question();
        if (question == "q") return;
        string answer = FlashcardInput.Answer();
        if (answer == "q") return;
        string stackId = FlashcardInput.Stack();
        if (stackId == "q") return;
        FlashcardCreateDTO newFlashcard = new FlashcardCreateDTO(question, answer, int.Parse(stackId));
        FlashcardServices.CreateNew(newFlashcard);
        PresetsUI.Title();
        AnsiConsole.MarkupLine("[green]New Flashcard was created successfully![/]");
        AnsiConsole.MarkupLine("[yellow]Press any key to return to menu...[/]");
        Console.ReadKey();
    }

    public static void ViewFlashcardsUI()
    {
        PresetsUI.Title();
        AnsiConsole.MarkupLine("[#ADD8E6]Flashcards[/]");

        List<FlashcardUserDTO> flashcards = FlashcardServices.ViewAllFlashcards();
        if (flashcards.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No flashcards found![/]");
        }
        else
        {
            var table = new Table();
            table.AddColumn("Row Number");
            table.AddColumn("Question");
            table.AddColumn("Answer");
            table.AddColumn("Stack Id");

            foreach (var flashcard in flashcards)
            {
                table.AddRow(flashcard.RowNumber.ToString(),
                            flashcard.Question,
                            flashcard.Answer,
                            flashcard.Stack);
            }

            AnsiConsole.Write(table);
        }

        AnsiConsole.MarkupLine("[yellow]Press any key to return to menu...[/]");
        Console.ReadKey();
    }

    public static void UpdateStackUI()
    {
        PresetsUI.Title();
        AnsiConsole.MarkupLine("[#ADD8E6]Stacks[/]");
        var id = AnsiConsole.Ask<string>("[green]Please enter id of Stack you want to update[/] [dim yellow](or q to cancel)[/]:");
        if (id == "q") return;
        if (id == null || !int.TryParse(id, out int rowId) || rowId <= 0)
        {
            AnsiConsole.MarkupLine("[red]Please enter valid id![/]");
            AnsiConsole.MarkupLine("[yellow]Press any key to try again...[/]");
            Console.ReadKey();
            UpdateStackUI();
            return;
        }
        else if (!StacksServices.ContainsRow(rowId))
        {
            AnsiConsole.MarkupLine("[red]Stack with this id does not exist![/]");
            AnsiConsole.MarkupLine("[yellow]Press any key to try again...[/]");
            Console.ReadKey();
            UpdateStackUI();
            return;
        }
        var newName = AnsiConsole.Ask<string>("[green]Please enter new name for the Stack[/] [dim yellow](or q to cancel)[/]:");
        if (newName == "q") return;
        if (newName == null || newName.Length < 1 || newName.Length > 100)
        {
            AnsiConsole.MarkupLine("[red]Please enter valid name, under 100 characters![/]");
            AnsiConsole.MarkupLine("[yellow]Press any key to try again...[/]");
            Console.ReadKey();
            UpdateStackUI();
            return;
        }
        StacksServices.UpdateStack(rowId, newName);
        PresetsUI.Title();
        AnsiConsole.MarkupLine("[green]Stack was updated successfully![/]");
        AnsiConsole.MarkupLine("[yellow]Press any key to return to menu...[/]");
        Console.ReadKey();
    }

    public static void RemoveStackUI()
    {
        PresetsUI.Title();
        AnsiConsole.MarkupLine("[#ADD8E6]Stacks[/]");
        var id = AnsiConsole.Ask<string>("[green]Please enter id of Stack you want to remove[/] [dim yellow](or q to cancel)[/]:");
        if (id == "q") return;
        if (id == null || !int.TryParse(id, out int rowId) || rowId <= 0)
        {
            AnsiConsole.MarkupLine("[red]Please enter valid id![/]");
            AnsiConsole.MarkupLine("[yellow]Press any key to try again...[/]");
            Console.ReadKey();
            RemoveStackUI();
            return;
        }
        else if (!StacksServices.ContainsRow(rowId))
        {
            AnsiConsole.MarkupLine("[red]Stack with this id does not exist![/]");
            AnsiConsole.MarkupLine("[yellow]Press any key to try again...[/]");
            Console.ReadKey();
            RemoveStackUI();
            return;
        }
        StacksServices.RemoveStack(rowId);
        PresetsUI.Title();
        AnsiConsole.MarkupLine("[green]Stack was removed successfully![/]");
        AnsiConsole.MarkupLine("[yellow]Press any key to return to menu...[/]");
        Console.ReadKey();
    }
}
