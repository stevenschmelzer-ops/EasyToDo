using Spectre.Console;

/// <summary>
/// Reusable console input, formatting, and generic dictionary helper methods.
/// </summary>
public static class Helper
{
    /// <summary>
    /// Prompts the user for a key and a note, then tries to insert them into the dictionary.
    /// Rejects empty keys and duplicate keys.
    /// </summary>
    public static bool doubleAskToString(IDictionary<string, string> objekt)
    {
        Write("Geben Sie zuerst den string-Schlüssel für das Dict ein: ");
        string frage_1 = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(frage_1))
        {
            return false;
        }

        Write("Nun den Wert des Schlüssels: ");
        string frage_2 = Console.ReadLine()?.Trim() ?? "";

        return objekt.TryAdd(frage_1, frage_2);
    }

    /// <summary>
    /// Extension method that clears the dictionary only if it is non-empty,
    /// returning true when entries were removed and false when it was already empty.
    /// </summary>
    public static bool TryClear<TKey, TValue>(this IDictionary<TKey, TValue> dict)
    {
        if (dict.Count == 0) return false;
        dict.Clear();
        return true;
    }

    /// <summary>
    /// Repeatedly prompts the user until the input can be parsed into type <typeparamref name="T"/>.
    /// </summary>
    public static T Ask<T>(string prompt) where T : IParsable<T>
    {
        while (true)
        {
            Write(prompt);
            string input = ReadLine()?.Trim() ?? "";

            if (T.TryParse(input, null, out T? result))
            {
                return result;
            }

            WriteLine("Ungültige Eingabe, bitte erneut versuchen.");
        }
    }

    /// <summary>
    /// Prints all entries of any dictionary as a formatted Spectre.Console table.
    /// Returns false if the dictionary is empty.
    /// </summary>
    public static bool DictScanner<TKey, TValue>(IDictionary<TKey, TValue> objekt)
    {
        if (objekt.Count == 0)
        {
            AnsiConsole.MarkupLine("[grey]Keine Einträge vorhanden.[/]");
            return false;
        }

        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title($"[yellow]ToDo-Liste ({objekt.Count} {(objekt.Count == 1 ? "Eintrag" : "Einträge")})[/]")
            .AddColumn("[bold cyan]Schlagwort[/]")
            .AddColumn("[bold]Notiz[/]");

        foreach (var item in objekt)
        {
            // Escape user input so square brackets like [urgent] are not parsed as Spectre markup tags.
            string keyText = Markup.Escape(item.Key?.ToString() ?? "");
            string valueText = Markup.Escape(item.Value?.ToString() ?? "");
            table.AddRow($"[yellow]{keyText}[/]", valueText);
        }

        AnsiConsole.Write(table);
        WriteLine();

        return true;
    }

    /// <summary>
    /// Interactive submenu for deleting individual entries or clearing the entire dictionary.
    /// Generic over <typeparamref name="TValue"/> so it can be reused across different dictionary types.
    /// </summary>
    public static void LoeschMenue<TValue>(IDictionary<string, TValue> liste)
    {
        if (!DictScanner(liste))
        {
            return;
        }

        while (true)
        {
            // Use Markup + Console.ReadLine-based Ask instead of AnsiConsole.Ask so redirected input does not fail.
            AnsiConsole.Markup(
                "[red] # [/]Zum Löschen von einzelnen Einträgen drücken Sie bitte 1 + Enter.\n" +
                "[red] ## [/]Um alle Einträge zu löschen: 2026 + Enter.\n\n" +
                "[darkorange] <= [/]Hauptmenü: Drücken Sie m + Enter.\n> ");
            var choice = Ask<string>("").Trim();

            if (choice == "1")
            {
                var schluessel = Ask<string>(
                    "Schlüssel exakt eingeben. Ein Vertipper führt zu unerwünschten Ergebnissen: ").Trim();

                AnsiConsole.MarkupLine(liste.Remove(schluessel)
                    ? $"[green]Löschen von '{Markup.Escape(schluessel)}' erfolgreich.[/]"
                    : $"[red]Eintrag '{Markup.Escape(schluessel)}' nicht vorhanden.[/]");

                if (!DictScanner(liste))
                {
                    return;
                }
            }
            else if (choice == "2026")
            {
                WriteLine("Alle TODO Einträge löschen...");
                AnsiConsole.MarkupLine(liste.TryClear()
                    ? "[green]Alle Einträge erfolgreich gelöscht.[/]"
                    : "[red]Keine Einträge vorhanden.[/]");
                WriteLine();
                return;
            }
            else if (choice == "m")
            {
                break;
            }
            else
            {
                WriteLine("Unerwünschte Eingabe");
                WriteLine();
            }
        }
    }
}