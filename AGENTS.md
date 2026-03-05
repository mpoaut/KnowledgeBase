# Repository Guidelines

## Project Structure & Module Organization
This repository currently contains one solution file, `KnowledgeBase.slnx`, and one console app project: `KnowledgeBase.CLI/`.
Use the console app as the active learning and implementation target.

Suggested internal layout in `KnowledgeBase.CLI/` as features grow:
- `Models/` for entities and value objects
- `Services/` for business logic
- `Storage/` for JSON/file persistence
- `Cli/` for command parsing and menu flow

When new apps are added later (API/Desktop/Web), keep them in sibling folders and include them in the same solution.

## Build, Test, and Development Commands
Run commands from repository root:

```powershell
dotnet restore KnowledgeBase.slnx
dotnet build KnowledgeBase.slnx
dotnet run --project .\KnowledgeBase.CLI\KnowledgeBase.CLI.csproj
dotnet test KnowledgeBase.slnx
```

- `restore`: downloads NuGet packages.
- `build`: compiles all projects in the solution.
- `run`: starts the console application.
- `test`: runs all test projects (none yet by default).

## Coding Style & Naming Conventions
- Language: C# (`net10.0`, nullable enabled, implicit usings enabled).
- Indentation: 4 spaces; UTF-8 text files.
- Naming: `PascalCase` for types/methods/properties, `camelCase` for locals/parameters, `_camelCase` for private fields, `I*` for interfaces.
- Keep one public type per file; filename should match type name.
- Prefer small, focused classes and pure methods for core logic.

## Testing Guidelines
No test project exists yet; add one under `tests/` when introducing non-trivial logic.
- Recommended framework: xUnit.
- Test file naming: `<UnitUnderTest>Tests.cs`
- Test method naming: `MethodName_Scenario_ExpectedResult`
- Prioritize tests for parsing, search/filter behavior, and persistence edge cases.

## Console Learning Roadmap (V0-V5)
Focus on `KnowledgeBase.CLI` first and evolve features with C# learning progress:
- `V0 Basic Models`: create/add/list knowledge items (title, content, tags, created time).
- `V1 Local Persistence`: save/load JSON, auto-load on start, auto-save on exit.
- `V2 Search & Filter`: keyword search, tag filtering, simple paging with LINQ.
- `V3 Links & Categories`: `[[title]]` parsing, backlinks, folder/category support.
- `V4 Revision History`: create revisions per edit, view history, rollback by version.
- `V5 Command Refactor`: introduce command handlers (for example, `ICommand`) and separate CLI from core logic for future API migration.

## Commit & Pull Request Guidelines
No Git history is available in this snapshot, so adopt Conventional Commits:
- `feat(cli): add tag filtering`
- `fix(storage): handle missing json file`
- `refactor(cli): split command handlers`

PRs should include:
- clear scope and motivation
- linked issue/task (if any)
- test evidence (`dotnet test` output or manual verification notes)
- screenshots only for UI-facing changes.

## Security & Configuration Tips
- Do not commit secrets, machine-specific paths, or local data dumps.
- Keep generated folders (`bin/`, `obj/`, `.vs/`) out of source control.
