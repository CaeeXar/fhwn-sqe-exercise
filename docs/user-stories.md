# User Stories

User: bank employee (Q-13). Priority from [requirements.md](requirements.md).

## US-01 Open account

As a bank employee, I want to open an account for a customer, so that the customer can keep money at the bank.

Priority: Must, high

| AC      | Criterion                                                                                                                                                                                                                         | Requirements                   |
| ------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------ |
| AC-01.1 | Given no account exists, when the bank employee opens an account for the customer name "Anna Berger" entered with leading and trailing spaces, then the system opens account 00000001 for "Anna Berger" with balance 0.00.         | REQ-01, REQ-04, REQ-10         |
| AC-01.2 | Given accounts 00000001 and 00000002 exist and 00000002 is closed, when the bank employee opens an account for "Ben Huber", then the system opens account 00000003.                                                               | REQ-04                         |
| AC-01.3 | Given open account 00000001 was opened for "Anna Berger", when the bank employee opens an account for "ANNA BERGER", then the system opens account 00000002 with customer name "Anna Berger".                                     | REQ-08, REQ-09, REQ-10         |
| AC-01.4 | Given account 00000001 was opened for "Anna Berger" and is closed, when the bank employee opens an account for "anna berger", then the system opens account 00000002 with customer name "Anna Berger".                             | REQ-08, REQ-09, REQ-10         |
| AC-01.5 | Given no account exists, when the bank employee opens an account for a customer name of only spaces, then the system displays an error message and opens no account, so the next account opened gets 00000001.                    | REQ-07, REQ-34, REQ-35         |

## US-02 Open account with initial balance

As a bank employee, I want to open an account with an initial balance, so that the customer's first money is on the account from the start.

Priority: Must, high

| AC      | Criterion                                                                                                                                                                                                                         | Requirements                   |
| ------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------ |
| AC-02.1 | Given no account exists, when the bank employee opens an account for "Anna Berger" with initial balance 150.75, then the system opens account 00000001 for "Anna Berger" with balance 150.75.                                     | REQ-02, REQ-04                 |
| AC-02.2 | Given no account exists, when the bank employee opens an account for "Anna Berger" with initial balance -0.01, 10.555, 10,50 or ten, then the system displays an error message for each and opens no account, so the next account opened gets 00000001. | REQ-03, REQ-30, REQ-34, REQ-35 |
| AC-02.3 | Given no account exists, when the bank employee opens an account for a customer name of only spaces with initial balance 150.75, then the system displays an error message and opens no account, so the next account opened gets 00000001. | REQ-07, REQ-34, REQ-35  |

## US-03 Close account

As a bank employee, I want to close an account, so that it can no longer be used.

Priority: Must, high

| AC      | Criterion                                                                                                                                                                                                                         | Requirements                   |
| ------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------ |
| AC-03.1 | Given open account 00000001 with balance 0.00, when the bank employee closes account 00000001, then its status is closed.                                                                                                        | REQ-20                         |
| AC-03.2 | Given open account 00000001 with balance 25.00 or -10.00, when the bank employee closes account 00000001, then the system displays an error message and the account stays open with its balance.                                 | REQ-21, REQ-34, REQ-35         |
| AC-03.3 | Given account 00000001 is closed, when the bank employee closes account 00000001, then the system displays an error message and the account stays closed.                                                                        | REQ-22, REQ-34, REQ-35         |
| AC-03.4 | Given only open account 00000001 exists with balance 0.00, when the bank employee closes account 1234567, 00000000, 1234567a or 00000002, then the system displays an error message for each and account 00000001 stays open.    | REQ-05, REQ-06, REQ-34, REQ-35 |

## US-04 Query account information

As a bank employee, I want to view the information of an account, so that I can answer a customer's questions about it.

Priority: Must, high

| AC      | Criterion                                                                                                                                                                                                                         | Requirements                   |
| ------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------ |
| AC-04.1 | Given open account 00000001 of "Anna Berger" with balance 1250.50 and no overdraft limit, when the bank employee queries account 00000001, then the system displays account ID 00000001, customer name Anna Berger, balance 1250.50, overdraft limit 0.00 and status open. | REQ-11, REQ-32, REQ-33 |
| AC-04.2 | Given open account 00000001 of "Ben Huber" with overdraft limit 500.00 and balance -120.00, when the bank employee queries account 00000001, then the system displays balance -120.00 and overdraft limit 500.00.              | REQ-11, REQ-32                 |
| AC-04.3 | Given account 00000001 of "Anna Berger" without overdraft limit is closed, when the bank employee queries account 00000001, then the system displays account ID 00000001, customer name Anna Berger, balance 0.00, overdraft limit 0.00 and status closed. | REQ-11, REQ-33                |
| AC-04.4 | Given only account 00000001 exists, when the bank employee queries account 1234567, 00000000, 1234567a or 00000002, then the system displays an error message for each.                                                         | REQ-05, REQ-06, REQ-34         |

