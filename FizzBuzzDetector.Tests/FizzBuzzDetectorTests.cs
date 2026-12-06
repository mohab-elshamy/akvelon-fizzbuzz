namespace FizzBuzzDetector.Tests;

public class FizzBuzzDetectorTests
{
    [Fact]
    public void AssignmentExample_ReplacesNineWordsAcrossFourLines()
    {
        var detector = new FizzBuzzDetector();
        const string input = "Mary had a little lamb\nLittle lamb, little lamb\n" +
                             "Mary had a little lamb\nIt's fleece was white as snow";
        const string expected = "Mary had Fizz little Buzz\nFizz lamb, little Fizz\n" +
                                "Buzz had Fizz little lamb\nFizzBuzz fleece was Fizz as Buzz";

        var result = detector.getOverlappings(input);

        Assert.Equal(expected, result.OutputString);
        Assert.Equal(9, result.Count);
    }

    [Fact]
    public void MixedSeparators_PreserveFormattingAndCountOnlyWords()
    {
        var detector = new FizzBuzzDetector();
        const string input = "v2  \t42,\r\n'Mohab'--it's/$99!";
        const string expected = "v2  \t42,\r\n'Fizz'--it's/$Buzz!";

        var result = detector.getOverlappings(input);

        Assert.Equal(expected, result.OutputString);
        Assert.Equal(2, result.Count);
    }

    [Theory]
    [InlineData("one two")]
    [InlineData("!? --\t\n'")]
    public void FewerThanThreeWords_ReturnsOriginalInputAndZeroCount(string input)
    {
        var detector = new FizzBuzzDetector();

        var result = detector.getOverlappings(input);

        Assert.Equal(input, result.OutputString);
        Assert.Equal(0, result.Count);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(100)]
    public void ValidLengthBoundaries_AcceptSingleWord(int length)
    {
        var detector = new FizzBuzzDetector();
        string input = new string('a', length);

        var result = detector.getOverlappings(input);

        Assert.Equal(input, result.OutputString);
        Assert.Equal(0, result.Count);
    }

    [Theory]
    [InlineData(6)]
    [InlineData(101)]
    public void LengthJustOutsideBounds_ThrowsArgumentOutOfRangeException(int length)
    {
        var detector = new FizzBuzzDetector();
        string input = new string('a', length);

        Assert.Throws<ArgumentOutOfRangeException>(() => detector.getOverlappings(input));
    }

    [Fact]
    public void NullInput_ThrowsArgumentNullException()
    {
        var detector = new FizzBuzzDetector();

        Assert.Throws<ArgumentNullException>(() => detector.getOverlappings(null!));
    }
}
