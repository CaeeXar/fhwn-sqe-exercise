# Design

## Class diagram

![Classes and interfaces](https://www.plantuml.com/plantuml/proxy?cache=no&src=https://raw.githubusercontent.com/CaeeXar/fhwn-sqe-exercise/main/docs/diagrams/classes.puml)

Source: [diagrams/classes.puml](diagrams/classes.puml)

Only the elements of [architecture.md](architecture.md); no new design elements. `Program` is the program entry: it creates DES-05 and DES-03 and calls `Run` with the console. DES-01 formats accounts, reports and amounts (REQ-32).

## Account states

![States of one account](https://www.plantuml.com/plantuml/proxy?cache=no&src=https://raw.githubusercontent.com/CaeeXar/fhwn-sqe-exercise/main/docs/diagrams/account-states.puml)

Source: [diagrams/account-states.puml](diagrams/account-states.puml)

State diagram of one account ID (deck 05, p. 10–11): each transition is a DES-02 operation as `event [condition] / action`. A rejected operation keeps the state and changes no data (REQ-35). Not shown: `InvalidAccountId` and `InvalidAmount`, which depend only on the entered text and reject in every state.

## Commands

- One command per line: the command word, only in lower case, then the arguments separated by one or more spaces. A command word in other case, such as `OPEN`, is an unknown command. The CLI trims each argument.
- The customer name is always the last argument and is the rest of the line, trimmed, so it may contain spaces. A name of only spaces reaches DES-02 as "" and is rejected with `EmptyCustomerName`. A missing customer name is passed as "" in the same way.
- Before reading each line, the CLI writes `> ` without a line break. Empty lines and lines of only spaces are ignored.
- `exit` or the end of the input ends the session.
- An unknown command or a wrong number of arguments prints `Error: Unknown command or wrong number of arguments.` and the usage, and calls no DES-02 operation.

| Command         | Syntax                                           | Calls                                       | Output                 |
| --------------- | ------------------------------------------------ | ------------------------------------------- | ---------------------- |
| open            | `open <customer name>`                           | `OpenAccount(customerName)`                 | account line           |
| open-balance    | `open-balance <initial balance> <customer name>` | `OpenAccount(customerName, initialBalance)` | account line           |
| show            | `show <account id>`                              | `GetAccount(accountId)`                     | account line           |
| close           | `close <account id>`                             | `CloseAccount(accountId)`                   | account line           |
| deposit         | `deposit <account id> <amount>`                  | `Deposit(accountId, amount)`                | account line           |
| withdraw        | `withdraw <account id> <amount>`                 | `Withdraw(accountId, amount)`               | account line           |
| limit           | `limit <account id> <overdraft limit>`           | `SetOverdraftLimit(accountId, limit)`       | account line           |
| customer-report | `customer-report <customer name>`                | `GetCustomerReport(customerName)`           | report                 |
| bank-report     | `bank-report`                                    | `GetBankReport()`                           | report                 |
| exit            | `exit`                                           | none                                        | none; ends the session |

| Output       | Format                                                                                                          |
| ------------ | --------------------------------------------------------------------------------------------------------------- |
| account line | `<account id> \| <customer name> \| balance <balance> \| overdraft limit <overdraft limit> \| <open or closed>` |
| report       | one line `<account id> \| <customer name> \| <balance>` per account, then `Total: <total>`                      |
| error        | `Error: <message>`, with the message of the `BankException`                                                     |
| amounts      | two decimal places and "." (REQ-32)                                                                             |

Usage:

```
Usage:
  open <customer name>
  open-balance <initial balance> <customer name>
  show <account id>
  close <account id>
  deposit <account id> <amount>
  withdraw <account id> <amount>
  limit <account id> <overdraft limit>
  customer-report <customer name>
  bank-report
  exit
```

Example session:

```
> open Anna Berger
00000001 | Anna Berger | balance 0.00 | overdraft limit 0.00 | open
> open-balance 30.00 anna berger
00000002 | Anna Berger | balance 30.00 | overdraft limit 0.00 | open
> withdraw 00000002 50.00
Error: Withdrawal exceeds the overdraft limit of account 00000002: balance 30.00, overdraft limit 0.00.
> customer-report Anna Berger
00000001 | Anna Berger | 0.00
00000002 | Anna Berger | 30.00
Total: 30.00
> exit
```

Messages written by DES-03; `{id}` is the account ID, `{name}` the trimmed entered customer name, amounts as above.

| `ErrorCode`              | Message                                                                                                       |
| ------------------------ | ------------------------------------------------------------------------------------------------------------- |
| `EmptyCustomerName`      | Customer name must not be empty.                                                                              |
| `InvalidAccountId`       | Account ID must be 8 digits and not 00000000.                                                                 |
| `AccountNotFound`        | Account {id} does not exist.                                                                                  |
| `InvalidAmount`          | Amount must be a number with "." and at most two decimals.                                                    |
| `NegativeAmount`         | Amount must not be negative.                                                                                  |
| `AmountNotPositive`      | Amount must be greater than 0.00.                                                                             |
| `AccountClosed`          | Account {id} is closed.                                                                                       |
| `BalanceNotZero`         | Account {id} cannot be closed with balance {balance}.                                                         |
| `OverdraftLimitExceeded` | Withdrawal exceeds the overdraft limit of account {id}: balance {balance}, overdraft limit {overdraft limit}. |
| `LimitBelowBalance`      | Overdraft limit {limit} does not cover balance {balance} of account {id}.                                     |
| `UnknownCustomer`        | No account was opened for customer {name}.                                                                    |

## User stories

All stories run through DES-01, DES-02 and DES-03; DES-05 implements the DES-04 calls at runtime.

| User story | Design elements                                                                        | Notes                                                                                                                            |
| ---------- | -------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------- |
| US-01      | `open` · `OpenAccount(customerName)` · DES-04 `FindAll`, `Add`                         | Next ID from all accounts, closed ones included (REQ-04); takes over the customer name of an existing customer (REQ-09, REQ-10). |
| US-02      | `open-balance` · `OpenAccount(customerName, initialBalance)` · DES-04 `FindAll`, `Add` | Amount before the name, so names with spaces stay unambiguous.                                                                   |
| US-03      | `close` · `CloseAccount` · DES-04 `FindById`, `Update`                                 | Transition open → closed.                                                                                                        |
| US-04      | `show` · `GetAccount` · DES-04 `FindById`                                              | Closed accounts are shown too.                                                                                                   |
| US-05      | `deposit` · `Deposit` · DES-04 `FindById`, `Update`                                    |                                                                                                                                  |
| US-06      | `withdraw` · `Withdraw` · DES-04 `FindById`, `Update`                                  | Sequence diagram in [architecture.md](architecture.md#scenario).                                                                 |
| US-07      | `limit` · `SetOverdraftLimit` · DES-04 `FindById`, `Update`                            |                                                                                                                                  |
| US-08      | `customer-report` · `GetCustomerReport` · DES-04 `FindAll`                             | Report format as for US-09.                                                                                                      |
| US-09      | `bank-report` · `GetBankReport` · DES-04 `FindAll`                                     |                                                                                                                                  |

`exit`, the prompt and the usage belong to no user story; they implement the interactive session (REQ-37).

## Design changes

| Change                                                                                                | Reason                                                                                                                        | SQE assessment                                                                                                                                                                                                                                                                           |
| ----------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| DES-01 also ends the session on `exit`, not only at the end of the input.                             | On Windows, ending the input (Ctrl+Z) is unusual and Ctrl+C aborts the program; an explicit command ends the session cleanly. | Testability: one more input to the CLI, tested by a CLI unit test (no call to the DES-02 mock) and by end-to-end scripts ending with `exit`. Existing tests: none affected, no code yet. Traceability: DES-01, REQ-37, no new ID; [architecture.md](architecture.md#des-01-cli) updated. |
| DES-01 separates arguments by one or more spaces; the customer name is the rest of the line, trimmed. | The design did not say whether several spaces between arguments are allowed; found in test design.                            | Testability: no new control or observation point; each CLI unit test of a command with arguments also enters it with several spaces (K9 in [test-design.md](test-design.md#cli-deck-05-p-18)). Existing tests: none affected, no code yet. Traceability: DES-01, REQ-37, no new ID.      |
| DES-01 ignores a line of only spaces like an empty line.                                              | The design did not say whether such a line is empty or an unknown command; found in test design.                              | Testability: one more input class for the CLI, tested by UT-01.14 (no call to the DES-02 mock). Existing tests: none affected, no code yet. Traceability: DES-01, REQ-37, no new ID.                                                                                                     |
| DES-01 `FormatReport` returns the lines of the report (`string[]`) instead of one string.             | A report has several lines; the CLI writes each line with the line break of the output, as it does for the usage.             | Testability: no new control or observation point; UT-08.6 and UT-09.3 check the lines in the CLI output. Existing tests: none affected. Traceability: DES-01, REQ-27, no new ID; [classes.puml](diagrams/classes.puml) updated.                                                         |
