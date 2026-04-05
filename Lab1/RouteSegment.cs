namespace Itmo.ObjectOrientedProgramming.Lab1;

public abstract class RouteSegment
{
    public double Length { get; init; }

    public abstract Result<double> ParseTrain(Train train);
}
