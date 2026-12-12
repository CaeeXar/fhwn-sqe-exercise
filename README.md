# Bank System – SQE Exercise

Business logic module of a simple bank system with a command-line frontend, developed as the exercise for the course Software Quality Engineering. The focus is on applying the course's quality engineering methods in each phase: requirements engineering, architecture, design, test design, implementation and traceability.

Team: Samuel Erdö, Servet-can Simsek

## Build and run

Requires the .NET 10 SDK. Commands from the repository root:

| Task                                  | Command                                                     |
| ------------------------------------- | ----------------------------------------------------------- |
| Build                                 | `dotnet build`                                              |
| Start the CLI                         | `dotnet run --project src/BankSystem.Cli`                   |
| All tests with coverage               | `dotnet test`                                               |
| Unit tests only, with coverage        | `dotnet test --filter Unit`                                 |
| End-to-end tests only                 | `dotnet test --filter EndToEnd`                             |
| Integration tests only, with coverage | `dotnet test --filter Integration`                          |
| Static code analysis, as in CI        | `dotnet build --no-incremental -warnaserror`                |
| Static code analysis with all rules   | `dotnet build --no-incremental -p:AnalysisLevel=latest-all` |

The analyzers run during compilation; `--no-incremental` makes sure the code is compiled and analyzed again.

Each test run prints the coverage table and writes `tests/BankSystem.Tests/TestResults/coverage.cobertura.xml`. The tests run automatically on each pull request (GitHub Actions).

## Contents

| Document                                                   | Content                                                                     |
| ---------------------------------------------------------- | --------------------------------------------------------------------------- |
| [CONTRIBUTING.md](CONTRIBUTING.md)                         | IDs, branch, commit and pull request rules                                  |
| [docs/open-questions.md](docs/open-questions.md)           | Questions for the product owner and team decisions                          |
| [docs/requirements.md](docs/requirements.md)               | Final requirements, constraints and non-requirements                        |
| [docs/domain-model.md](docs/domain-model.md)               | Domain diagram of the bank problem space and terms                          |
| [docs/user-stories.md](docs/user-stories.md)               | User stories with acceptance criteria, mapped to requirements               |
| [docs/architecture.md](docs/architecture.md)               | Modules, interfaces, testability and decision records                       |
| [docs/design.md](docs/design.md)                           | Classes, account states, commands, design per user story and design changes |
| [docs/test-plan.md](docs/test-plan.md)                     | Test levels, design techniques, entry and exit criteria                     |
| [docs/test-design.md](docs/test-design.md)                 | Test models per technique and planned tests per user story                  |
| [docs/traceability-matrix.md](docs/traceability-matrix.md) | Requirements, user stories, design and commits against tests                |
| [docs/sqe-log.md](docs/sqe-log.md)                         | SQE actions with outcome, difficulties and learnings                        |
