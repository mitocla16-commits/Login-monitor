# Login Security Monitor

A console-based login security monitoring system for a small organisation, written in C#. It loads a collection of login attempts from a JSON file, applies security rules to find suspicious activity, lets the user search and sort the data, and produces a security report that explains why each item was flagged. Results of each analysis are also recorded in a text log.

No real login or authentication is implemented. The program only analyses the login data it is given.

## Features

- Load login attempts from a JSON file, with validation of missing, invalid or malformed data
- Analyse login activity against three security rules
- Search login attempts by username or IP address
- Sort login attempts by username, date/time, or number of failed attempts
- View a security report that explains why each alert was raised
- Record every analysis run in a text log (`monitoring_log.txt`)
- Input validation on every menu choice and text prompt

## Security rules

| Rule | Flagged when |
|---|---|
| Repeated failures | The same user has 3 or more failed login attempts |
| Success after failures | A user logs in successfully after 3 or more failed attempts in a row |
| High IP activity | More than 10 login attempts come from the same IP address |

Usernames are compared without regard to capitalisation (`Alice` and `alice` are the same user). Each alert records the login attempts that triggered it, and the report shows them as evidence.

## Requirements

- Windows with Visual Studio (the project targets .NET Framework 4.7.2)
- NuGet package `System.Text.Json` (restored automatically when the solution is opened)

## How to run

1. Clone the repository and open `Assignment_.slnx` (or the project) in Visual Studio.
2. Build the solution (Ctrl+Shift+B). NuGet packages are restored automatically.
3. Run the program (F5).
4. Choose option 1 and enter the full path to a JSON file, for example `C:\Users\you\Assignment_\sample_logins.json`. Quotes added by "Copy as path" are accepted.

Alternatively, set a JSON file's **Copy to Output Directory** property to "Copy if newer" and type just its filename at the prompt.

## Menu

```
===== Login Security Monitor =====
1. Load login data (JSON)
2. Analyse login activity
3. Search login attempts
4. Sort login attempts
5. View security report
6. Exit
```

Load the data first (option 1). Options 2, 3 and 4 need loaded data. Option 5 shows the result of the most recent analysis, so run option 2 before it.

## JSON format

The file must contain an array of login records:

```json
[
  {
    "username": "alice",
    "timestamp": "2026-11-20T09:00:00",
    "ipAddress": "192.168.1.10",
    "successful": false
  }
]
```

| Field | Type | Rules |
|---|---|---|
| `username` | string | Required, not empty |
| `timestamp` | string | Required, a valid date and time |
| `ipAddress` | string | Required, a valid IP address |
| `successful` | boolean | Required, `true` or `false` |

## Error handling

- File not found: a message is shown and the menu continues
- Invalid JSON, or JSON that is not an array: a message is shown and nothing is loaded
- A single bad record (missing field, wrong type, invalid date or IP): that record is skipped with a message, and the rest of the file still loads
- Menu choices and text input are re-requested until valid
- Log file write problems are reported without crashing the program

## Project structure

| File | Purpose |
|---|---|
| `Program.cs` | Entry point and menu loop |
| `InputValidator.cs` | Validated console input (menu choices, text, IP addresses) |
| `LoginAttempt.cs` | A single login attempt (username, timestamp, IP, result) |
| `LoginDataLoader.cs` | Reads and validates the JSON file |
| `SecurityAnalyser.cs` | Runs each security rule and collects the alerts |
| `SecurityAlert.cs` | A flagged item with its type, subject, reason and evidence |
| `LoginDataService.cs` | Searching and sorting of login attempts |
| `SortCriteria.cs` | Enum of sort options (username, date/time, failed count) |
| `ReportGenerator.cs` | Builds the text of the security report |
| `EventLogger.cs` | Writes analysis results to the text log |
| `HighIPActivityRule.cs` | Rule: more than 10 attempts from the same IP address |
| `ISecurityRule.cs` | Interface that every security rule implements (Evaluate) |
| `SuccesAfterFailureRule.cs` | Rule: successful login after 3 or more failures in a row |
| `RepeatedFailureRule.cs` | Rule: 3 or more failed attempts for the same user |

## Testing with the sample data

Two sample files are included.

`sample_logins.json` contains 33 valid records. Analysing it should produce 4 alerts:

- Repeated failures: `alice` and `dave`
- Success after failures: `alice`
- High IP activity: `10.0.0.99` (11 attempts)

It also includes two users that must not be flagged: `carol` (2 failures then a success) and `eve` (exactly 10 attempts from one IP).

`sample_logins_with_errors.json` contains 9 entries, of which 3 are valid and 6 are deliberately bad (missing username, invalid date, invalid IP, `successful` given as text, blank username, and a non-object entry). Loading it should report the 6 skipped records and load the 3 valid ones.

To test malformed JSON, remove the final `]` from either file and load it.

## UML diagrams

The design was planned with UML before coding. The class diagram shows the `ISecurityRule` interface and the three rule classes that implement it.

### Class diagram

![Class diagram](docs/class-diagram.png)

### Sequence diagram: analyse login activity and view the report

![Sequence diagram - analyse](docs/seq-analyse.png)

### Sequence diagram: load login data

![Sequence diagram - load](docs/seq-load.png)

## Version control

Development is tracked with Git, with small commits describing each change. Milestones are marked with tags (for example `v0.1`, `v1.0`) and can be listed under the repository's Releases page.

## Author

Fernando, University of Sunderland. CET2007
