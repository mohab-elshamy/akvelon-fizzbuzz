using System.Text;

namespace FizzBuzzDetector;

public class FizzBuzzDetector {
    // Replaces words based on their position and counts the replacements.
  public FizzBuzzResult getOverlappings(string input) {
    const int minInputLength = 7;
    const int maxInputLength = 100;
    const int fizzInterval = 3;
    const int buzzInterval = 5;
    const int fizzBuzzInterval = fizzInterval * buzzInterval;

    ArgumentNullException.ThrowIfNull(input);

    if (input.Length < minInputLength || input.Length > maxInputLength) {
      throw new ArgumentOutOfRangeException(
          nameof(input), input.Length,
          $"Input length must be between {minInputLength} and {maxInputLength} characters.");
    }

    var output = new StringBuilder(input.Length);
    int wordCount = 0;
    int replacementCount = 0;
    int index = 0;

    while (index < input.Length) {
      if (!char.IsLetterOrDigit(input[index])) {
        output.Append(input[index]);
        index++;
        continue;
      }

      int wordStart = index;
      while (index < input.Length && char.IsLetterOrDigit(input[index])) {
        index++;

        if (index + 1 < input.Length &&
            (input[index] == '\'' || input[index] == '’') &&
            char.IsLetterOrDigit(input[index + 1])) {
          index++;
        }
      }

      wordCount++;
      if (wordCount % fizzBuzzInterval == 0) {
        output.Append("FizzBuzz");
      } else if (wordCount % fizzInterval == 0) {
        output.Append("Fizz");
      } else if (wordCount % buzzInterval == 0) {
        output.Append("Buzz");
      } else {
        output.Append(input, wordStart, index - wordStart);
        continue;
      }

      replacementCount++;
    }

    return new FizzBuzzResult(output.ToString(), replacementCount);
  }
}
