using AdventOfCode.Day2;

using xUnitHelpers;

namespace AdventOfCode.Tests.Day1;

public class FulminatingFarmlandTests
{
    private readonly FulminatingFarmland _fulminatingFarmland = new();

    [Theory]
    [JsonFileData(
        "Day2/testData.json",
        "Part1",
        typeof(string),
        typeof(int))]
    public void GetTotalDistanceTraveledReturnsExpectedDistanceForPart1(string data, int expectedResult)
    {
        var result = _fulminatingFarmland.GetTotalDistanceTraveled(data);
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [JsonFileData(
        "Day2/testData.json",
        "Part2",
        typeof(string),
        typeof(int))]
    public void GetMaximumRearrangedDistanceReturnsExpectedDistanceForPart2(string data, int expectedResult)
    {
        var result = _fulminatingFarmland.GetMaximumRearrangedDistance(data);
        Assert.Equal(expectedResult, result);
    }
}
