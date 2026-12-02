namespace AdventOfCode.Day2;

public class FulminatingFarmland
{
    private const string Waypoints = "roygbv";

    public int GetTotalDistanceTraveled(string path)
    {
        var distance = 0;
        var currentWaypointIndex = 0;
        var previousWaypoint = Waypoints[0];
        foreach (var waypoint in path)
        {
            if (waypoint == previousWaypoint)
            {
                distance += Waypoints.Length;
            }
            else
            {
                while (waypoint != Waypoints[currentWaypointIndex])
                {
                    currentWaypointIndex = (currentWaypointIndex + 1) % Waypoints.Length;
                    distance++;
                }
                previousWaypoint = waypoint;
            }
        }
        return distance;
    }

    public int GetMaximumRearrangedDistance(string path)
    {
        var counts = new Dictionary<char, int>();
        foreach (var waypoint in Waypoints)
        {
            counts[waypoint] = 0;
        }
        foreach (var waypoint in path)
        {
            counts[waypoint]++;
        }
        var rearrangedPath = "";
        var order = "rvbgyo";
        
        foreach (var waypoint in order)
        {
            rearrangedPath += new string(waypoint, counts[waypoint]);
        }

        return GetTotalDistanceTraveled(rearrangedPath);
    }
}
