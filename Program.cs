using Flashcards;
using Spectre.Console;

ProgramStartup.Startup();

Dictionary<string, int> menuChoices = new Dictionary<string, int>
{
    { "Stacks", 1 },
    { "Flashcards", 2 },
    { "Study Area", 3 },
    { "Quit", 4 }
};

while (true)
{
    AnsiConsole.Clear();
    AnsiConsole.MarkupLine("[bold blue]FlashhhCards[/]");

    var menuChoiceInput = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .AddChoices(menuChoices.Keys));

    var menuChoice = menuChoices[menuChoiceInput];

    if (menuChoice == 4) break;


}