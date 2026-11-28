using Spectre.Console;

// Data store: keeps To-Do entries sorted alphabetically by keyword
SortedDictionary<string, string> liste = [];

// Application entry point and welcome banner
WriteLine("Willkommen bei EasyToDo. Nennen Sie ein Schlagwort und dann eine kurze Notiz dazu.");
WriteLine("Beispiel: 'Cremant', '5 Flaschen von X und 3 weitere von Y'");

// Main menu loop
while (true)
{
    AnsiConsole.MarkupLine("[darkorange]Sie sind im Hauptmenü.[/]");
    var choice = Ask<string>("1 Eintragen | 2 ToDos anzeigen | 3 Einträge löschen | 4 Beenden\n> ").Trim();

    switch (choice)
    {
        // Add a new keyword + note pair
        case "1":
            AnsiConsole.MarkupLine("[green]Eintragen:[/]");
            AnsiConsole.MarkupLine(doubleAskToString(liste) 
                ? "[green]Eintrag erfolgreich.[/]"
                : "[red]Eintrag misslungen. Eintrag vorhanden oder leere Eingabe getätigt.[/]");
            break;

        // Display all current entries in a Spectre.Console table
        case "2":
            DictScanner(liste);
            break;

        // Open the reusable delete submenu (single entry or clear all)
        case "3":
            AnsiConsole.MarkupLine("[yellow]TODO Liste Anzeigen...[/]");
            LoeschMenue(liste);
            break;

        // Exit the application cleanly (return breaks out of the outer while loop)
        case "4":
            WriteLine("Auf Wiedersehen.");
            return;

        // Handle invalid menu selections
        default:
            WriteLine("Inkorrekte Eingabe. Nur Menüpunkt + Enter.");
            continue;
    }
}