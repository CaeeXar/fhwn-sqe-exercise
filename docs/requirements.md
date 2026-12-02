# Requirements

## Functional requirements

Priority: MoSCoW (deck 02, p. 4) and level (deck 02, p. 3); money movements rank above reports (Q-12). Arch.: architecture-relevant, see below.

| ID     | Requirement                                                                                                                         | Source                                         | Priority     | Arch. |
| ------ | ----------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------- | ------------ | ----- |
| REQ-01 | The system shall open an account for an entered customer name with a balance of 0.00.                                               | Exercise, Q-08 (PO)                            | Must, high   |       |
| REQ-02 | The system shall open an account for an entered customer name with an entered initial balance.                                      | Exercise, Q-08 (PO)                            | Must, high   |       |
| REQ-03 | The system shall reject a negative initial balance.                                                                                 | Q-08 (PO)                                      | Must, high   |       |
| REQ-04 | The system shall assign each new account the 8-digit account ID following the last assigned one, starting at 00000001.              | Exercise, Q-02 (PO), Q-06 (PO), Q-14 (team)    | Must, high   | x     |
| REQ-05 | The system shall reject an entered account ID that is not a valid account ID (exactly 8 digits, not 00000000).                      | Exercise, Q-14 (team)                          | Must, high   |       |
| REQ-06 | The system shall reject an operation on an account ID that does not exist.                                                          | Q-15 (team)                                    | Must, high   |       |
| REQ-07 | The system shall reject a customer name that is empty after removing leading and trailing spaces.                                   | Q-16 (team)                                    | Must, high   |       |
| REQ-08 | The system shall treat customer names that are equal after removing leading and trailing spaces, ignoring case, as the same customer. | Q-01 (PO), Q-20 (team)                       | Must, high   |       |
| REQ-09 | The system shall assign an account opened with the name of a customer who already has an account, open or closed, to that customer. | Q-01 (PO), Q-10 (team), Q-21 (team) (assumption) | Must, high |       |
| REQ-10 | The system shall display a customer name as first entered, without leading and trailing spaces.                                     | Q-16 (team), Q-20 (team)                       | Must, high   |       |
| REQ-11 | The system shall display account ID, customer name, balance, overdraft limit (0.00 if none is granted) and status (open or closed) of an entered account. | Exercise, Q-06 (PO), Q-09 (PO)                 | Must, high   |       |
| REQ-12 | The system shall increase the balance of an open account by a deposited amount.                                                     | Exercise                                       | Must, high   |       |
| REQ-13 | The system shall reject a deposit amount of 0.00 or less.                                                                           | Exercise, Q-07 (PO)                            | Must, high   |       |
| REQ-14 | The system shall decrease the balance of an open account by a withdrawn amount.                                                     | Exercise                                       | Must, high   |       |
| REQ-15 | The system shall reject a withdrawal amount of 0.00 or less.                                                                        | Q-04 (PO)                                      | Must, high   |       |
| REQ-16 | The system shall reject a withdrawal that would leave the balance below minus the overdraft limit (0.00 if none is granted).        | Exercise, Q-04 (PO)                            | Must, high   |       |
| REQ-17 | The system shall set the overdraft limit of an open account to an entered amount, replacing any previous limit.                     | Exercise, Q-03 (PO), Q-23 (PO) (assumption)    | Must, high   |       |
| REQ-18 | The system shall reject a negative overdraft limit.                                                                                 | Q-03 (PO)                                      | Must, high   |       |
| REQ-19 | The system shall reject an overdraft limit if the current balance is below minus that limit.                                        | Q-03 (PO)                                      | Must, high   |       |
| REQ-20 | The system shall close an open account.                                                                                             | Exercise                                       | Must, high   |       |
| REQ-21 | The system shall reject closing an account whose balance is not 0.00.                                                               | Q-05 (PO)                                      | Must, high   |       |
| REQ-22 | The system shall reject any deposit, withdrawal, setting of an overdraft limit or closing on a closed account.                      | Q-06 (PO)                                      | Must, high   |       |
| REQ-23 | The system shall create a report of all accounts of an entered customer with their total balance.                                   | Exercise, Q-01 (PO), Q-10 (PO)                 | Must, medium |       |
| REQ-24 | The system shall create a report of all accounts of the bank with their total balance.                                              | Exercise, Q-10 (PO)                            | Must, medium |       |
| REQ-25 | The system shall reject a customer report for a customer name under which no account has been opened.                               | Q-10 (team), Q-22 (team) (assumption)          | Must, medium |       |
| REQ-26 | The system shall leave closed accounts out of both reports.                                                                         | Q-06 (PO)                                      | Must, medium |       |
| REQ-27 | The system shall list each account in a report with account ID, customer name and balance.                                          | Q-10 (team) (assumption)                       | Must, medium |       |
| REQ-28 | The system shall sort the accounts in a report by account ID in ascending order.                                                    | Q-10 (team) (assumption)                       | Must, medium |       |
| REQ-29 | The system shall calculate a report's total balance as the sum of all listed balances, with negative balances reducing the total.   | Q-10 (team) (assumption)                       | Must, medium |       |
| REQ-30 | The system shall reject an entered amount that is not a decimal number with "." as decimal separator and at most two decimal places. | Exercise, Q-03, Q-04, Q-07, Q-08, Q-11 (PO), Q-15 (team) | Must, high   |       |
| REQ-31 | The system shall calculate amounts exactly, without rounding errors.                                                                | Q-17 (team)                                    | Must, high   | x     |
| REQ-32 | The system shall display amounts without currency symbol, with "." as decimal separator and two decimal places, e.g. 1250.50.       | Q-11 (PO)                                      | Must, high   |       |
| REQ-33 | The system shall display all texts in English.                                                                                      | Q-11 (PO)                                      | Must, high   |       |
| REQ-34 | The system shall display an error message for each rejected operation.                                                                 | Q-15 (team)                                    | Must, high   | x     |
| REQ-35 | The system shall leave all data unchanged when it rejects an operation.                                                             | Q-15 (team)                                    | Must, high   | x     |

## Constraints

| ID     | Requirement                                                                                                         | Source                 | Priority   | Arch. |
| ------ | ------------------------------------------------------------------------------------------------------------------- | ---------------------- | ---------- | ----- |
| REQ-36 | The business logic shall access account data only through a database interface that tests can replace with a mock. | Exercise, Q-19 (team)  | Must, high | x     |
| REQ-37 | The system shall be operated through an interactive command-line session.                                          | Exercise, Q-18 (team)  | Must, high | x     |

## Non-requirements

- No persistence: data is kept in memory only until the program exits (Exercise, Q-18).
- No graphical user interface (Exercise).
- Currency is irrelevant (Exercise).
- No login and no further quality requirements such as response times or logging; the software is operated by bank employees (Q-13).

## Architecture-relevant requirements

| ID     | Why it shapes the architecture                                                                                           |
| ------ | ------------------------------------------------------------------------------------------------------------------------ |
| REQ-04 | The last assigned ID must be known across all accounts, including closed ones, so one component owns ID assignment.      |
| REQ-31 | Fixes the number type for amounts in the business logic, the database interface and the CLI.                             |
| REQ-34 | Rejections must pass from the business logic to the CLI, which fixes how the interface between them reports errors.      |
| REQ-35 | All checks must complete before data is changed, which fixes where validation sits relative to the database interface.   |
| REQ-36 | Separates the business logic from data storage by an interface with an in-memory implementation and a test mock.         |
| REQ-37 | Separates the CLI from the business logic, so the logic can be used and tested without the CLI.                          |
