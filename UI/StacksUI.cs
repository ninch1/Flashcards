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
        { "Return to main menu", 5 }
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

            if (crudChoice == 5) break; // Return to main menu

            switch (crudChoice)
            {
                case 1:
                    ViewStacksUI();
                    break;
                case 2:
                    AddStackUI();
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

    public static void AddStackUI()
    {
        string name = StackInput.Name();
        if (name == "q") return;
        if (StacksServices.Contains(name))
        {
            AnsiConsole.MarkupLine("[yellow]Stack with this name already exists![/]");
            AnsiConsole.MarkupLine("[yellow]Press any key to try again...[/]");
            Console.ReadKey();
            AddStackUI();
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
