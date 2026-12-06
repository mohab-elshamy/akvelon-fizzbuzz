using System.Text;

namespace FizzBuzzDetector;

public class FizzBuzzDetector
{
    public FizzBuzzResult getOverlappings(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (input.Length < 7 || input.Length > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(input), input.Length, "Input length must be between 7 and 100 characters.");
        }

        var output = new StringBuilder(input.Length);
        int wordCount = 0;
        int replacementCount = 0;
        int index = 0;

        while (index < input.Length)
        {
            if (!char.IsLetterOrDigit(input[index]))
            {
                output.Append(input[index]);
                index++;
                continue;
            }

            int wordStart = index;
            while (index < input.Length && char.IsLetterOrDigit(input[index]))
            {
                index++;

                if (index + 1 < input.Length &&
                    (input[index] == '\'' || input[index] == '’') &&
                    char.IsLetterOrDigit(input[index + 1]))
                {
                    index++;
                }
            }

            wordCount++;
            if (wordCount % 15 == 0)
            {
                output.Append("FizzBuzz");
            }
            else if (wordCount % 3 == 0)
            {
                output.Append("Fizz");
            }
            else if (wordCount % 5 == 0)
            {
                output.Append("Buzz");
            }
            else
            {
                output.Append(input, wordStart, index - wordStart);
                continue;
            }

            replacementCount++;
        }

        return new FizzBuzzResult(output.ToString(), replacementCount);
    }
}