## US-05 Deposit money

As a bank employee, I want to deposit money into an account, so that the customer's balance increases.

Priority: Must, high

| AC      | Criterion                                                                                                                                                                                                                         | Requirements                   |
| ------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------ |
| AC-05.1 | Given open account 00000001 with balance 100.00, when the bank employee deposits 50.25 into account 00000001, then its balance is 150.25.                                                                                         | REQ-12                         |
| AC-05.2 | Given open account 00000001 with balance 0.10, when the bank employee deposits 0.20 into account 00000001, then its balance is 0.30.                                                                                             | REQ-12, REQ-31                 |
| AC-05.3 | Given open account 00000001 with balance 100.00, when the bank employee deposits 0.00, -5.00, 10.555, 10,50 or ten into account 00000001, then the system displays an error message for each and the balance stays 100.00.       | REQ-13, REQ-30, REQ-34, REQ-35 |
| AC-05.4 | Given account 00000001 is closed, when the bank employee deposits 10.00 into account 00000001, then the system displays an error message and the account stays closed with balance 0.00.                                         | REQ-22, REQ-34, REQ-35         |
| AC-05.5 | Given only open account 00000001 exists with balance 100.00, when the bank employee deposits 10.00 into account 1234567, 00000000, 1234567a or 00000002, then the system displays an error message for each and the balance of account 00000001 stays 100.00. | REQ-05, REQ-06, REQ-34, REQ-35 |

## US-06 Withdraw money

As a bank employee, I want to withdraw money from an account, so that the customer can take out money.

Priority: Must, high

| AC      | Criterion                                                                                                                                                                                                                         | Requirements                   |
| ------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------ |
| AC-06.1 | Given open account 00000001 with balance 100.00 and no overdraft limit, when the bank employee withdraws 40.50 from account 00000001, then its balance is 59.50.                                                                  | REQ-14                         |
| AC-06.2 | Given open account 00000001 with balance 100.00 and overdraft limit 200.00, when the bank employee withdraws 300.00 from account 00000001, then its balance is -200.00.                                                         | REQ-14, REQ-16                 |
| AC-06.3 | Given open account 00000001 with balance 100.00, when the bank employee withdraws 100.01 without an overdraft limit or 300.01 with overdraft limit 200.00, then the system displays an error message and the balance stays 100.00. | REQ-16, REQ-34, REQ-35        |
| AC-06.4 | Given open account 00000001 with balance 100.00, when the bank employee withdraws 0.00, -5.00, 10.555, 10,50 or ten from account 00000001, then the system displays an error message for each and the balance stays 100.00.      | REQ-15, REQ-30, REQ-34, REQ-35 |
| AC-06.5 | Given account 00000001 is closed, when the bank employee withdraws 10.00 from account 00000001, then the system displays an error message and the account stays closed with balance 0.00.                                        | REQ-22, REQ-34, REQ-35         |
| AC-06.6 | Given only open account 00000001 exists with balance 100.00, when the bank employee withdraws 10.00 from account 1234567, 00000000, 1234567a or 00000002, then the system displays an error message for each and the balance of account 00000001 stays 100.00. | REQ-05, REQ-06, REQ-34, REQ-35 |

## US-07 Set overdraft limit

As a bank employee, I want to set an overdraft limit on an account of a special customer, so that the customer can withdraw beyond the balance up to that limit.

Priority: Must, high

| AC      | Criterion                                                                                                                                                                                                                         | Requirements                   |
| ------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------ |
| AC-07.1 | Given open account 00000001 with balance 100.00 and no overdraft limit, when the bank employee sets the overdraft limit of account 00000001 to 500.00, then its overdraft limit is 500.00.                                       | REQ-17                         |
| AC-07.2 | Given open account 00000001 with balance 100.00 and overdraft limit 500.00, when the bank employee sets the overdraft limit of account 00000001 to 200.00, then its overdraft limit is 200.00.                                  | REQ-17                         |
| AC-07.3 | Given open account 00000001 with balance -300.00 and overdraft limit 500.00, when the bank employee sets the overdraft limit of account 00000001 to 299.99, then the system displays an error message and the overdraft limit stays 500.00. | REQ-19, REQ-34, REQ-35  |
| AC-07.4 | Given open account 00000001 with overdraft limit 500.00, when the bank employee sets the overdraft limit of account 00000001 to -0.01, 10.555, 10,50 or ten, then the system displays an error message for each and the overdraft limit stays 500.00. | REQ-18, REQ-30, REQ-34, REQ-35 |
| AC-07.5 | Given account 00000001 without overdraft limit is closed, when the bank employee sets the overdraft limit of account 00000001 to 500.00, then the system displays an error message and the overdraft limit stays 0.00.                                 | REQ-22, REQ-34, REQ-35         |
| AC-07.6 | Given only open account 00000001 exists with overdraft limit 0.00, when the bank employee sets the overdraft limit of account 1234567, 00000000, 1234567a or 00000002 to 500.00, then the system displays an error message for each and the overdraft limit of account 00000001 stays 0.00. | REQ-05, REQ-06, REQ-34, REQ-35 |

