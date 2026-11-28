# EasyToDo

A lightweight C# console To-Do list built with **.NET 11** and **[Spectre.Console](https://spectreconsole.net/)**.

I created this project after roughly two weeks of learning C# (on my path toward game development with Unity) to practice core language concepts in a clean, working CLI application.

> **Note:** The console UI prompts and messages are in German, while the source code comments and this README are written in English.

## Features

- **Add entries (`1`):** Store keyword-and-note pairs in a `SortedDictionary<string, string>` (automatically sorted alphabetically by keyword). Empty or duplicate keys are rejected.
- **View entries (`2`):** Render all entries in a formatted, rounded `Spectre.Console` table with safe markup escaping (inputs containing `[` or `]` will not break the UI).
- **Delete submenu (`3`):** Remove a single entry by exact keyword or clear the entire list at once (`2026`), powered by a reusable generic helper (`LoeschMenue`).
- **Clean exit (`4`):** Exits the main loop gracefully.

*Data is intentionally kept in memory for now; file/database persistence (e.g. JSON or SQLite) is left for a later learning milestone.*

## Example Output

```text
  ToDo-Liste (2 Einträge)
╭────────────┬────────────╮
│ Schlagwort │ Notiz      │
├────────────┼────────────┤
│ [wichtig]  │ Test       │
│ Cremant    │ 5 Flaschen │
╰────────────┴────────────╯
```

## What I Practiced & Learned

- Working with `SortedDictionary<string, string>` and programming against the `IDictionary<TKey, TValue>` interface
- Writing reusable **generic methods** and **extension methods** (`DictScanner<TKey, TValue>`, `LoeschMenue<TValue>`, `TryClear<TKey, TValue>`, `Ask<T>` with `IParsable<T>`)
- `switch` / `case` menu control flow and input sanitization (`.Trim()`, `string.IsNullOrWhiteSpace`)
- Terminal styling and escaping user-supplied text with `Spectre.Console` (`Table`, `AnsiConsole.MarkupLine`, `Markup.Escape`)

## Project Structure

```text
├── EasyToDo.slnx                         # Solution file
├── README.md
└── Kapitel 1. Easy Start/
    ├── EasyToDo.csproj                   # Project file (.NET 11, Spectre.Console 0.57.2)
    ├── Helper/
    │   └── Helper.cs                     # Generic dictionary, menu, and input helpers
    └── Scripte/
        └── EasyToDo.cs                   # Main menu loop and entry point
```

## Prerequisites & Running Locally

- [.NET 11 SDK](https://dotnet.microsoft.com/) (as targeted by `EasyToDo.csproj`)

Run the application from the repository root:

```bash
dotnet run --project "Kapitel 1. Easy Start/EasyToDo.csproj"
```

Or open `EasyToDo.slnx` in Rider / Visual Studio / VS Code and run the `EasyToDo` project.
