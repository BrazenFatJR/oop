using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;

public class Station : IRouteSegment
{
    private readonly double speedLimit;
    private readonly double passengerLoadTime;

    public Station(double speedLimit, double passengerLoadTime)
    {
        this.speedLimit = speedLimit;
        this.passengerLoadTime = passengerLoadTime;
    }

    public Success Traverse(ITrain train)
    {
        if (train.Speed > speedLimit)
        {
            return new Success(0, $"Скорость поезда ({train.Speed}) превышает лимит станции ({speedLimit})");
        }

        double totalElapsedTime = passengerLoadTime;

        return new Success(totalElapsedTime);
    }
}
