namespace FizzBuzzDetector.Tests;

public class FizzBuzzDetectorTests {
  [Fact]
  public void ReplacesNineWordsAcrossFourLinesInAssignmentExample() {
    var detector = new FizzBuzzDetector();
    const string input =
        "Mary had a little lamb\nLittle lamb, little lamb\n" +
        "Mary had a little lamb\nIt's fleece was white as snow";
    const string expected =
        "Mary had Fizz little Buzz\nFizz lamb, little Fizz\n" +
        "Buzz had Fizz little lamb\nFizzBuzz fleece was Fizz as Buzz";

    FizzBuzzResult result = detector.getOverlappings(input);

    Assert.Equal(expected, result.OutputString);
    Assert.Equal(9, result.Count);
  }

  [Fact]
  public void PreservesMixedSeparatorsAndCountsOnlyWords() {
    var detector = new FizzBuzzDetector();
    const string input = "v2  \t42,\r\n'Mohab'--it's/$99!";
    const string expected = "v2  \t42,\r\n'Fizz'--it's/$Buzz!";

    FizzBuzzResult result = detector.getOverlappings(input);

    Assert.Equal(expected, result.OutputString);
    Assert.Equal(2, result.Count);
  }

  [Theory]
  [InlineData("one two")]
  [InlineData("!? --\t\n'")]
  public void ReturnsOriginalInputAndZeroCountForFewerThanThreeWords(string input) {
    var detector = new FizzBuzzDetector();

    FizzBuzzResult result = detector.getOverlappings(input);

    Assert.Equal(input, result.OutputString);
    Assert.Equal(0, result.Count);
  }

  [Theory]
  [InlineData(7)]
  [InlineData(100)]
  public void AcceptsSingleWordAtValidLengthBoundaries(int length) {
    var detector = new FizzBuzzDetector();
    string input = new string('a', length);

    FizzBuzzResult result = detector.getOverlappings(input);

    Assert.Equal(input, result.OutputString);
    Assert.Equal(0, result.Count);
  }

  [Theory]
  [InlineData(6)]
  [InlineData(101)]
  public void ThrowsArgumentOutOfRangeExceptionForLengthJustOutsideBounds(int length) {
    var detector = new FizzBuzzDetector();
    string input = new string('a', length);

    Assert.Throws<ArgumentOutOfRangeException>(() => detector.getOverlappings(input));
  }

  [Fact]
  public void ThrowsArgumentNullExceptionForNullInput() {
    var detector = new FizzBuzzDetector();

    Assert.Throws<ArgumentNullException>(() => detector.getOverlappings(null!));
  }
}
