using System;
using Flashcards.DTOs.Stack;
using Flashcards.Models;
using Flashcards.Services;
using Flashcards.UI.Input;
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
                    ViewStacksUI();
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
        string name = StackInput.Name();
        if (name == "q") return;
        if (StacksServices.Contains(name))
        {
            AnsiConsole.MarkupLine("[yellow]Stack with this name already exists![/]");
            AnsiConsole.MarkupLine("[yellow]Press any key to try again...[/]");
            Console.ReadKey();
            AddUI();
            return;
        }
        StackCreateDTO newStack = new StackCreateDTO(name);
        StacksServices.CreateNew(newStack);
        PresetsUI.Title();
        AnsiConsole.MarkupLine("[green]New Stack was created successfully![/]");
        AnsiConsole.MarkupLine("[yellow]Press any key to return to menu...[/]");
        Console.ReadKey();
    }
    public static void ViewStacksUI()
    {
        PresetsUI.Title();
        AnsiConsole.MarkupLine("[#ADD8E6]Stacks[/]");

        List<StackUserDTO> stacks = StacksServices.ViewAllStacks();
        if (stacks.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No stacks found![/]");
        }
        else
        {
            var table = new Table();
            table.AddColumn("Row Number");
            table.AddColumn("Name");

            foreach (var stack in stacks)
            {
                table.AddRow(stack.RowNumber.ToString(), stack.Name);
            }

            AnsiConsole.Write(table);
        }

        AnsiConsole.MarkupLine("[yellow]Press any key to return to menu...[/]");
        Console.ReadKey();
    }
}