## US-08 Customer report

As a bank employee, I want a report of all accounts of a customer with their total balance, so that I can give the customer an overview of their money at the bank.

Priority: Must, medium

| AC      | Criterion                                                                                                                                                                                                                         | Requirements                   |
| ------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------ |
| AC-08.1 | Given open accounts 00000001 of "Anna Berger" with balance 100.00, 00000002 of "Ben Huber" with balance 50.00, 00000003 of "Anna Berger" with balance -30.50 and closed account 00000004 of "Anna Berger", when the bank employee requests the customer report for "Anna Berger", then the system lists 00000001 Anna Berger 100.00 and 00000003 Anna Berger -30.50 in this order and the total balance 69.50. | REQ-23, REQ-26, REQ-27, REQ-28, REQ-29, REQ-32 |
| AC-08.2 | Given the accounts of AC-08.1, when the bank employee requests the customer report for "anna berger" entered with leading and trailing spaces, then the system shows the same report as in AC-08.1.                           | REQ-08, REQ-23                 |
| AC-08.3 | Given account 00000001 of "Anna Berger" is closed and no other account exists, when the bank employee requests the customer report for "Anna Berger", then the system lists no account and the total balance 0.00.            | REQ-23, REQ-26                 |
| AC-08.4 | Given open account 00000001 of "Anna Berger", when the bank employee requests the customer report for "Clara Novak", then the system displays an error message.                                                                 | REQ-25, REQ-34                 |

## US-09 Bank report

As a bank employee, I want a report of all accounts of the bank with their total balance, so that I have an overview of all accounts.

Priority: Must, medium

| AC      | Criterion                                                                                                                                                                                                                         | Requirements                   |
| ------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------ |
| AC-09.1 | Given open accounts 00000001 of "Anna Berger" with balance 100.00, 00000002 of "Ben Huber" with balance 50.00, 00000003 of "Anna Berger" with balance -30.50 and closed account 00000004 of "Ben Huber", when the bank employee requests the bank report, then the system lists 00000001 Anna Berger 100.00, 00000002 Ben Huber 50.00 and 00000003 Anna Berger -30.50 in this order and the total balance 119.50. | REQ-24, REQ-26, REQ-27, REQ-28, REQ-29, REQ-32 |
| AC-09.2 | Given open accounts 00000001 with balance 0.10 and 00000002 with balance 0.20, when the bank employee requests the bank report, then the total balance is 0.30.                                                                 | REQ-29, REQ-31                 |
| AC-09.3 | Given no account exists, when the bank employee requests the bank report, then the system lists no account and the total balance 0.00.                                                                                          | REQ-24, REQ-29                 |

## Requirements to user stories

| Requirement | User stories                               |
| ----------- | ------------------------------------------ |
| REQ-01      | US-01                                      |
| REQ-02      | US-02                                      |
| REQ-03      | US-02                                      |
| REQ-04      | US-01, US-02                               |
| REQ-05      | US-03, US-04, US-05, US-06, US-07          |
| REQ-06      | US-03, US-04, US-05, US-06, US-07          |
| REQ-07      | US-01, US-02, US-08                        |
| REQ-08      | US-01, US-08                               |
| REQ-09      | US-01, US-02                               |
| REQ-10      | US-01                                      |
| REQ-11      | US-04                                      |
| REQ-12      | US-05                                      |
| REQ-13      | US-05                                      |
| REQ-14      | US-06                                      |
| REQ-15      | US-06                                      |
| REQ-16      | US-06                                      |
| REQ-17      | US-07                                      |
| REQ-18      | US-07                                      |
| REQ-19      | US-07                                      |
| REQ-20      | US-03                                      |
| REQ-21      | US-03                                      |
| REQ-22      | US-03, US-05, US-06, US-07                 |
| REQ-23      | US-08                                      |
| REQ-24      | US-09                                      |
| REQ-25      | US-08                                      |
| REQ-26      | US-08, US-09                               |
| REQ-27      | US-08, US-09                               |
| REQ-28      | US-08, US-09                               |
| REQ-29      | US-08, US-09                               |
| REQ-30      | US-02, US-05, US-06, US-07                 |
| REQ-31      | US-05, US-09                               |
| REQ-32      | US-04, US-08, US-09                        |
| REQ-33      | all                                        |
| REQ-34      | US-01 to US-08                             |
| REQ-35      | US-01, US-02, US-03, US-05, US-06, US-07   |
| REQ-36      | all                                        |
| REQ-37      | all                                        |
