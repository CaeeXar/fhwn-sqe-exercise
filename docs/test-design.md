# Test Design

Techniques from [test-plan.md](test-plan.md#test-case-design-techniques). Each model row has an ID; the planned tests name the rows they are derived from.

## Models

### Amounts (deck 05, p. 18)

Format classes for every entered amount, by the pattern `-?[0-9]+(\.[0-9]{1,2})?` in [architecture.md](architecture.md#des-02-ibank) (REQ-30):

| ID | Class | Examples | Result |
| -- | ----- | -------- | ------ |
| F1 | digits only | `10`, `007.50` with leading zeros, `79228162514264337593543950335` (largest `decimal`) | valid |
| F2 | one decimal | `10.5` | valid |
| F3 | two decimals | `10.50` | valid |
| F4 | leading "-" | `-5.00` | valid format; the value classes decide |
| F5 | three decimals | `10.555` | `InvalidAmount` |
| F6 | "," | `10,50`, `1,000.00` | `InvalidAmount` |
| F7 | no number | `ten`, `""` | `InvalidAmount` |
| F8 | other characters or incomplete | `+10.00`, `" 10.00"`, `1 000`, `10.`, `.50` | `InvalidAmount` |
| F9 | non-ASCII digits | `１０.５０` (full-width) | `InvalidAmount` |
| F10 | outside the range of `decimal` | `79228162514264337593543950336`, `-79228162514264337593543950336` | `InvalidAmount` |

Value classes per operation; boundary 0.00 with one value below, at and above it, 0.00 as special value:

| ID | Operation | Class | Values | Result |
| -- | --------- | ----- | ------ | ------ |
| V1 | Initial balance (REQ-03) | below 0.00 | -0.01, -100.00 | `NegativeAmount` |
| V2 | Initial balance | 0.00 or more | 0.00, -0.00, 0.01, 150.75 | account opened with this balance |
| V3 | Deposit (REQ-13) | 0.00 or less | 0.00, -0.00, -0.01, -5.00 | `AmountNotPositive` |
| V4 | Deposit | above 0.00 | 0.01, 50.25; 0.20 onto 0.10 (REQ-31); onto balance -120.00 | balance + amount |
| V5 | Withdrawal (REQ-15) | 0.00 or less | as V3 | `AmountNotPositive` |
| V6 | Withdrawal | above 0.00 | 0.01 and the values of the decision table | rules W2 to W5 |
| V7 | Overdraft limit (REQ-18) | below 0.00 | -0.01, -500.00 | `NegativeAmount` |
| V8 | Overdraft limit | 0.00 or more | 0.00, -0.00, 0.01 and the values of the decision table | rules L2, L3 |

Amounts have no upper boundary other than the range of `decimal` (F10); an overflow of a balance is not handled ([architecture.md](architecture.md#cross-cutting-concerns)).

Special values of parsing and display (cross-cutting concerns in [architecture.md](architecture.md#cross-cutting-concerns)):

| ID | Case | Value | Result |
| -- | ---- | ----- | ------ |
| P1 | amount entered under culture de-DE ("," as decimal separator) | `10.50` | 10.50, not 1050 |
| P2 | amount displayed under culture de-DE | 1250.5 | `1250.50` |
| P3 | amount entered as `-0.00`, then displayed | -0.00 | `0.00` |

### Account ID (deck 05, p. 18)

Special values of an entered account ID (REQ-05, REQ-06):

| ID | Case | Value | Result |
| -- | ---- | ----- | ------ |
| S1 | lowest valid, existing | `00000001` | accepted |
| S2 | highest valid, not existing | `99999999` | `AccountNotFound` |
| S3 | all zeros | `00000000` | `InvalidAccountId` |
| S4 | 7 digits | `1234567` | `InvalidAccountId` |
| S5 | 9 digits | `123456789` | `InvalidAccountId` |
| S6 | other characters or empty | `1234567a`, `-1234567`, `" 1234567"`, `""` | `InvalidAccountId` |
| S7 | non-ASCII digits | `１２３４５６７８` (full-width) | `InvalidAccountId` |
| S8 | valid, not existing | `00000002` | `AccountNotFound` |

Special values of an assigned account ID (REQ-04):

| ID | Accounts in `FindAll()` | Next ID |
| -- | ----------------------- | ------- |
| A1 | none | 00000001 |
| A2 | 00000001 open, 00000002 closed | 00000003 |
| A3 | 00000003, 00000001, 00000002 in this order | 00000004 |
| A4 | 00000001 to 00000009 | 00000010 |

The ID after 99999999 is open (Q-24) and not tested.

### Customer name (deck 05, p. 18)

Equivalence classes of an entered customer name when opening an account (REQ-07 to REQ-10):

| ID | Class | Entered | Result |
| -- | ----- | ------- | ------ |
| N1 | empty | `""` | `EmptyCustomerName` |
| N2 | only spaces | `"   "` | `EmptyCustomerName` |
| N3 | new name with spaces around | `"  Anna Berger  "` | new customer "Anna Berger" |
| N4 | existing customer with an open account, other case | `ANNA BERGER` | customer name "Anna Berger" |
| N5 | existing customer with only a closed account, other case | `anna berger` | customer name "Anna Berger" |
| N6 | other name | `Ben Huber` next to "Anna Berger" | customer name "Ben Huber" |
| N7 | other case under culture tr-TR, letter i | `IDA BERGER` next to "Ida Berger" | customer name "Ida Berger" |

### Withdrawal: decision table (deck 05, p. 19–23)

Conditions and actions of `Withdraw` for an open account with a valid amount (REQ-15, REQ-16); "–" is don't care (deck 05, p. 21):

| Rule | Amount above 0.00 | Overdraft limit | Balance − amount | Execute | Reject with |
| ---- | ----------------- | --------------- | ---------------- | ------- | ----------- |
| W1 | no | – | – | no | `AmountNotPositive` |
| W2 | yes | 0.00 | 0.00 or more | yes | – |
| W3 | yes | 0.00 | below 0.00 | no | `OverdraftLimitExceeded` |
| W4 | yes | above 0.00 | −limit or more | yes | – |
| W5 | yes | above 0.00 | below −limit | no | `OverdraftLimitExceeded` |

Boundary values per rule (deck 05, p. 23):

| Rule | Balance | Limit | Amount | Result | Value |
| ---- | ------- | ----- | ------ | ------ | ----- |
| W1 | 100.00 | 0.00 | 0.00 | `AmountNotPositive` | at the boundary |
| W1 | 100.00 | 0.00 | -0.01 | `AmountNotPositive` | below |
| W2 | 100.00 | 0.00 | 0.01 | 99.99 | lowest valid amount |
| W2 | 100.00 | 0.00 | 100.00 | 0.00 | balance exactly 0.00 |
| W3 | 100.00 | 0.00 | 100.01 | `OverdraftLimitExceeded` | upper outsider of W2 |
| W4 | 100.00 | 200.00 | 100.01 | -0.01 | upper outsider of W2, with limit |
| W4 | 100.00 | 200.00 | 300.00 | -200.00 | balance exactly −limit |
| W4 | -150.00 | 200.00 | 50.00 | -200.00 | starting below 0.00 |
| W5 | 100.00 | 200.00 | 300.01 | `OverdraftLimitExceeded` | upper outsider of W4 |
| W5 | -200.00 | 200.00 | 0.01 | `OverdraftLimitExceeded` | balance already at −limit |

### Overdraft limit: decision table (deck 05, p. 19–23)

Conditions and actions of `SetOverdraftLimit` for an open account with a valid amount (REQ-17 to REQ-19):

| Rule | Limit 0.00 or more | Balance −limit or more | Set limit | Reject with |
| ---- | ------------------ | ---------------------- | --------- | ----------- |
| L1 | no | – | no | `NegativeAmount` |
| L2 | yes | yes | yes, replacing the previous one | – |
| L3 | yes | no | no | `LimitBelowBalance` |

Boundary values per rule:

| Rule | Balance | Old limit | New limit | Result | Value |
| ---- | ------- | --------- | --------- | ------ | ----- |
| L1 | 100.00 | 500.00 | -0.01 | `NegativeAmount` | below 0.00 |
| L2 | 100.00 | 0.00 | 500.00 | 500.00 | first limit |
| L2 | 100.00 | 500.00 | 200.00 | 200.00 | lower limit replaces |
| L2 | 100.00 | 500.00 | 0.00 | 0.00 | special value, removes the limit |
| L2 | 100.00 | 500.00 | -0.00 | 0.00 | special value |
| L2 | 100.00 | 0.00 | 0.01 | 0.01 | above 0.00 |
| L2 | -300.00 | 500.00 | 300.00 | 300.00 | limit exactly covers the balance |
| L2 | -300.00 | 500.00 | 300.01 | 300.01 | above |
| L3 | -300.00 | 500.00 | 299.99 | `LimitBelowBalance` | below |
| L3 | -300.00 | 500.00 | 0.00 | `LimitBelowBalance` | special value 0.00 with a negative balance |

### Account lifecycle (deck 05, p. 10–15)

State transition tree of [account-states.puml](diagrams/account-states.puml), breadth first from "not existing"; a state is expanded once. A row with several events is one transition per event, tested in the user story of that event.

| ID | From | Event [condition] / action | To |
| -- | ---- | -------------------------- | -- |
| T1 | not existing | `OpenAccount(name)` / next account ID | open |
| T2 | not existing | `OpenAccount(name, initialBalance)` [initialBalance ≥ 0.00] / next account ID | open |
| T3 | not existing | `OpenAccount` [name empty] / `EmptyCustomerName` | not existing |
| T4 | not existing | `OpenAccount(name, initialBalance)` [initialBalance < 0.00] / `NegativeAmount` | not existing |
| T5 | not existing | `GetAccount`, `CloseAccount`, `Deposit`, `Withdraw`, `SetOverdraftLimit` / `AccountNotFound` | not existing |
| T6 | open | `GetAccount` / account | open |
| T7 | open | `Deposit` [amount > 0.00] / balance + amount | open |
| T8 | open | `Withdraw` [amount > 0.00, balance − amount ≥ −overdraftLimit] / balance − amount | open |
| T9 | open | `SetOverdraftLimit` [limit ≥ 0.00, balance ≥ −limit] / overdraftLimit = limit | open |
| T10 | open | `GetCustomerReport`, `GetBankReport` / listed | open |
| T11 | open | `Deposit`, `Withdraw` [amount ≤ 0.00] / `AmountNotPositive` | open |
| T12 | open | `Withdraw` [balance − amount < −overdraftLimit] / `OverdraftLimitExceeded` | open |
| T13 | open | `SetOverdraftLimit` [limit < 0.00] / `NegativeAmount` | open |
| T14 | open | `SetOverdraftLimit` [balance < −limit] / `LimitBelowBalance` | open |
| T15 | open | `CloseAccount` [balance ≠ 0.00] / `BalanceNotZero` | open |
| T16 | open | `CloseAccount` [balance = 0.00] | closed |
| T17 | closed | `GetAccount` / account | closed |
| T18 | closed | `GetCustomerReport`, `GetBankReport` / not listed | closed |
| T19 | closed | `CloseAccount`, `Deposit`, `Withdraw`, `SetOverdraftLimit` / `AccountClosed` | closed |

Expectation matrix, every operation in every state (deck 05, p. 14–15):

| Operation | not existing | open | closed |
| --------- | ------------ | ---- | ------ |
| `OpenAccount` | T1, T2, T3, T4 | X1 | X1 |
| `GetAccount` | T5 | T6 | T17 |
| `CloseAccount` | T5 | T15, T16 | T19 |
| `Deposit` | T5 | T7, T11 | T19 |
| `Withdraw` | T5 | T8, T11, T12 | T19 |
| `SetOverdraftLimit` | T5 | T9, T13, T14 | T19 |
| `GetCustomerReport` | X2 | T10 | T18 |
| `GetBankReport` | X2 | T10 | T18 |
| amount `ten` on `Deposit`, `Withdraw`, `SetOverdraftLimit` | X3 | X3 | X3 |
| account ID `1234567a` on any operation | X4 | X4 | X4 |

Cells that are not in the state diagram:

| ID | Case | Expected |
| -- | ---- | -------- |
| X1 | opening while other accounts are open or closed | new account with the next ID through `Add`; no existing account changes |
| X2 | report before any account exists | bank report empty with total 0.00; customer report `UnknownCustomer` |
| X3 | invalid amount text | check order of DES-02: `AccountNotFound` when not existing, `InvalidAmount` when open, `AccountClosed` when closed |
| X4 | invalid account ID | `InvalidAccountId` in every state, before the account is looked up |

### Account storage DES-05: model of containers (deck 05, p. 17)

States: alpha, empty after creation, holding after the first `Add`. Removing, a maximum size, sorting and duplicates do not apply: accounts are never removed, DES-04 defines no limit and no order, and DES-03 adds only unused IDs ([architecture.md](architecture.md#des-04-iaccountrepository)).

| ID | Container test consideration | Action | Expected |
| -- | ---------------------------- | ------ | -------- |
| C1 | Is a new container empty? | create | `FindAll()` empty, `FindById("00000001")` null |
| C2 | Can items be added, are they retrievable? | `Add` 1 and 3 accounts | each found by `FindById`, `FindAll()` lists exactly them |
| C3 | Does setting an item replace it? | `Update` an added account | `FindById` returns the new values, `FindAll()` has the same number |
| C4 | Is an item that was never added unavailable? | `FindById` of another ID while holding | null |

### Reports (deck 05, p. 18)

Equivalence classes of the customer report (REQ-23, REQ-25 to REQ-29):

| ID | Class | Expected |
| -- | ----- | -------- |
| R1 | several open accounts of the customer in any order, other customers' accounts between, one negative balance | listed by ID ascending, total including the negative balance |
| R2 | one open account | one line, total equals its balance |
| R3 | only closed accounts | no account, total 0.00 |
| R4 | open and closed accounts | closed ones left out |
| R5 | name in other case with spaces around | same report as for the exact name |
| R6 | no account ever opened under the name | `UnknownCustomer` |
| R7 | empty name | `EmptyCustomerName` |

Equivalence classes of the bank report (REQ-24, REQ-26 to REQ-29, REQ-31):

| ID | Class | Expected |
| -- | ----- | -------- |
| B1 | no account | no account, total 0.00 |
| B2 | several open accounts of different customers in any order, a closed one between | open ones by ID ascending, total |
| B3 | only closed accounts | no account, total 0.00 |
| B4 | balances 0.10 and 0.20 | total exactly 0.30 |
| B5 | only negative balances | negative total |

### CLI (deck 05, p. 18)

Equivalence classes of input lines for DES-01, from [architecture.md](architecture.md#des-01-cli) and the commands in [design.md](design.md#commands):

| ID | Class | Input | Expected |
| -- | ----- | ----- | -------- |
| K1 | unknown command, also a command word not in lower case | `transfer 1 2`, `OPEN Anna Berger` | usage error, no DES-02 call |
| K2 | wrong number of arguments | `show`, `show 00000001 x`, `deposit 00000001`, `open-balance`, `bank-report x`, `exit now` | usage error, no DES-02 call |
| K3 | empty line or only spaces | `""`, `"   "` | ignored |
| K4 | `exit` | `exit`, then `bank-report` | session ends, no DES-02 call |
| K5 | end of input | input ends without `exit` | session ends |
| K6 | missing customer name | `open`, `open-balance 10.00`, `customer-report` | customer name passed as `""` |
| K7 | any line | `bank-report` | `> ` written before the line is read |
| K8 | rejected operation | DES-02 mock throws `BankException` | `Error: <message>`, the next command runs |
| K9 | valid command, one per row of the command table, arguments separated by one or more spaces | e.g. `deposit 00000001 10.00`, `deposit   00000001  10.00`, `open   Anna Berger  ` | its operation called with the arguments, the customer name as the rest of the line trimmed; account line or report printed |

### End-to-end: use case (deck 05, p. 5–9)

Use case "Run a bank operation", actor bank employee.

Main scenario: 1. The bank employee enters a command. 2. The system checks customer name, account ID and amount. 3. The system checks the account state and the rule of the operation. 4. The system carries out the operation. 5. The system displays the account or the report.

Alternative scenarios: 2a. Customer name empty. 2b. Account ID invalid or not existing. 2c. Amount invalid in format or value. 3a. Account closed. 3b. Rule of the operation violated (balance not 0.00, overdraft limit, unknown customer). Each continues with: the system displays an error message and the data stays unchanged; continue with 1.

Every branch of every operation at least once, by acceptance criterion ("–": the branch does not exist for the operation):

| User story | Main | 2a | 2b | 2c | 3a | 3b |
| ---------- | ---- | -- | -- | -- | -- | -- |
| US-01 | AC-01.1 to AC-01.4 | AC-01.5 | – | – | – | – |
| US-02 | AC-02.1 | AC-02.3 | – | AC-02.2 | – | – |
| US-03 | AC-03.1 | – | AC-03.4 | – | AC-03.3 | AC-03.2 |
| US-04 | AC-04.1 to AC-04.3 | – | AC-04.4 | – | – | – |
| US-05 | AC-05.1, AC-05.2 | – | AC-05.5 | AC-05.3 | AC-05.4 | – |
| US-06 | AC-06.1, AC-06.2 | – | AC-06.6 | AC-06.4 | AC-06.5 | AC-06.3 |
| US-07 | AC-07.1, AC-07.2 | – | AC-07.6 | AC-07.4 | AC-07.5 | AC-07.3 |
| US-08 | AC-08.1 to AC-08.3 | no criterion, UT-08.5 | – | – | – | AC-08.4 |
| US-09 | AC-09.1 to AC-09.3 | – | – | – | – | – |

## Planned tests

Sums: 69 unit tests, 17 integration tests, 40 end-to-end tests, 126 in total. A parameterized test counts as one test (test-plan.md).

Unit tests of DES-03 check the result or the `ErrorCode` and the calls received by the DES-04 mock; every rejection also checks that neither `Add` nor `Update` was called. CLI unit tests check the calls received by the DES-02 mock and the output; a command with arguments is entered once with one and once with several spaces between them. Integration tests follow the DES-04 calls per DES-02 operation in [architecture.md](architecture.md#des-02-ibank): one successful and one rejected run each. End-to-end tests run the Given part of their criterion as commands, then the When part, and compare the output with [design.md](design.md#commands); a rejection is checked by its message and, where the criterion says so, by a following `show`, `open` or report.

### US-01 Open account

| ID       | Level       | Test                                                                                                                  | Covers                                                            | Derived from                           |
| -------- | ----------- | --------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------- | -------------------------------------- |
| UT-01.1  | Unit        | Opening in an empty bank: account 00000001, name trimmed, balance and overdraft limit 0.00, open; one `Add`           | AC-01.1; REQ-01, REQ-04, REQ-10; DES-02 to DES-04                 | A1, N3, T1                             |
| UT-01.2  | Unit        | Next ID is the highest ID in `FindAll()` plus one, closed accounts included, in any order                             | AC-01.2; REQ-04; DES-02 to DES-04                                 | A2, A3, A4, X1                         |
| UT-01.3  | Unit        | An existing customer's name is taken over, with an open or only a closed account; another name is kept                | AC-01.3, AC-01.4; REQ-08, REQ-09, REQ-10; DES-02 to DES-04        | N4, N5, N6                             |
| UT-01.4  | Unit        | Customer name compared independent of culture tr-TR                                                                   | REQ-08; DES-02 to DES-04                                          | N7                                     |
| UT-01.5  | Unit        | Empty name: `EmptyCustomerName`, no `Add`                                                                             | AC-01.5; REQ-07, REQ-34, REQ-35; DES-02 to DES-04                 | N1, N2, T3                             |
| UT-01.6  | Unit        | DES-05: a new repository is empty                                                                                     | REQ-36; DES-04, DES-05                                            | C1                                     |
| UT-01.7  | Unit        | DES-05: added accounts (1 and 3) are found by ID and listed by `FindAll()`                                            | REQ-36; DES-04, DES-05                                            | C2                                     |
| UT-01.8  | Unit        | DES-05: `Update` replaces the account with the same ID                                                                | REQ-36; DES-04, DES-05                                            | C3                                     |
| UT-01.9  | Unit        | DES-05: an ID that was not added returns null                                                                         | REQ-36; DES-04, DES-05                                            | C4                                     |
| UT-01.10 | Unit        | CLI: `open` passes the rest of the line, trimmed, to `OpenAccount` and prints the account line                        | AC-01.1; REQ-01, REQ-37; DES-01, DES-02                           | K9 `open`                              |
| UT-01.11 | Unit        | CLI: a missing customer name is passed as ""                                                                          | REQ-07, REQ-37; DES-01, DES-02                                    | K6                                     |
| UT-01.12 | Unit        | CLI: unknown command or wrong number of arguments prints the usage error and calls no operation                       | REQ-33, REQ-37; DES-01, DES-02                                    | K1, K2                                 |
| UT-01.13 | Unit        | CLI: `> ` is written before each line                                                                                 | REQ-37; DES-01, DES-02                                            | K7                                     |
| UT-01.14 | Unit        | CLI: empty lines and lines of only spaces are ignored                                                                 | REQ-37; DES-01, DES-02                                            | K3                                     |
| UT-01.15 | Unit        | CLI: `exit` ends the session, later lines are not run                                                                 | REQ-37; DES-01, DES-02                                            | K4                                     |
| UT-01.16 | Unit        | CLI: the end of the input ends the session                                                                            | REQ-37; DES-01, DES-02                                            | K5                                     |
| UT-01.17 | Unit        | CLI: a `BankException` prints `Error: <message>` and the session continues                                            | REQ-34, REQ-37; DES-01, DES-02                                    | K8                                     |
| IT-01.1  | Integration | Two openings, the second for the same customer in other case: 00000001 and 00000002 with the same name in `FindAll()` | AC-01.3; REQ-04, REQ-09, REQ-36; DES-02 to DES-05                 | `OpenAccount(customerName)` successful |
| IT-01.2  | Integration | Empty name: `EmptyCustomerName`, `FindAll()` empty                                                                    | AC-01.5; REQ-07, REQ-35, REQ-36; DES-02 to DES-05                 | `OpenAccount(customerName)` rejected   |
| E2E-01.1 | End-to-end  | `open` with "  Anna Berger  " in an empty bank: 00000001, Anna Berger, balance 0.00                                   | AC-01.1; REQ-01, REQ-04, REQ-10, REQ-33, REQ-37; DES-01 to DES-05 | US-01 main                             |
| E2E-01.2 | End-to-end  | Open two accounts, close 00000002, open for Ben Huber: 00000003                                                       | AC-01.2; REQ-04, REQ-33, REQ-37; DES-01 to DES-05                 | US-01 main                             |
| E2E-01.3 | End-to-end  | Open for Anna Berger, then for ANNA BERGER: 00000002 with Anna Berger                                                 | AC-01.3; REQ-08, REQ-09, REQ-10, REQ-33, REQ-37; DES-01 to DES-05 | US-01 main                             |
| E2E-01.4 | End-to-end  | Open for Anna Berger, close it, open for anna berger: 00000002 with Anna Berger                                       | AC-01.4; REQ-08, REQ-09, REQ-10, REQ-33, REQ-37; DES-01 to DES-05 | US-01 main                             |
| E2E-01.5 | End-to-end  | `open` with a name of only spaces: error; next `open` gives 00000001                                                  | AC-01.5; REQ-07, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05 | US-01 2a                               |

17 unit, 2 integration, 5 end-to-end.

### US-02 Open account with initial balance

| ID       | Level       | Test                                                                                                                                   | Covers                                                                    | Derived from                                           |
| -------- | ----------- | -------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------- | ------------------------------------------------------ |
| UT-02.1  | Unit        | Initial balance from 0.00 (0.00, -0.00 as 0.00, 0.01, 10, 10.5, 007.50, 150.75, largest `decimal`): account 00000001 with this balance | AC-02.1; REQ-02, REQ-04, REQ-30; DES-02 to DES-04                         | V2, F1, F2, F3, T2                                     |
| UT-02.2  | Unit        | Negative initial balance (-0.01, -100.00): `NegativeAmount`, no `Add`                                                                  | AC-02.2; REQ-03, REQ-34, REQ-35; DES-02 to DES-04                         | V1, F4, T4                                             |
| UT-02.3  | Unit        | Invalid amount format or outside the range of `decimal`: `InvalidAmount`, no `Add`                                                     | AC-02.2; REQ-30, REQ-34, REQ-35; DES-02 to DES-04                         | F5 to F10                                              |
| UT-02.4  | Unit        | Empty name, also with amount `ten`: `EmptyCustomerName`, no `Add`                                                                      | AC-02.3; REQ-07, REQ-34, REQ-35; DES-02 to DES-04                         | N1, N2, T3                                             |
| UT-02.5  | Unit        | Next ID and customer name assigned as for US-01                                                                                        | REQ-04, REQ-09; DES-02 to DES-04                                          | A2, N5                                                 |
| UT-02.6  | Unit        | CLI: `open-balance` passes the amount and the rest of the line as name, prints the account line                                        | AC-02.1; REQ-02, REQ-37; DES-01, DES-02                                   | K9 `open-balance`                                      |
| IT-02.1  | Integration | Initial balance 150.75: account with balance 150.75 in `FindAll()`                                                                     | AC-02.1; REQ-02, REQ-36; DES-02 to DES-05                                 | `OpenAccount(customerName, initialBalance)` successful |
| IT-02.2  | Integration | Initial balance -0.01: `NegativeAmount`, `FindAll()` empty                                                                             | AC-02.2; REQ-03, REQ-35, REQ-36; DES-02 to DES-05                         | `OpenAccount(customerName, initialBalance)` rejected   |
| E2E-02.1 | End-to-end  | `open-balance 150.75 Anna Berger`: 00000001 with balance 150.75                                                                        | AC-02.1; REQ-02, REQ-04, REQ-33, REQ-37; DES-01 to DES-05                 | US-02 main                                             |
| E2E-02.2 | End-to-end  | `open-balance` with -0.01, 10.555, 10,50, ten: an error each; next `open` gives 00000001                                               | AC-02.2; REQ-03, REQ-30, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05 | US-02 2c                                               |
| E2E-02.3 | End-to-end  | `open-balance 150.75` with a name of only spaces: error; next `open` gives 00000001                                                    | AC-02.3; REQ-07, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05         | US-02 2a                                               |

6 unit, 2 integration, 3 end-to-end.

### US-03 Close account

| ID       | Level       | Test                                                                                      | Covers                                                                    | Derived from              |
| -------- | ----------- | ----------------------------------------------------------------------------------------- | ------------------------------------------------------------------------- | ------------------------- |
| UT-03.1  | Unit        | Open account with balance 0.00: `Update` with the account closed                          | AC-03.1; REQ-20; DES-02 to DES-04                                         | S1, T16                   |
| UT-03.2  | Unit        | Balance 25.00, 0.01, -0.01 or -10.00: `BalanceNotZero`, no `Update`                       | AC-03.2; REQ-21, REQ-34, REQ-35; DES-02 to DES-04                         | T15                       |
| UT-03.3  | Unit        | Closed account: `AccountClosed`, no `Update`                                              | AC-03.3; REQ-22, REQ-34, REQ-35; DES-02 to DES-04                         | T19                       |
| UT-03.4  | Unit        | Invalid account ID: `InvalidAccountId`, no `Update`                                       | AC-03.4; REQ-05, REQ-34, REQ-35; DES-02 to DES-04                         | S3 to S7, X4              |
| UT-03.5  | Unit        | Unknown account ID: `AccountNotFound`, no `Update`                                        | AC-03.4; REQ-06, REQ-34, REQ-35; DES-02 to DES-04                         | S2, S8, T5                |
| UT-03.6  | Unit        | CLI: `close` calls `CloseAccount` and prints the account line                             | AC-03.1; REQ-20, REQ-37; DES-01, DES-02                                   | K9 `close`                |
| IT-03.1  | Integration | Close an account with balance 0.00: closed in `FindAll()`                                 | AC-03.1; REQ-20, REQ-36; DES-02 to DES-05                                 | `CloseAccount` successful |
| IT-03.2  | Integration | Close an account with balance 25.00: `BalanceNotZero`, `FindAll()` unchanged              | AC-03.2; REQ-21, REQ-35, REQ-36; DES-02 to DES-05                         | `CloseAccount` rejected   |
| E2E-03.1 | End-to-end  | Open and close 00000001: shown as closed                                                  | AC-03.1; REQ-20, REQ-33, REQ-37; DES-01 to DES-05                         | US-03 main                |
| E2E-03.2 | End-to-end  | Close 00000001 with balance 25.00 or -10.00: error; `show` gives it open with its balance | AC-03.2; REQ-21, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05         | US-03 3b                  |
| E2E-03.3 | End-to-end  | Close 00000001 twice: error; `show` gives it closed                                       | AC-03.3; REQ-22, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05         | US-03 3a                  |
| E2E-03.4 | End-to-end  | Close 1234567, 00000000, 1234567a, 00000002: an error each; 00000001 stays open           | AC-03.4; REQ-05, REQ-06, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05 | US-03 2b                  |

6 unit, 2 integration, 4 end-to-end.

### US-04 Query account information

| ID       | Level       | Test                                                                                                                                     | Covers                                                            | Derived from            |
| -------- | ----------- | ---------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------- | ----------------------- |
| UT-04.1  | Unit        | Returns the account, open or closed, without `Add` or `Update`                                                                           | AC-04.1, AC-04.2, AC-04.3; REQ-11; DES-02 to DES-04               | S1, T6, T17             |
| UT-04.2  | Unit        | Invalid account ID: `InvalidAccountId`                                                                                                   | AC-04.4; REQ-05, REQ-34; DES-02 to DES-04                         | S3 to S7, X4            |
| UT-04.3  | Unit        | Unknown account ID: `AccountNotFound`                                                                                                    | AC-04.4; REQ-06, REQ-34; DES-02 to DES-04                         | S2, S8, T5              |
| UT-04.4  | Unit        | CLI: `show` calls `GetAccount` and prints the account line (1250.5 as 1250.50, -0.00 as 0.00, balance -120.00 with limit 500.00, closed) | AC-04.1, AC-04.2, AC-04.3; REQ-11, REQ-32, REQ-33; DES-01, DES-02 | K9 `show`, P3           |
| UT-04.5  | Unit        | CLI: amounts printed with "." under culture de-DE                                                                                        | REQ-32; DES-01, DES-02                                            | P2                      |
| IT-04.1  | Integration | Query an opened account: the account as in `FindAll()`                                                                                   | AC-04.1; REQ-11, REQ-36; DES-02 to DES-05                         | `GetAccount` successful |
| IT-04.2  | Integration | Query 00000002 with only 00000001 stored: `AccountNotFound`                                                                              | AC-04.4; REQ-06, REQ-36; DES-02 to DES-05                         | `GetAccount` rejected   |
| E2E-04.1 | End-to-end  | `show` of an account with balance 1250.50: ID, name, balance, overdraft limit 0.00, open                                                 | AC-04.1; REQ-11, REQ-32, REQ-33, REQ-37; DES-01 to DES-05         | US-04 main              |
| E2E-04.2 | End-to-end  | Limit 500.00 and withdrawal 120.00, then `show`: balance -120.00, overdraft limit 500.00                                                 | AC-04.2; REQ-11, REQ-32, REQ-33, REQ-37; DES-01 to DES-05         | US-04 main              |
| E2E-04.3 | End-to-end  | `show` of a closed account: ID, name, balance 0.00, overdraft limit 0.00, closed                                                         | AC-04.3; REQ-11, REQ-33, REQ-37; DES-01 to DES-05                 | US-04 main              |
| E2E-04.4 | End-to-end  | `show` of 1234567, 00000000, 1234567a, 00000002: an error each                                                                           | AC-04.4; REQ-05, REQ-06, REQ-33, REQ-34, REQ-37; DES-01 to DES-05 | US-04 2b                |

5 unit, 2 integration, 4 end-to-end.

### US-05 Deposit money

| ID       | Level       | Test                                                                                                | Covers                                                                    | Derived from           |
| -------- | ----------- | --------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------- | ---------------------- |
| UT-05.1  | Unit        | Amount above 0.00 (0.01, 10, 10.5, 50.25; 0.20 onto 0.10 gives 0.30; onto -120.00) is added         | AC-05.1, AC-05.2; REQ-12, REQ-30, REQ-31; DES-02 to DES-04                | S1, V4, F1, F2, F3, T7 |
| UT-05.2  | Unit        | Amount 0.00, -0.00, -0.01 or -5.00: `AmountNotPositive`, no `Update`                                | AC-05.3; REQ-13, REQ-34, REQ-35; DES-02 to DES-04                         | V3, F4, T11            |
| UT-05.3  | Unit        | Invalid amount format or outside the range of `decimal`: `InvalidAmount`, no `Update`               | AC-05.3; REQ-30, REQ-34, REQ-35; DES-02 to DES-04                         | F5 to F10, X3          |
| UT-05.4  | Unit        | Amount `10.50` under culture de-DE adds 10.50                                                       | REQ-30, REQ-31; DES-02 to DES-04                                          | P1                     |
| UT-05.5  | Unit        | Closed account, also with amount `ten`: `AccountClosed`, no `Update`                                | AC-05.4; REQ-22, REQ-34, REQ-35; DES-02 to DES-04                         | T19, X3                |
| UT-05.6  | Unit        | Invalid account ID: `InvalidAccountId`, no `Update`                                                 | AC-05.5; REQ-05, REQ-34, REQ-35; DES-02 to DES-04                         | S3 to S7, X4           |
| UT-05.7  | Unit        | Unknown account ID, also with amount `ten`: `AccountNotFound`, no `Update`                          | AC-05.5; REQ-06, REQ-34, REQ-35; DES-02 to DES-04                         | S2, S8, T5, X3         |
| UT-05.8  | Unit        | CLI: `deposit` calls `Deposit` with ID and amount and prints the account line                       | AC-05.1; REQ-12, REQ-37; DES-01, DES-02                                   | K9 `deposit`           |
| IT-05.1  | Integration | Deposit 50.25 onto 100.00: balance 150.25 in `FindAll()`                                            | AC-05.1; REQ-12, REQ-36; DES-02 to DES-05                                 | `Deposit` successful   |
| IT-05.2  | Integration | Deposit onto a closed account: `AccountClosed`, `FindAll()` unchanged                               | AC-05.4; REQ-22, REQ-35, REQ-36; DES-02 to DES-05                         | `Deposit` rejected     |
| E2E-05.1 | End-to-end  | Deposit 50.25 onto 100.00: balance 150.25                                                           | AC-05.1; REQ-12, REQ-33, REQ-37; DES-01 to DES-05                         | US-05 main             |
| E2E-05.2 | End-to-end  | Deposit 0.20 onto 0.10: balance 0.30                                                                | AC-05.2; REQ-12, REQ-31, REQ-33, REQ-37; DES-01 to DES-05                 | US-05 main             |
| E2E-05.3 | End-to-end  | Deposit 0.00, -5.00, 10.555, 10,50, ten: an error each; balance 100.00                              | AC-05.3; REQ-13, REQ-30, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05 | US-05 2c               |
| E2E-05.4 | End-to-end  | Deposit 10.00 onto a closed account: error; closed with balance 0.00                                | AC-05.4; REQ-22, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05         | US-05 3a               |
| E2E-05.5 | End-to-end  | Deposit 10.00 into 1234567, 00000000, 1234567a, 00000002: an error each; balance of 00000001 100.00 | AC-05.5; REQ-05, REQ-06, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05 | US-05 2b               |

8 unit, 2 integration, 5 end-to-end.

### US-06 Withdraw money

| ID       | Level       | Test                                                                                                                    | Covers                                                                    | Derived from               |
| -------- | ----------- | ----------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------- | -------------------------- |
| UT-06.1  | Unit        | Without overdraft limit, within the balance (0.01, 40, 40.5, 100.00 from 100.00) is subtracted                          | AC-06.1; REQ-14; DES-02 to DES-04                                         | S1, V6, W2, F1, F2, F3, T8 |
| UT-06.2  | Unit        | Without overdraft limit, 100.01 from 100.00: `OverdraftLimitExceeded`, no `Update`                                      | AC-06.3; REQ-16, REQ-34, REQ-35; DES-02 to DES-04                         | W3, T12                    |
| UT-06.3  | Unit        | Within the overdraft limit (limit 200.00: 100.01 and 300.00 from 100.00, 50.00 from -150.00) is subtracted              | AC-06.2; REQ-14, REQ-16; DES-02 to DES-04                                 | W4, T8                     |
| UT-06.4  | Unit        | Beyond the overdraft limit (limit 200.00: 300.01 from 100.00, 0.01 from -200.00): `OverdraftLimitExceeded`, no `Update` | AC-06.3; REQ-16, REQ-34, REQ-35; DES-02 to DES-04                         | W5, T12                    |
| UT-06.5  | Unit        | Amount 0.00, -0.00, -0.01 or -5.00: `AmountNotPositive`, no `Update`                                                    | AC-06.4; REQ-15, REQ-34, REQ-35; DES-02 to DES-04                         | V5, W1, F4, T11            |
| UT-06.6  | Unit        | Invalid amount format or outside the range of `decimal`: `InvalidAmount`, no `Update`                                   | AC-06.4; REQ-30, REQ-34, REQ-35; DES-02 to DES-04                         | F5 to F10, X3              |
| UT-06.7  | Unit        | Closed account, also with amount `ten`: `AccountClosed`, no `Update`                                                    | AC-06.5; REQ-22, REQ-34, REQ-35; DES-02 to DES-04                         | T19, X3                    |
| UT-06.8  | Unit        | Invalid account ID: `InvalidAccountId`, no `Update`                                                                     | AC-06.6; REQ-05, REQ-34, REQ-35; DES-02 to DES-04                         | S3 to S7, X4               |
| UT-06.9  | Unit        | Unknown account ID, also with amount `ten`: `AccountNotFound`, no `Update`                                              | AC-06.6; REQ-06, REQ-34, REQ-35; DES-02 to DES-04                         | S2, S8, T5, X3             |
| UT-06.10 | Unit        | CLI: `withdraw` calls `Withdraw` with ID and amount and prints the account line                                         | AC-06.1; REQ-14, REQ-37; DES-01, DES-02                                   | K9 `withdraw`              |
| IT-06.1  | Integration | Withdraw 300.00 from 100.00 with limit 200.00: balance -200.00 in `FindAll()`                                           | AC-06.2; REQ-14, REQ-16, REQ-36; DES-02 to DES-05                         | `Withdraw` successful      |
| IT-06.2  | Integration | Withdraw 300.01 from 100.00 with limit 200.00: `OverdraftLimitExceeded`, `FindAll()` unchanged                          | AC-06.3; REQ-16, REQ-35, REQ-36; DES-02 to DES-05                         | `Withdraw` rejected        |
| E2E-06.1 | End-to-end  | Withdraw 40.50 from 100.00 without limit: balance 59.50                                                                 | AC-06.1; REQ-14, REQ-33, REQ-37; DES-01 to DES-05                         | US-06 main                 |
| E2E-06.2 | End-to-end  | Withdraw 300.00 from 100.00 with limit 200.00: balance -200.00                                                          | AC-06.2; REQ-14, REQ-16, REQ-33, REQ-37; DES-01 to DES-05                 | US-06 main                 |
| E2E-06.3 | End-to-end  | Withdraw 100.01 without limit or 300.01 with limit 200.00 from 100.00: error; balance 100.00                            | AC-06.3; REQ-16, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05         | US-06 3b                   |
| E2E-06.4 | End-to-end  | Withdraw 0.00, -5.00, 10.555, 10,50, ten: an error each; balance 100.00                                                 | AC-06.4; REQ-15, REQ-30, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05 | US-06 2c                   |
| E2E-06.5 | End-to-end  | Withdraw 10.00 from a closed account: error; closed with balance 0.00                                                   | AC-06.5; REQ-22, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05         | US-06 3a                   |
| E2E-06.6 | End-to-end  | Withdraw 10.00 from 1234567, 00000000, 1234567a, 00000002: an error each; balance of 00000001 100.00                    | AC-06.6; REQ-05, REQ-06, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05 | US-06 2b                   |

10 unit, 2 integration, 6 end-to-end.

### US-07 Set overdraft limit

| ID       | Level       | Test                                                                                                                      | Covers                                                                    | Derived from                   |
| -------- | ----------- | ------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------- | ------------------------------ |
| UT-07.1  | Unit        | Limit that covers the balance (first limit, lower limit, 0.00, -0.00, exactly covering -300.00) replaces the previous one | AC-07.1, AC-07.2; REQ-17; DES-02 to DES-04                                | S1, V8, L2, F1, F2, F3, T9     |
| UT-07.2  | Unit        | Limit 299.99 or 0.00 at balance -300.00: `LimitBelowBalance`, no `Update`                                                 | AC-07.3; REQ-19, REQ-34, REQ-35; DES-02 to DES-04                         | L3, T14                        |
| UT-07.3  | Unit        | Limit -0.01 or -500.00: `NegativeAmount`, no `Update`                                                                     | AC-07.4; REQ-18, REQ-34, REQ-35; DES-02 to DES-04                         | V7, L1, F4, T13                |
| UT-07.4  | Unit        | Invalid amount format or outside the range of `decimal`: `InvalidAmount`, no `Update`                                     | AC-07.4; REQ-30, REQ-34, REQ-35; DES-02 to DES-04                         | F5 to F10, X3                  |
| UT-07.5  | Unit        | Closed account, also with limit `ten`: `AccountClosed`, no `Update`                                                       | AC-07.5; REQ-22, REQ-34, REQ-35; DES-02 to DES-04                         | T19, X3                        |
| UT-07.6  | Unit        | Invalid account ID: `InvalidAccountId`, no `Update`                                                                       | AC-07.6; REQ-05, REQ-34, REQ-35; DES-02 to DES-04                         | S3 to S7, X4                   |
| UT-07.7  | Unit        | Unknown account ID, also with limit `ten`: `AccountNotFound`, no `Update`                                                 | AC-07.6; REQ-06, REQ-34, REQ-35; DES-02 to DES-04                         | S2, S8, T5, X3                 |
| UT-07.8  | Unit        | CLI: `limit` calls `SetOverdraftLimit` with ID and limit and prints the account line                                      | AC-07.1; REQ-17, REQ-37; DES-01, DES-02                                   | K9 `limit`                     |
| IT-07.1  | Integration | Set limit 500.00: overdraft limit 500.00 in `FindAll()`                                                                   | AC-07.1; REQ-17, REQ-36; DES-02 to DES-05                                 | `SetOverdraftLimit` successful |
| IT-07.2  | Integration | Set limit 299.99 at balance -300.00: `LimitBelowBalance`, `FindAll()` unchanged                                           | AC-07.3; REQ-19, REQ-35, REQ-36; DES-02 to DES-05                         | `SetOverdraftLimit` rejected   |
| E2E-07.1 | End-to-end  | Set limit 500.00 on an account with balance 100.00: overdraft limit 500.00                                                | AC-07.1; REQ-17, REQ-33, REQ-37; DES-01 to DES-05                         | US-07 main                     |
| E2E-07.2 | End-to-end  | Set limit 500.00, then 200.00: overdraft limit 200.00                                                                     | AC-07.2; REQ-17, REQ-33, REQ-37; DES-01 to DES-05                         | US-07 main                     |
| E2E-07.3 | End-to-end  | Limit 500.00, balance -300.00, set limit 299.99: error; overdraft limit 500.00                                            | AC-07.3; REQ-19, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05         | US-07 3b                       |
| E2E-07.4 | End-to-end  | Set limit -0.01, 10.555, 10,50, ten: an error each; overdraft limit 500.00                                                | AC-07.4; REQ-18, REQ-30, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05 | US-07 2c                       |
| E2E-07.5 | End-to-end  | Set limit 500.00 on a closed account: error; overdraft limit 0.00                                                         | AC-07.5; REQ-22, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05         | US-07 3a                       |
| E2E-07.6 | End-to-end  | Set limit 500.00 on 1234567, 00000000, 1234567a, 00000002: an error each; limit of 00000001 0.00                          | AC-07.6; REQ-05, REQ-06, REQ-33, REQ-34, REQ-35, REQ-37; DES-01 to DES-05 | US-07 2b                       |

8 unit, 2 integration, 6 end-to-end.

### US-08 Customer report

| ID       | Level       | Test                                                                                                                                                                       | Covers                                                                                    | Derived from                   |
| -------- | ----------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------- | ------------------------------ |
| UT-08.1  | Unit        | Lists the customer's open accounts sorted by ID with their total (several in any order with a negative balance, other customers and a closed account between; one account) | AC-08.1; REQ-23, REQ-26, REQ-28, REQ-29; DES-02 to DES-04                                 | R1, R2, R4, T10, T18           |
| UT-08.2  | Unit        | Name matched ignoring case and leading and trailing spaces                                                                                                                 | AC-08.2; REQ-08, REQ-23; DES-02 to DES-04                                                 | R5                             |
| UT-08.3  | Unit        | Only closed accounts: no account listed, total 0.00                                                                                                                        | AC-08.3; REQ-23, REQ-26; DES-02 to DES-04                                                 | R3                             |
| UT-08.4  | Unit        | Name under which no account was opened: `UnknownCustomer`                                                                                                                  | AC-08.4; REQ-25, REQ-34; DES-02 to DES-04                                                 | R6, X2                         |
| UT-08.5  | Unit        | Empty name: `EmptyCustomerName`                                                                                                                                            | REQ-07, REQ-34; DES-02 to DES-04                                                          | R7                             |
| UT-08.6  | Unit        | CLI: `customer-report` passes the rest of the line as name, prints one line per account and the total; empty report                                                        | AC-08.1, AC-08.3; REQ-27, REQ-32, REQ-37; DES-01, DES-02                                  | K9 `customer-report`           |
| IT-08.1  | Integration | Accounts of AC-08.1 opened: report of the customer's open accounts                                                                                                         | AC-08.1; REQ-23, REQ-26, REQ-28, REQ-29, REQ-36; DES-02 to DES-05                         | `GetCustomerReport` successful |
| IT-08.2  | Integration | Report for "Clara Novak": `UnknownCustomer`                                                                                                                                | AC-08.4; REQ-25, REQ-36; DES-02 to DES-05                                                 | `GetCustomerReport` rejected   |
| E2E-08.1 | End-to-end  | Accounts of AC-08.1, `customer-report Anna Berger`: 00000001 and 00000003, total 69.50                                                                                     | AC-08.1; REQ-23, REQ-26, REQ-27, REQ-28, REQ-29, REQ-32, REQ-33, REQ-37; DES-01 to DES-05 | US-08 main                     |
| E2E-08.2 | End-to-end  | Accounts of AC-08.1, `customer-report` with "  anna berger  ": the report of E2E-08.1                                                                                      | AC-08.2; REQ-08, REQ-23, REQ-33, REQ-37; DES-01 to DES-05                                 | US-08 main                     |
| E2E-08.3 | End-to-end  | Only account closed, `customer-report Anna Berger`: no account, total 0.00                                                                                                 | AC-08.3; REQ-23, REQ-26, REQ-33, REQ-37; DES-01 to DES-05                                 | US-08 main                     |
| E2E-08.4 | End-to-end  | `customer-report Clara Novak`: error                                                                                                                                       | AC-08.4; REQ-25, REQ-33, REQ-34, REQ-37; DES-01 to DES-05                                 | US-08 3b                       |

6 unit, 2 integration, 4 end-to-end.

### US-09 Bank report

| ID       | Level       | Test                                                                                                                            | Covers                                                                                    | Derived from               |
| -------- | ----------- | ------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------- | -------------------------- |
| UT-09.1  | Unit        | Lists all open accounts sorted by ID with their total (any order, a closed account between, 0.10 + 0.20 = 0.30, negative total) | AC-09.1, AC-09.2; REQ-24, REQ-26, REQ-28, REQ-29, REQ-31; DES-02 to DES-04                | B2, B4, B5, T10, T18       |
| UT-09.2  | Unit        | No open account (empty bank, only closed accounts): no account listed, total 0.00                                               | AC-09.3; REQ-24, REQ-26, REQ-29; DES-02 to DES-04                                         | B1, B3, X2                 |
| UT-09.3  | Unit        | CLI: `bank-report` calls `GetBankReport` and prints the report                                                                  | AC-09.1; REQ-24, REQ-27, REQ-32, REQ-37; DES-01, DES-02                                   | K9 `bank-report`           |
| IT-09.1  | Integration | Accounts of AC-09.1 opened: report of all open accounts                                                                         | AC-09.1; REQ-24, REQ-26, REQ-28, REQ-29, REQ-36; DES-02 to DES-05                         | `GetBankReport` successful |
| E2E-09.1 | End-to-end  | Accounts of AC-09.1, `bank-report`: 00000001 to 00000003, total 119.50                                                          | AC-09.1; REQ-24, REQ-26, REQ-27, REQ-28, REQ-29, REQ-32, REQ-33, REQ-37; DES-01 to DES-05 | US-09 main                 |
| E2E-09.2 | End-to-end  | Balances 0.10 and 0.20, `bank-report`: total 0.30                                                                               | AC-09.2; REQ-29, REQ-31, REQ-33, REQ-37; DES-01 to DES-05                                 | US-09 main                 |
| E2E-09.3 | End-to-end  | `bank-report` in an empty bank: no account, total 0.00                                                                          | AC-09.3; REQ-24, REQ-29, REQ-33, REQ-37; DES-01 to DES-05                                 | US-09 main                 |

3 unit, 1 integration, 3 end-to-end.
