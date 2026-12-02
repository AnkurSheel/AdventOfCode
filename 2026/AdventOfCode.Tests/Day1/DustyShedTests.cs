using AdventOfCode.Day1;

using xUnitHelpers;

namespace AdventOfCode.Tests.Day1;

public class DustyShedTests
{
    private readonly DustyShed _dustyShed = new();

    [Theory]
    [JsonFileData(
        "Day1/testData.json",
        "Part1",
        typeof(List<int>),
        typeof(int))]
    public void MultiplyThreeMostCommonIdsReturnsExpectedProductForPart1(List<int> data, int expectedResult)
    {
        var result = _dustyShed.MultiplyThreeMostCommonIds(data);
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [JsonFileData(
        "Day1/testData.json",
        "Part2",
        typeof(List<int>),
        typeof(int))]
    public void MultiplyThreeLeastCommonIdsReturnsExpectedProductForPart2(List<int> data, int expectedResult)
    {
        var result = _dustyShed.MultiplyThreeLeastCommonIds(data);
        Assert.Equal(expectedResult, result);
    }
}