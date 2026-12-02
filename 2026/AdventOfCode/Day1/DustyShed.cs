namespace AdventOfCode.Day1;

public class DustyShed
{
    public long MultiplyThreeMostCommonIds(List<int> data)
    {
        var ids = data.GroupBy(id => id)
            .OrderByDescending(group => group.Count())
            .Take(3)
            .Select(group => group.Key)
            .ToArray();

        return (long)ids[0] * ids[1] * ids[2];
    }
    
    public long MultiplyThreeLeastCommonIds(List<int> data)
    {
        var ids = data.GroupBy(id => id)
            .OrderBy(group => group.Count())
            .Take(3)
            .Select(group => group.Key)
            .ToArray();

        return (long)ids[0] * ids[1] * ids[2];
    }
}
