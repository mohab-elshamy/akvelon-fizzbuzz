using FizzBuzzDetector;

var detector = new FizzBuzzDetector.FizzBuzzDetector();

try
{
    FizzBuzzResult result = detector.getOverlappings(Console.In.ReadToEnd());
    Console.WriteLine(result.OutputString);
    Console.WriteLine($"count: {result.Count}");
    return 0;
}
catch (ArgumentException exception)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}
