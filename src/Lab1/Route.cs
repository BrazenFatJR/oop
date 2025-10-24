using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Route : IRoute
{
    private readonly IReadOnlyCollection<IRouteSegment> segments;
    private readonly double speedLimit;

    public Route(IReadOnlyCollection<IRouteSegment> segments, double speedLimit)
    {
        this.segments = segments;
        this.speedLimit = speedLimit;
    }

    public Success Traverse(ITrain train)
    {
        double totalElapsedTime = 0;

        foreach (IRouteSegment segment in segments)
        {
            Success segmentResult = segment.Traverse(train);

            if (segmentResult.IsFailure)
            {
                return segmentResult;
            }

            totalElapsedTime += segmentResult.Time;
        }

        if (train.Speed > speedLimit)
        {
            return new Success(totalElapsedTime, $"Скорость поезда ({train.Speed}) превышает лимит маршрута ({speedLimit})");
        }

        return new Success(totalElapsedTime);
    }
}
