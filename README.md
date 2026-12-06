# FizzBuzz Detector

the app replaces every third word with fizz, every fifth with Buzz, and every fifteenth with FizzBuzz
it prints the updated text and the number of replacements

use .NET 10. input must be 7 to 100 characters, including line breaks

Run these commands from the repository root

- Run the app with `dotnet run --project FizzBuzzDetector`.
- Run the tests with `dotnet test FizzBuzzDetector.slnx`.

note: Console.In.ReadToEnd() is used to support multiline input

note: ((It's)) is counted as one word to match the assignment example

The tests use boundary value analysis for lengths and equivalence partitioning for word counts.

| Test input | What it checks |
|---|---|
| Assignment example | The four lines match the expected output with 9 replacements. |
| Mixed words and separators | The app counts words and keeps spacing and punctuation. |
| Zero or two words | The text stays the same with zero replacements. |
| 7 and 100 characters | The app accepts both length limits. |
| 6 and 101 characters | The app rejects lengths just outside the limits. |
| Null | The app rejects missing input. |

## Screenshots

### Running the app

![Application output](screenshots/app-output.png)

### Running the tests

![Test results](screenshots/test-results.png)
