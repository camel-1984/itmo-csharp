namespace Itmo.ObjectOrientedProgramming.Lab1;

public class RegularMagnetic : RouteSegment
{
    public RegularMagnetic(double length)
    {
        Length = length;
    }

    public override Result<double> ParseTrain(Train train)
    {
        train.ApplyForce(0);
        return train.CalculateTimeToPassSegment(Length);
    }
}
