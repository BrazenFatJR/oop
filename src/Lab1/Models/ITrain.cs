namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public interface ITrain
{
    double Speed { get; }

    Success ApplyForce(double force);

    Success TravelDistance(double distance);

    void ResetAcceleration();
}
