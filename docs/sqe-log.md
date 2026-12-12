# SQE Log

## 2026-11-20 · Requirements engineering · Requirements Checklist

- Method: Requirements Checklist (deck 02, p. 10), Dimensions of Software Quality (deck 01, p. 2)
- Object: raw requirements from the exercise
- Participants: Samuel Erdö, Servet-can Simsek
- Findings: unclear 10 · not quantitatively described 4 · not prioritized 1 · technical or architectural risk 3 · quality dimensions 1 · cost drivers 0 · no business case 0 · too many 0
- Outcome: 6 team decisions, 13 questions for the PO, see [open-questions.md](open-questions.md)

## 2026-11-29 · Requirements engineering · Clarification with the product owner

- Method: Requirements Checklist (deck 02, p. 10): "Ask for clarification. Suggest and present."
- Object: Q-01 to Q-13 in [open-questions.md](open-questions.md)
- Participants: Samuel Erdö, Servet-can Simsek, product owner
- Findings: confirmed 11 · changed 1 (Q-01) · partly answered 1 (Q-10) · follow-up team decisions 3 (Q-20 to Q-22)
- Outcome: 37 requirements in [requirements.md](requirements.md), 6 of them architecture-relevant; 4 remaining assumptions to be confirmed with the list.

## 2026-12-02 · Requirements engineering · Requirements review

- Method: review against the characteristics of good requirements, ISO 29148 (deck 02, p. 6), and the Requirements Review Checklist (deck 02, p. 10)
- Object: REQ-01 to REQ-37 in [requirements.md](requirements.md)
- Participants: Servet-can Simsek (reviewer), Samuel Erdö (author)
- Findings: 7 · complete 2 (REQ-11, REQ-30) · unambiguous 1 (REQ-09/REQ-25) · traceable and unambiguous 1, to the PO (REQ-17) · set consistency, same term 2 (REQ-11/REQ-34, REQ-22) · singular 1, rejected (REQ-04, 08, 10, 22, 32, 36: one rule each, no split) · no findings for consistent, feasible, implementation free, necessary, verifiable, affordable, bounded
- Outcome: 6 accepted, 1 rejected; REQ-09, 11, 17, 22, 25, 30, 34 reworded; still 37 requirements, 6 architecture-relevant; 6 requirements with assumptions (REQ-09, 17, 25, 27, 28, 29); new PO question Q-23 in [open-questions.md](open-questions.md)

## 2026-12-02 · Requirements engineering · Validation with the product owner

- Method: validation of the documented requirements against user needs (deck 02, p. 2)
- Object: REQ-01 to REQ-37, open question Q-23
- Participants: Samuel Erdö, Servet-can Simsek, product owner
- Findings: all requirements and the 6 remaining assumptions confirmed; Q-23 answered as proposed (per account)
- Outcome: final list of 37 requirements, no open assumptions

## 2026-12-02 · Requirements engineering · Difficulties and learnings

