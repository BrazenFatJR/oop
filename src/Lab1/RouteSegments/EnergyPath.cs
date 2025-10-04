using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class EnergyPath : IRouteSegment
{
    private readonly double distance;
    private readonly double force;

    public EnergyPath(double distance, double force)
    {
        this.distance = distance;
        this.force = force;
    }

    public Success Traverse(ITrain train)
    {
        Success forceApplicationResult = train.ApplyForce(force);
        if (forceApplicationResult.IsFailure)
        {
            return forceApplicationResult;
        }

        Success distanceTravelResult = train.TravelDistance(distance);

        train.ResetAcceleration();

        return distanceTravelResult;
    }
}
