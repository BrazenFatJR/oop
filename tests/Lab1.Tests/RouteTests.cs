using Itmo.ObjectOrientedProgramming.Lab1.Models;
using Itmo.ObjectOrientedProgramming.Lab1.RouteSegments;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class RouteTests
{
    private const double TrainMass = 1000.0;
    private const double TrainMaxForce = 10000.0;
    private const double TrainPrecision = 0.01;

    [Fact]
    public void EnergyPathAcceleratingShouldSucceed()
    {
        const double routeSpeedLimit = 100.0;
        const double pathDistance = 1000.0;
        const double acceleratingForce = 5000.0;

        var trainSpecs = new TrainSpecifications(TrainMass, TrainMaxForce, TrainPrecision);
        var train = new Train(trainSpecs);
        var route = new Itmo.ObjectOrientedProgramming.Lab1.Route(
            new IRouteSegment[]
            {
                new EnergyPath(pathDistance, acceleratingForce),
                new RegularPath(pathDistance),
            },
            routeSpeedLimit);

        Success result = route.Traverse(train);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void EnergyPathExceedingSpeedLimitShouldFail()
    {
        const double routeSpeedLimit = 50.0;
        const double pathDistance = 1000.0;
        const double acceleratingForce = 5000.0;

        var trainSpecs = new TrainSpecifications(TrainMass, TrainMaxForce, TrainPrecision);
        var train = new Train(trainSpecs);
        var route = new Itmo.ObjectOrientedProgramming.Lab1.Route(
            new IRouteSegment[]
            {
                new EnergyPath(pathDistance, acceleratingForce),
                new RegularPath(pathDistance),
            },
            routeSpeedLimit);

        Result result = route.Traverse(train);

        Assert.True(result.IsFailure);
    }

    [Fact]
    public void EnergyPathWithStationShouldSucceed()
    {
        const double routeSpeedLimit = 100.0;
        const double stationSpeedLimit = 80.0;
        const double pathDistance = 500.0;
        const double acceleratingForce = 4000.0;
        const double passengerLoadTime = 10.0;

        var trainSpecs = new TrainSpecifications(TrainMass, TrainMaxForce, TrainPrecision);
        var train = new Train(trainSpecs);
        var route = new Itmo.ObjectOrientedProgramming.Lab1.Route(
            new IRouteSegment[]
            {
                new EnergyPath(pathDistance, acceleratingForce),
                new RegularPath(pathDistance),
                new Station(stationSpeedLimit, passengerLoadTime),
                new RegularPath(pathDistance),
            },
            routeSpeedLimit);

        Success result = route.Traverse(train);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void EnergyPathExceedingStationLimitShouldFail()
    {
        const double routeSpeedLimit = 100.0;
        const double stationSpeedLimit = 30.0;
        const double pathDistance = 1000.0;
        const double acceleratingForce = 5000.0;
        const double passengerLoadTime = 10.0;

        var trainSpecs = new TrainSpecifications(TrainMass, TrainMaxForce, TrainPrecision);
        var train = new Train(trainSpecs);
        var route = new Itmo.ObjectOrientedProgramming.Lab1.Route(
            new IRouteSegment[]
            {
                new EnergyPath(pathDistance, acceleratingForce),
                new Station(stationSpeedLimit, passengerLoadTime),
                new RegularPath(pathDistance),
            },
            routeSpeedLimit);

        Result result = route.Traverse(train);

        Assert.True(result.IsFailure);
    }

    [Fact]
    public void SpeedExceedsRouteLimitShouldFail()
    {
        const double routeSpeedLimit = 60.0;
        const double stationSpeedLimit = 80.0;
        const double pathDistance = 800.0;
        const double acceleratingForce = 4500.0;
        const double passengerLoadTime = 10.0;

        var trainSpecs = new TrainSpecifications(TrainMass, TrainMaxForce, TrainPrecision);
        var train = new Train(trainSpecs);
        var route = new Itmo.ObjectOrientedProgramming.Lab1.Route(
            new IRouteSegment[]
            {
                new EnergyPath(pathDistance, acceleratingForce),
                new RegularPath(pathDistance),
                new Station(stationSpeedLimit, passengerLoadTime),
                new RegularPath(pathDistance),
            },
            routeSpeedLimit);

        Result result = route.Traverse(train);

        Assert.True(result.IsFailure);
    }

    [Fact]
    public void ComplexRouteShouldSucceed()
    {
        const double routeSpeedLimit = 80.0;
        const double stationSpeedLimit = 60.0;
        const double pathDistance = 500.0;
        const double acceleratingForce = 5000.0;
        const double deceleratingForce = -2000.0;
        const double passengerLoadTime = 10.0;

        var trainSpecs = new TrainSpecifications(TrainMass, TrainMaxForce, TrainPrecision);
        var train = new Train(trainSpecs);
        var route = new Itmo.ObjectOrientedProgramming.Lab1.Route(
            new IRouteSegment[]
            {
                new EnergyPath(pathDistance, acceleratingForce),
                new RegularPath(pathDistance),
                new EnergyPath(pathDistance, deceleratingForce),
                new Station(stationSpeedLimit, passengerLoadTime),
                new RegularPath(pathDistance),
                new EnergyPath(pathDistance, acceleratingForce),
                new RegularPath(pathDistance),
                new EnergyPath(pathDistance, deceleratingForce),
            },
            routeSpeedLimit);

        Success result = route.Traverse(train);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void RegularPathWithoutAccelerationShouldFail()
    {
        const double routeSpeedLimit = 100.0;
        const double pathDistance = 1000.0;

        var trainSpecs = new TrainSpecifications(TrainMass, TrainMaxForce, TrainPrecision);
        var train = new Train(trainSpecs);
        var route = new Itmo.ObjectOrientedProgramming.Lab1.Route(
            new IRouteSegment[]
            {
                new RegularPath(pathDistance),
            },
            routeSpeedLimit);

        Result result = route.Traverse(train);

        Assert.True(result.IsFailure);
    }

    [Fact]
    public void NegativeSpeedShouldFail()
    {
        const double routeSpeedLimit = 100.0;
        const double pathDistance = 500.0;
        const double acceleratingForce = 3000.0;
        const double strongDeceleratingForce = -6000.0;

        var trainSpecs = new TrainSpecifications(TrainMass, TrainMaxForce, TrainPrecision);
        var train = new Train(trainSpecs);
        var route = new Itmo.ObjectOrientedProgramming.Lab1.Route(
            new IRouteSegment[]
            {
                new EnergyPath(pathDistance, acceleratingForce),
                new EnergyPath(pathDistance, strongDeceleratingForce),
            },
            routeSpeedLimit);

        Result result = route.Traverse(train);

        Assert.True(result.IsFailure);
    }
}

