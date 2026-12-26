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
                    UpdateFlashcardUI();
                    break;
                case 4:
                    RemoveFlashcardUI();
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

    public static void UpdateFlashcardUI()
    {
        PresetsUI.Title();
        AnsiConsole.MarkupLine("[#ADD8E6]Flashcards[/]");
        var id = AnsiConsole.Ask<string>("[green]Please enter id of Flashcard you want to update[/] [dim yellow](or q to cancel)[/]:");
        if (id == "q") return;
        if (id == null || !int.TryParse(id, out int rowId) || rowId <= 0)
        {
            AnsiConsole.MarkupLine("[red]Please enter valid id![/]");
            AnsiConsole.MarkupLine("[yellow]Press any key to try again...[/]");
            Console.ReadKey();
            UpdateFlashcardUI();
            return;
        }
        else if (!FlashcardServices.ContainsRow(rowId))
        {
            AnsiConsole.MarkupLine("[red]Flashcard with this id does not exist![/]");
            AnsiConsole.MarkupLine("[yellow]Press any key to try again...[/]");
            Console.ReadKey();
            UpdateFlashcardUI();
            return;
        }

        Dictionary<string, int> updateChoices = new Dictionary<string, int>
        {
            { "Question", 1 },
            { "Answer", 2 },
            { "Stack id", 3 },
            { "Return to flashcards menu", 4 }
        };

        PresetsUI.Title();
        AnsiConsole.MarkupLine("[#ADD8E6]Update Flashcard[/]");
        var updateChoiceInput = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .AddChoices(updateChoices.Keys));
        var updateChoice = updateChoices[updateChoiceInput];

        if (updateChoice == 4) return;

        switch (updateChoice)
        {
            case 1:
                PresetsUI.QToCancel();
                string question = FlashcardInput.Question();
                if (question == "q") return;
                FlashcardServices.UpdateQuestion(rowId, question);
                break;
            case 2:
                PresetsUI.QToCancel();
                string answer = FlashcardInput.Answer();
                if (answer == "q") return;
                FlashcardServices.UpdateAnswer(rowId, answer);
                break;
            case 3:
                PresetsUI.QToCancel();
                string stackId = FlashcardInput.Stack();
                if (stackId == "q") return;
                FlashcardServices.UpdateStack(rowId, int.Parse(stackId));
                break;
            default:
                return;
        }

        PresetsUI.Title();
        AnsiConsole.MarkupLine("[green]Flashcard was updated successfully![/]");
        AnsiConsole.MarkupLine("[yellow]Press any key to return to menu...[/]");
        Console.ReadKey();
    }

    public static void RemoveFlashcardUI()
    {
        PresetsUI.Title();
        AnsiConsole.MarkupLine("[#ADD8E6]Flashcards[/]");
        var id = AnsiConsole.Ask<string>("[green]Please enter id of Flashcard you want to remove[/] [dim yellow](or q to cancel)[/]:");
        if (id == "q") return;
        if (id == null || !int.TryParse(id, out int rowId) || rowId <= 0)
        {
            AnsiConsole.MarkupLine("[red]Please enter valid id![/]");
            AnsiConsole.MarkupLine("[yellow]Press any key to try again...[/]");
            Console.ReadKey();
            RemoveFlashcardUI();
            return;
        }
        else if (!FlashcardServices.ContainsRow(rowId))
        {
            AnsiConsole.MarkupLine("[red]Flashcard with this id does not exist![/]");
            AnsiConsole.MarkupLine("[yellow]Press any key to try again...[/]");
            Console.ReadKey();
            RemoveFlashcardUI();
            return;
        }
        FlashcardServices.RemoveFlashcard(rowId);
        PresetsUI.Title();
        AnsiConsole.MarkupLine("[green]Flashcard was removed successfully![/]");
        AnsiConsole.MarkupLine("[yellow]Press any key to return to menu...[/]");
        Console.ReadKey();
    }
}
