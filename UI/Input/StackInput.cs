using System;
using Spectre.Console;

namespace Flashcards.UI.Input;

static public class StackInput
{
    public static string Name()
    {
        PresetsUI.Title();
        AnsiConsole.MarkupLine("[#ADD8E6]Add Stack[/]");
        PresetsUI.QToCancel();
        string name = AnsiConsole.Ask<string>("[green]Enter Stack name[/]:");
        if (name == null || name.Length > 100)
        {
            AnsiConsole.MarkupLine("[red]Please provide non-null name for Stack that has less than 100 characters or enter q to return to menu![/]");
            AnsiConsole.MarkupLine("[red]Press any key to try again...[/]");
            Console.ReadKey();
            return Name();
        }
        return name;
    }
}
