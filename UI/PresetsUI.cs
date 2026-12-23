using System;
using Spectre.Console;

namespace Flashcards.UI;

public static class PresetsUI
{
    public static void Title()
    {
        AnsiConsole.Clear();
        AnsiConsole.MarkupLine("[bold blue]FlashhhCards[/]");
        Console.WriteLine();
    }
    public static void QToCancel()
    {
        AnsiConsole.MarkupLine("[dim yellow]Enter q to cancel[/]");
    }
}
