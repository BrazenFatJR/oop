using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class RegularPath : IRouteSegment
{
    private readonly double distance;

    public RegularPath(double distance)
    {
        this.distance = distance;
    }

    public Success Traverse(ITrain train)
    {
        return train.TravelDistance(distance);
    }
}
