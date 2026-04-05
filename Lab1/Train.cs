namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Train
{
    public double Speed { get; private set; }

    private double Acceleration { get; set; }

    private double Weight { get; }

    private double MaxForce { get; }

    private double Precision { get; }

    public Train(double mass, double maxForce, double precision)
    {
        Weight = mass > 0 ?
        mass : throw new ArgumentOutOfRangeException(nameof(mass), "Mass <= 0");

        MaxForce = maxForce > 0 ?
        maxForce : throw new ArgumentOutOfRangeException(nameof(maxForce), "maxForce <= 0");

        Precision = precision > 0 ?
        precision : throw new ArgumentOutOfRangeException(nameof(precision), "precision <= 0");
    }

    public Result<double> ApplyForce(double force)
    {
        if (force > MaxForce)
        {
            return Result<double>.Failure("Error: Applying Force > Train MaxForce");
        }

        Acceleration = force / Weight;

        return Result<double>.Success(0);
    }

    public Result<double> CalculateTimeToPassSegment(double distance)
    {
        if (Speed == 0 && Acceleration == 0)
        {
            return Result<double>.Failure("Error: Train Speed == 0 && Train Acceleration == 0");
        }

        double elapsedTime = 0;

        while (!(distance <= 0))
        {
            double resultingSpeed = Speed + (Acceleration * Precision);

            if (resultingSpeed <= 0)
            {
                return Result<double>.Failure("Error: Train resultingSpeed <= 0");
            }

            double elapsedDistance = resultingSpeed * Precision;

            distance -= elapsedDistance;
            Speed = resultingSpeed;
            elapsedTime += Precision;
        }

        return Result<double>.Success(elapsedTime);
    }

    public Result<double> CalculateTimeToPassSegment(double stationSpeedLimit, double congestionOn, double congestionOff)
    {
        if (Speed > stationSpeedLimit)
        {
            return Result<double>.Failure("Error: Train Speed > Station Speed Limit");
        }

        double elapsedTime = congestionOn + congestionOff;

        return Result<double>.Success(elapsedTime);
    }
}
