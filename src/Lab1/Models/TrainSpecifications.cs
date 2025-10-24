namespace Itmo.ObjectOrientedProgramming.Lab1.Models;

public class TrainSpecifications
{
    public double Mass { get; }

    public double MaxForce { get; }

    public double Precision { get; }

    public TrainSpecifications(double mass, double maxForce, double precision)
    {
        if (mass <= 0)
            throw new ArgumentException("Масса должна быть положительной", nameof(mass));

        if (maxForce <= 0)
            throw new ArgumentException("Максимальная сила должна быть положительной", nameof(maxForce));

        if (precision <= 0)
            throw new ArgumentException("Точность должна быть положительной", nameof(precision));

        Mass = mass;
        MaxForce = maxForce;
        Precision = precision;
    }
}
