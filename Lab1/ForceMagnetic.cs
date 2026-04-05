namespace Itmo.ObjectOrientedProgramming.Lab1;

public class ForceMagnetic : RouteSegment
{
    private double Force { get; }

    public ForceMagnetic(double length, double force)
    {
        Length = length;
        Force = force;
    }

    public override Result<double> ParseTrain(Train train)
    {
        train.ApplyForce(Force);
        return train.CalculateTimeToPassSegment(Length);
    }
}