- Difficulties: The raw requirements left 19 points open. The product owner changed our proposal for identifying customers (Q-01), which needed three follow-up decisions. One pull request (#1) was merged before its last commit was pushed, so its title names requirements it does not contain; #2 completed it.
- Learnings: Sending a proposal with every question let the product owner answer most of them with "ok". Writing singular requirements turned 9 functions into 37 requirements, and the review still found the same thing named in different ways.

## 2026-12-08 · Architecture · Initial architecture quality assurance

- Method: functional check, every requirement assigned to a module (deck 02, p. 16)
- Object: REQ-01 to REQ-37 against DES-01 to DES-05 in [architecture.md](architecture.md)
- Participants: Servet-can Simsek, Samuel Erdö
- Findings: all 37 requirements assigned to at least one module, none missing
- Outcome: no change

## 2026-12-08 · Architecture · Active Design Review

- Method: Active Design Review (deck 02, p. 20); questionnaire with 6 tasks, one per critical issue: K1 check order and error code for several violations, K2 account ID assignment, K3 customer assignment by name, K4 no write on rejection, K5 data types and amount errors, K6 CLI and business logic testable separately; the reviewer worked from the documentation only
- Object: [architecture.md](architecture.md) and its diagrams
- Participants: Servet-can Simsek (designer), Samuel Erdö (reviewer)
- Findings: 9 · 7 from the review, 2 more from the designer's preparation (case-insensitive comparison, message texts)
  - Task 1 (K1): 1 of 6 calls answered as designed; the check order was not understood
  - Task 2 (K2): correct; repository calls and `Account` constructor guessed; ID range beyond 99999999 not covered
  - Task 3 (K3): correct; customer report for an empty name guessed
  - Task 4 (K4): correct; `Account` constructor and value comparison guessed
  - Task 5 (K5): correct; amount format details guessed
  - Task 6 (K6): not answerable; argument handling of the CLI missing
- Outcome: [architecture.md](architecture.md) changed: account open checked before the amount, check order marked in the table and in the withdraw diagram; CLI trims arguments and shows the usage for unknown commands, syntax follows in the design; DES-04 calls per operation; `EmptyCustomerName` for the customer report; exact format of amounts and account IDs; `Account` as positional record, `ErrorCode` as enum; ordinal case-insensitive name comparison; DES-03 writes the message texts. New PO question Q-24 in [open-questions.md](open-questions.md)

## 2026-12-08 · Architecture · Difficulties and learnings

- Difficulties: With the command syntax left to the design, the interface between CLI and business logic was underspecified, and one sentence on the check order did not settle which error applies when several rules fail.
- Learnings: The check order and the CLI interface were clear only to the designer until the reviewer had to use them.

## 2026-12-08 · Test planning · Test plan

- Method: test planning activities (deck 03, p. 8–10): test levels, test case design techniques, entry and exit criteria
- Object: REQ-01 to REQ-37, AC-01.1 to AC-09.3, DES-01 to DES-05
- Participants: Samuel Erdö
- Findings: the architecture's testability table fixed what each level tests and which doubles it uses; the product owner agreed to a short plan without product risk analysis
- Outcome: [test-plan.md](test-plan.md): three test levels, one technique per subject, 40 end-to-end tests, exit criterion 100 % line coverage by unit tests

## 2026-12-08 · Test planning · Difficulties and learnings

- Difficulties: Deciding what counts as one end-to-end test for the KPI, and which test level checks that a rejection writes nothing.
- Learnings: Observation and control points defined in the architecture made the test levels almost a direct translation.

## 2026-12-08 · Implementation · Test design

- Method: equivalence classes, boundary and special values (deck 05, p. 18), decision tables with boundary values per rule (deck 05, p. 19–23), state transition tree and expectation matrix (deck 05, p. 10–15), model of containers (deck 05, p. 17), use case with main and alternative scenarios (deck 05, p. 5–9)
- Object: US-01 to US-09
- Participants: Samuel Erdö
- Findings: cases the acceptance criteria do not contain · customer report with an empty name (`EmptyCustomerName` in the architecture, no criterion in US-08; REQ-07 now mapped to US-08) · amount `-0.00` · system culture de-DE for amounts and tr-TR for customer names · `FindAll()` in any order for ID assignment and reports · decision table boundaries: withdrawal to exactly 0.00 and to exactly minus the limit, limit exactly covering a negative balance, limit 0.00 with a negative balance · invalid amount on a closed or not existing account (check order) · no upper boundary for amounts: an entered amount outside the range of `decimal` is now rejected with `InvalidAmount`, an overflow of a balance is not handled ([architecture.md](architecture.md#cross-cutting-concerns)) · CLI: several spaces between arguments and lines of only spaces were not defined
- Outcome: [test-design.md](test-design.md) with 69 unit, 17 integration and 40 end-to-end tests (126); [traceability-matrix.md](traceability-matrix.md) rebuilt as one matrix per user story; 2 design changes for the CLI in [design.md](design.md#design-changes); customer names added as test subject in [test-plan.md](test-plan.md#test-case-design-techniques)

## 2026-12-08 · Implementation · US-01 to US-04

- Method: test-first implementation along the test design (deck 03, p. 7): tests written against empty `Bank` and `Cli` and run red (116 of 121 cases failing), then implemented; regression with `dotnet test`
- Object: US-01 to US-04
- Participants: Samuel Erdö
- Findings: no defects; first run after the implementation passed · no deviations from the design · E2E-04.2 and the case -10.00 of E2E-03.2 need the commands `limit` and `withdraw` for their Given part and follow with US-06 and US-07; until then AC-04.2 and the case -10.00 of AC-03.2 have no end-to-end test · UT-01.11 gets its `customer-report` case with US-08 · the usage lists only the commands implemented so far
- Outcome: 34 unit tests (98 cases), 8 integration tests, 15 of 16 planned end-to-end tests, all passed; line and branch coverage of `BankSystem` and `BankSystem.Cli` 100 % (99 lines, 52 branches), by the unit tests alone and by all tests

## 2026-12-08 · Implementation · Continuous integration

- Method: test automation (deck 03, p. 14)
- Object: all tests, coverage threshold of the unit tests
- Participants: Samuel Erdö
- Findings: the threshold of coverlet applies to each module, so `BankSystem` and `BankSystem.Cli` must each reach 100 % · checked with a run of only the integration tests, which fails as expected
- Outcome: workflow `.github/workflows/test.yml` runs all tests and fails below 100 % line coverage of the unit tests

## 2026-12-08 · Implementation · US-05 to US-07

- Method: test-first implementation along the test design (deck 03, p. 7): tests written against stubs of `Deposit`, `Withdraw` and `SetOverdraftLimit` and run red (148 of 148 new cases failing), then implemented; regression with `dotnet test`
- Object: US-05 to US-07, with E2E-04.2 and the case -10.00 of E2E-03.2
- Participants: Samuel Erdö
- Findings: no defects; first run after the implementation passed · no deviations from the design · UT-01.12 changed: the expected usage lists `deposit`, `withdraw` and `limit`, so its 8 cases were red until the CLI was extended · the usage still lacks `customer-report` and `bank-report`, which follow with US-08 and US-09
- Outcome: 60 unit tests (220 cases), 14 integration tests, 33 end-to-end tests (35 cases), all passed; line and branch coverage of `BankSystem` and `BankSystem.Cli` 100 % (134 lines, 64 branches), by the unit tests alone and by all tests; all planned end-to-end tests of US-01 to US-07 run, so every acceptance criterion of US-03 and US-04 now has an end-to-end test

## 2026-12-08 · Implementation · US-08 and US-09

- Method: test-first implementation along the test design (deck 03, p. 7): tests written against stubs of `GetCustomerReport` and `GetBankReport` and run red (30 of 30 new cases failing), then implemented; regression with `dotnet test`
- Object: US-08 and US-09, with the `customer-report` cases of UT-01.11
- Participants: Samuel Erdö
- Findings: no defects; first run after the implementation passed · one deviation: `FormatReport` returns the report lines instead of one string, entered in [design.md](design.md#design-changes) · UT-01.12 changed: the expected usage lists `customer-report` and `bank-report`, so its 8 cases were red until the CLI was extended; its case `bank-report x` now checks the number of arguments instead of an unknown command · UT-01.11 got the cases `customer-report` with and without spaces
- Outcome: 69 unit tests (240 cases), 17 integration tests (17 cases), 40 end-to-end tests (42 cases), all passed; all 126 tests of [test-design.md](test-design.md#planned-tests) exist; line and branch coverage of `BankSystem` and `BankSystem.Cli` 100 % (153 lines, 70 branches), by the unit tests alone and by all tests; every acceptance criterion is now shown by a passing end-to-end test

## 2026-12-08 · Implementation · Difficulties and learnings

- Difficulties: Cutting the implementation by user story left US-03 and US-04 without two end-to-end tests until the package with limit and withdraw.
- Learnings: In the first package five repository test cases were never seen failing because the class existed before its tests; from the second package on every new test was run red before the implementation.

## 2026-12-12 · QA · Static code analysis

- Method: static code analysis with the .NET code quality analyzers, rule set `latest-recommended` (`AnalysisLevel` in both project files): potential bugs and coding standards without running the code (deck 03, p. 41; deck 04, p. 36–37)
- Object: `BankSystem` and `BankSystem.Cli`, 10 source files
- Participants: Samuel Erdö
- Findings: 0 warnings before and after enabling the rule set, so nothing fixed and no rule switched off; the code already passes culture and string comparison explicitly (CA1305, CA1310) · as a check that the analyzers run, one build with all rules (`latest-all`) gave 12 warnings, not adopted: CA1062 null checks of public parameters 8 (nullable reference types already exclude null), CA1032 standard exception constructors 3 (a `BankException` always needs an `ErrorCode`), CA1515 make `Cli` internal 1 (the tests call it)
- Outcome: `dotnet build -warnaserror` with 0 warnings; the CI step "Build without warnings" fails the run on any warning; all tests pass, coverage unchanged at 100 %

## 2026-12-12 · QA · Traceability check

- Method: completeness check of the traceability matrix (deck 05, p. 16) against the exercise: every requirement, feature, design element and commit linked to tests, all code linked to a requirement
- Object: [requirements.md](requirements.md), [user-stories.md](user-stories.md), [architecture.md](architecture.md), [test-design.md](test-design.md), [traceability-matrix.md](traceability-matrix.md), `src/`, `tests/`
- Participants: Samuel Erdö
- Findings: 0 gaps · REQ-01 to REQ-37, AC-01.1 to AC-09.3 (40) and DES-01 to DES-05 each have at least one x, every requirement is mapped to a user story · all 126 test columns have an x and a pull request number · the 126 test IDs of the test design and the 126 test methods match one to one, each in the folder of its level, and the covered items of each test are the same in test design and matrix · source files: `Cli` DES-01, `IBank` and the model types `Account`, `Report`, `ErrorCode`, `BankException` DES-02, `Bank` DES-03, `IAccountRepository` DES-04, `InMemoryAccountRepository` DES-05, `Program` REQ-37 · one open point kept as an assumption (Q-24)
- Outcome: matrix unchanged; Q-24 recorded as assumption in [open-questions.md](open-questions.md) and [architecture.md](architecture.md#cross-cutting-concerns)

## 2026-12-12 · QA · KPIs

| KPI | Value | How counted |
| --- | ----- | ----------- |
| Final requirements | 37 | REQ-01 to REQ-37 in [requirements.md](requirements.md) |
| User stories | 9 | US-01 to US-09 in [user-stories.md](user-stories.md) |
| Unit tests | 69 | test methods in `tests/BankSystem.Tests/Unit`: distinct method names from `dotnet test --list-tests` (240 test cases) |
| End-to-end tests | 40 | test methods in `tests/BankSystem.Tests/EndToEnd`, counted the same way (42 test cases) |
| Code coverage, all tests | 100 % lines (153 of 153) | coverage table of `dotnet test`, `coverage.cobertura.xml` |

Also: 17 integration tests (17 test cases); branch coverage with all tests 100 % (70 of 70); unit tests alone also reach 100 % line and branch coverage.

## 2026-12-12 · QA · Difficulties and learnings

- Difficulties: `dotnet test` reports test cases (299), the KPI asks for test methods (126), so the methods had to be counted by name.
- Learnings: Test IDs in the method names let the traceability check run against code and documents without a tool.
