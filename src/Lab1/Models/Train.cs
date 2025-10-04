namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public class Train : ITrain
{
    private readonly TrainSpecifications specs;
    private double speed;
    private double acceleration;

    public Train(TrainSpecifications specifications)
    {
        this.specs = specifications;
        speed = 0;
        acceleration = 0;
    }

    public double Mass => specs.Mass;

    public double MaxForce => specs.MaxForce;

    public double Precision => specs.Precision;

    public double Speed => speed;

    public double Acceleration => acceleration;

    public Success ApplyForce(double force)
    {
        if (Math.Abs(force) > MaxForce)
        {
            return new Success(0, "Приложенная сила превышает максимально допустимую");
        }

        acceleration = force / Mass;
        return new Success(0);
    }

    public Success TravelDistance(double distance)
    {
        if (distance <= 0)
        {
            return new Success(0);
        }

        double distanceRemaining = distance;
        double elapsedTime = 0;

        while (distanceRemaining > 0)
        {
            if (speed == 0 && acceleration == 0)
            {
                return new Success(0, "Поезд не может пройти расстояние без скорости и ускорения");
            }

            double newSpeed = speed + (acceleration * Precision);

            if (newSpeed < 0)
            {
                return new Success(0, "Скорость поезда стала отрицательной");
            }

            double distanceTraveled = newSpeed * Precision;

            distanceRemaining -= distanceTraveled;
            speed = newSpeed;
            elapsedTime += Precision;
        }

        return new Success(elapsedTime);
    }

    public void ResetAcceleration()
    {
        acceleration = 0;
    }
}
