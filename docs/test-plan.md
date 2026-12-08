# Test Plan

## Scope and objectives

Tested are the business logic `BankSystem` (DES-02 to DES-05) and the CLI `BankSystem.Cli` (DES-01) against REQ-01 to REQ-37; the non-requirements in [requirements.md](requirements.md) are not tested. Objectives: every acceptance criterion is shown by a passing end-to-end test, and unit tests cover all code. As agreed with the product owner, this plan is a short test strategy; the test cases follow in test-design.md.

## Test levels

Levels from deck 03, p. 2. End-to-end tests take the place of system and acceptance tests: they run the whole program and check the acceptance criteria.

| Level | Object | Test doubles | Derived from |
| ----- | ------ | ------------ | ------------ |
| Unit | DES-03 `Bank` | Mock of DES-04 | DES-02 operations and error codes in [architecture.md](architecture.md), with the techniques below |
| Unit | DES-01 CLI | Mock of DES-02 | DES-01 in [architecture.md](architecture.md) and the command syntax in design.md |
| Unit | DES-05 `InMemoryAccountRepository` | None | DES-04 operations, model of containers |
| Integration | DES-03 with DES-05 | None | DES-04 calls per DES-02 operation: one successful and one rejected run each, state checked through `FindAll()` of DES-05 |
| End-to-end | DES-01 with DES-03 and DES-05 in the test process | None; command script through `TextReader`, output read from `TextWriter` | Acceptance criteria in [user-stories.md](user-stories.md), one test per criterion |

A parameterized test counts as one test. With one end-to-end test per acceptance criterion there are 40 end-to-end tests.

## Test case design techniques

Techniques from deck 03, p. 3, and deck 05.

| Subject | Technique | Slide |
| ------- | --------- | ----- |
| Amounts: initial balance, deposit, withdrawal, overdraft limit (REQ-03, REQ-13, REQ-15, REQ-18, REQ-30) | Equivalence classes and boundary values (below, at and above each boundary), special value 0.00 | deck 05, p. 18 |
| Account ID (REQ-04 to REQ-06) | Special values: 00000000, 00000001, 99999999, 7 and 9 digits, non-digits, ID that does not exist | deck 05, p. 18 |
| Customer names (REQ-07, REQ-08, REQ-10) | Equivalence classes and special values, including the system culture | deck 05, p. 18 |
| Withdrawal and overdraft limit (REQ-16, REQ-19) | Decision table (conditions: balance, amount, limit; actions: execute, reject), then boundary values per variant | deck 05, p. 19–23 |
| Account lifecycle: not existing, open, closed (REQ-20 to REQ-22) | State diagram, state transition tree, expectation matrix including forbidden transitions such as a deposit on a closed account | deck 05, p. 10–15 |
| Account storage DES-05 (REQ-36) | Model of containers: new is empty, added is found, update replaces, unknown ID returns nothing | deck 05, p. 17 |
| Reports (REQ-23 to REQ-29) | Equivalence classes: customer with 0, 1 and several open accounts, closed accounts, negative balances; total | deck 05, p. 18 |
| End-to-end runs (all acceptance criteria) | Use case with main and alternative scenarios, each branch at least once | deck 05, p. 5–9 |

## Priorities

Following deck 03, p. 18, tests are designed and run in the priority order of [requirements.md](requirements.md): money movements and account operations (high) before reports (medium, Q-12).

## Environment and tools

.NET 10 with xUnit, NSubstitute for mocks and coverlet for coverage (decision record *Platform* in [architecture.md](architecture.md)); all tests are automated and run with `dotnet test` locally and by GitHub Actions on each pull request and on `main`, which serves as regression test (deck 03, p. 2). The unit test run there fails below 100 % line coverage.

## Entry and exit criteria

Criteria from deck 03, p. 9.

Entry, per user story: its design in design.md and its test design in test-design.md exist.

Exit:

- All tests pass.
- Every acceptance criterion is shown by at least one passing end-to-end test.
- Unit tests alone reach 100 % line coverage of `BankSystem` and `BankSystem.Cli`. Only the program entry is excluded with `[ExcludeFromCodeCoverage]`, since it only connects DES-01, DES-03 and DES-05. Branch coverage is measured and reported. The KPI code coverage is measured over all tests.
- The [traceability matrix](traceability-matrix.md) is complete.

## Defects

A failing test is a defect and is fixed in the same pull request; notable defects are recorded in the [SQE log](sqe-log.md).
