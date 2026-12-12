# Architecture

## Drivers

The architecture-relevant requirements from [requirements.md](requirements.md#architecture-relevant-requirements):

| Requirement | How the architecture addresses it |
| ----------- | --------------------------------- |
| REQ-04 | DES-03 assigns the next account ID from all accounts in DES-04, closed ones included, after all checks have passed. |
| REQ-31 | Amounts are `decimal` in DES-02 to DES-05 (decision record *Amounts*). |
| REQ-34 | Every rejection reaches DES-01 as a `BankException` with an error code (decision record *Rejections*). |
| REQ-35 | DES-03 completes all checks before its single write to DES-04; accounts are immutable (decision records *Rejections*, *Stored data*). |
| REQ-36 | DES-03 accesses data only through DES-04, implemented by DES-05 and by a mock in tests (decision record *Modules*). |
| REQ-37 | DES-01 uses the business logic only through DES-02 (decision record *Modules*). |

## Modules

![Modules and interfaces](https://www.plantuml.com/plantuml/proxy?cache=no&src=https://raw.githubusercontent.com/CaeeXar/fhwn-sqe-exercise/main/docs/diagrams/components.puml)

Source: [diagrams/components.puml](diagrams/components.puml)

| DES | Module | Responsibility | Requirements |
| --- | ------ | -------------- | ------------ |
| DES-01 | CLI | Reads commands from the input, calls DES-02, writes results and error messages to the output; formats amounts. | REQ-11, REQ-23, REQ-24, REQ-27, REQ-32, REQ-33, REQ-34, REQ-37 |
| DES-02 | `IBank` | Interface with one operation per user story; takes entered text, returns accounts and reports, reports rejections. | REQ-01 to REQ-30, REQ-34 |
| DES-03 | `Bank` | Business logic: implements DES-02, checks all input and rules, assigns account IDs, changes accounts through DES-04. | REQ-01 to REQ-31, REQ-33, REQ-34, REQ-35 |
| DES-04 | `IAccountRepository` | Database interface: finds, adds and updates accounts. | REQ-04, REQ-31, REQ-36 |
| DES-05 | `InMemoryAccountRepository` | Implements DES-04 in memory until the program exits. | REQ-36 |

Projects: `BankSystem` (DES-02 to DES-05), `BankSystem.Cli` (DES-01, and the program entry that connects DES-01, DES-03 and DES-05), `BankSystem.Tests` (folders `Unit`, `Integration`, `EndToEnd`). `BankSystem` has the folders `Model` (data types of DES-02), `Logic` (DES-02, DES-03) and `Data` (DES-04, DES-05).

## Interfaces

### Data

| Type | Fields |
| ---- | ------ |
| `Account` | Positional record `Account(string Id, string CustomerName, decimal Balance, decimal OverdraftLimit, bool IsClosed)`: `Id` 8 digits, `CustomerName` as first entered, trimmed, `OverdraftLimit` 0.00 if none. Immutable, compared by value. |
| `Report` | `Accounts` (`IReadOnlyList<Account>`, open accounts only, sorted by `Id` ascending), `Total` (decimal, sum of the listed balances). |
| `ErrorCode` | Enum with the values listed under DES-02. |
| `BankException` | Derives from `Exception`. `Code` (`ErrorCode`), `Message` (English text for the CLI). Thrown for every rejection. |

### DES-02 `IBank`

Account IDs and amounts are passed as entered text. Checks run in this order and the first failing one is reported: customer name, account ID format, account exists, account open, amount format, amount value, rule of the operation.

DES-04 calls are those of a successful operation, in order. A rejected operation makes no call after the failing check and never calls `Add` or `Update`.

| Operation | Result | Rejected with (in check order) | DES-04 calls |
| --------- | ------ | ------------------------------ | ------------ |
| `Account OpenAccount(string customerName)` | New open account, balance 0.00, overdraft limit 0.00 | `EmptyCustomerName` | `FindAll`, `Add` |
| `Account OpenAccount(string customerName, string initialBalance)` | New open account with the initial balance | `EmptyCustomerName`, `InvalidAmount`, `NegativeAmount` | `FindAll`, `Add` |
| `Account GetAccount(string accountId)` | The account, open or closed | `InvalidAccountId`, `AccountNotFound` | `FindById` |
| `Account CloseAccount(string accountId)` | The closed account | `InvalidAccountId`, `AccountNotFound`, `AccountClosed`, `BalanceNotZero` | `FindById`, `Update` |
| `Account Deposit(string accountId, string amount)` | The account with the new balance | `InvalidAccountId`, `AccountNotFound`, `AccountClosed`, `InvalidAmount`, `AmountNotPositive` | `FindById`, `Update` |
| `Account Withdraw(string accountId, string amount)` | The account with the new balance | `InvalidAccountId`, `AccountNotFound`, `AccountClosed`, `InvalidAmount`, `AmountNotPositive`, `OverdraftLimitExceeded` | `FindById`, `Update` |
| `Account SetOverdraftLimit(string accountId, string limit)` | The account with the new overdraft limit | `InvalidAccountId`, `AccountNotFound`, `AccountClosed`, `InvalidAmount`, `NegativeAmount`, `LimitBelowBalance` | `FindById`, `Update` |
| `Report GetCustomerReport(string customerName)` | Report of the customer's open accounts | `EmptyCustomerName`, `UnknownCustomer` | `FindAll` |
| `Report GetBankReport()` | Report of all open accounts | none | `FindAll` |

| `ErrorCode` | Rejected when | Requirements |
| ----------- | ------------- | ------------ |
| `EmptyCustomerName` | the customer name is empty after trimming | REQ-07 |
| `InvalidAccountId` | the account ID does not match `[0-9]{8}` in full (exactly 8 ASCII digits, nothing else) or is 00000000 | REQ-05 |
| `AccountNotFound` | no account has this ID | REQ-06 |
| `InvalidAmount` | the amount does not match `-?[0-9]+(\.[0-9]{1,2})?` in full (optional "-", ASCII digits, optionally "." and one or two digits; no "+", spaces or thousands separators) | REQ-30 |
| `NegativeAmount` | an initial balance or overdraft limit is below 0.00 | REQ-03, REQ-18 |
| `AmountNotPositive` | a deposit or withdrawal is 0.00 or less | REQ-13, REQ-15 |
| `AccountClosed` | a deposit, withdrawal, overdraft limit or closing is requested for a closed account | REQ-22 |
| `BalanceNotZero` | an account to be closed has a balance other than 0.00 | REQ-21 |
| `OverdraftLimitExceeded` | the balance after the withdrawal would be below minus the overdraft limit | REQ-16 |
| `LimitBelowBalance` | the current balance is below minus the new overdraft limit | REQ-19 |
| `UnknownCustomer` | no account was ever opened under this customer name | REQ-25 |

### DES-04 `IAccountRepository`

| Operation | Result |
| --------- | ------ |
| `Account? FindById(string accountId)` | The account with this ID, or null |
| `IReadOnlyList<Account> FindAll()` | All accounts, open and closed, in any order |
| `void Add(Account account)` | Stores a new account |
| `void Update(Account account)` | Replaces the stored account with the same ID |

DES-03 calls `Add` only with an unused ID and `Update` only with an existing one, so the interface defines no rejections.

### DES-01 CLI

`Run(IBank bank, TextReader input, TextWriter output)` reads commands until the command `exit` or the end of the input. It trims each argument before passing it to DES-02. For an unknown command or a wrong number of arguments it prints the usage as error message, without an `ErrorCode`, and calls no DES-02 operation. The command syntax is in [design.md](design.md#commands).

## Scenario

![Withdraw money](https://www.plantuml.com/plantuml/proxy?cache=no&src=https://raw.githubusercontent.com/CaeeXar/fhwn-sqe-exercise/main/docs/diagrams/sequence-withdraw.puml)

Source: [diagrams/sequence-withdraw.puml](diagrams/sequence-withdraw.puml)

A withdrawal within the overdraft limit ends in one `Update`; a rejected one ends in a `BankException` before any write, so the account stays as it was.

## Cross-cutting concerns

| Concern | Solution |
| ------- | -------- |
| Validation | DES-03 checks all input text and rules in the order given under DES-02, before any write. DES-01 only splits a command into its arguments and trims each of them. |
| Error handling | Each rejection is a `BankException` with code and English message (REQ-33, REQ-34). DES-03 writes the message text; DES-01 prints the message and continues the session. A rejected operation writes nothing (REQ-35). |
| Amounts | `decimal` in all modules (REQ-31). DES-03 parses entered amounts, DES-01 formats them with two decimal places and "." (REQ-32), both independent of the system's culture. DES-03 formats amounts in message texts the same way. An entered amount outside the range of `decimal` is rejected with `InvalidAmount`; an overflow of a balance is not handled, since no requirement needs such amounts. |
| Data access | Only DES-03 uses DES-04. Since `Account` is immutable, a change exists only after `Add` or `Update` (REQ-35, REQ-36). |
| Account ID | DES-03 assigns the highest ID in `FindAll()` plus one, as 8 digits, 00000001 in an empty bank. Accounts are never removed, so IDs are not reused (REQ-04). The ID range ends at 99999999; behaviour beyond it is not required (assumption, Q-24). |
| Customers | Not stored separately. A customer is all accounts whose customer names are equal after trimming, ignoring case independent of the system's culture (ordinal comparison). A new account takes the customer name of the customer's existing account (REQ-08 to REQ-10). |

## Testability

Unit tests run DES-03 against a mock of DES-04 and DES-01 against a mock of DES-02. Integration tests run DES-03 with DES-05. End-to-end tests run DES-01 with DES-03 and DES-05 in the test process, driven by a command script.

| Point | Kind | Used by |
| ----- | ---- | ------- |
| Parameters of the DES-02 operations | control | unit, integration |
| Results of DES-02 and `BankException.Code` | observation | unit, integration |
| Return values of the DES-04 mock (`FindById`, `FindAll`): the state before the operation | control | unit |
| Calls received by the DES-04 mock (`Add`, `Update`, none on rejection) | observation | unit |
| `FindAll()` of DES-05 after the operation | observation | integration |
| Return values and exceptions of the DES-02 mock | control | unit (CLI) |
| Calls received by the DES-02 mock | observation | unit (CLI) |
| CLI input (`TextReader`): command script | control | unit, end-to-end |
| CLI output (`TextWriter`): printed results and error messages | observation | unit, end-to-end |

## Decision records

| Decision | Reversible | Reason | Requirements |
| -------- | ---------- | ------ | ------------ |
| **Platform:** C# on .NET 10, tests with xUnit, mocks with NSubstitute, coverage with coverlet. | Language: hard. Test tools: easy. | .NET 8 and 9 are out of support since 2026-11-10, .NET 10 is supported until November 2028. xUnit counts a parameterized test as one test method, as the KPI does. NSubstitute checks that no write happens on rejection. coverlet is part of the xUnit project template. | REQ-35, REQ-36 |
| **Modules:** CLI, business logic and database interface in one process, separated by the interfaces `IBank` and `IAccountRepository`. | hard | The two seams that REQ-36 and REQ-37 require, each with two implementations (production and mock), so every module can be unit-tested on its own. | REQ-36, REQ-37 |
| **Input text:** `IBank` takes account IDs and amounts as entered text; the business logic checks their format. | medium | All rejection rules sit in one module and can be unit-tested without the CLI. | REQ-05, REQ-30 |
| **Stored data:** only accounts are stored, as immutable records; customers are derived from the customer name. | hard | The name identifies the customer (Q-01) and there is no customer without an account. Immutable accounts make every change visible as a call to `Add` or `Update`. | REQ-08 to REQ-10, REQ-35, REQ-36 |
| **Amounts:** `decimal`. | hard | Exact for decimal amounts (0.10 + 0.20 = 0.30); the alternative of whole cents needs conversions at every boundary. | REQ-31 |
| **Rejections:** check first, then at most one write; a rejection is a `BankException` with an `ErrorCode`. | medium | Tests assert the code, not the text. Without persistence and concurrency no transactions are needed. | REQ-34, REQ-35 |
