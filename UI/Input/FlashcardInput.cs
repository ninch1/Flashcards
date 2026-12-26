using System;
using Flashcards.Services;
using Microsoft.VisualBasic;
using Spectre.Console;

namespace Flashcards.UI.Input;

static public class FlashcardInput
{
    public static string Question()
    {
        string question = AnsiConsole.Ask<string>("[green]Enter a question[/]:");
        if (question == null || question.Length > 100)
        {
            AnsiConsole.MarkupLine("[red]Please provide non-null question that has less than 100 characters or enter q to return to menu![/]");
            AnsiConsole.MarkupLine("[red]Press any key to try again...[/]");
            Console.ReadKey();
            return Question();
        }
        return question;
    }

    public static string Answer()
    {
        string answer = AnsiConsole.Ask<string>("[green]Enter the answer to question[/]:");
        if (answer == null || answer.Length > 100)
        {
            AnsiConsole.MarkupLine("[red]Please provide non-null answer that has less than 100 characters or enter q to return to menu![/]");
            AnsiConsole.MarkupLine("[red]Press any key to try again...[/]");
            Console.ReadKey();
            return Answer();
        }
        return answer;
    }

    public static string Stack()
    {
        string idInput = AnsiConsole.Ask<string>("[green]Enter id of a Stack that this Flashcard will belong to[/]:");
        if (idInput == "q") return idInput;

        var parsed = int.TryParse(idInput, out var id);
        if (!parsed || id <= 0)
        {
            AnsiConsole.MarkupLine("[red]Please enter valid id![/]");
            AnsiConsole.MarkupLine("[red]Press any key to try again...[/]");
            Console.ReadKey();
            return Stack();
        }

        if (!StacksServices.ContainsRow(id))
        {
            AnsiConsole.MarkupLine("[red]Stack with this id does not exist![/]");
            AnsiConsole.MarkupLine("[red]Press any key to try again...[/]");
            Console.ReadKey();
            return Stack();
        }

        return $"{id}";
    }
}
