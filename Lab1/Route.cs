namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Route
{
    private readonly List<RouteSegment> _routeSegments;

    public IReadOnlyList<RouteSegment> RouteSegments => _routeSegments.AsReadOnly();

    private double RouteSpeedLimit { get; }

    public Route(IEnumerable<RouteSegment> routeSegments, double routeSpeedLimit)
    {
        _routeSegments = new List<RouteSegment>(routeSegments
        ?? throw new ArgumentNullException(nameof(routeSegments), "Error: Empty Route Segments"));

        RouteSpeedLimit = routeSpeedLimit;
    }

    public Result<double> Process(Train train)
    {
        double totalTime = 0;

        foreach (RouteSegment segment in RouteSegments)
        {
            Result<double> result = segment.ParseTrain(train);

            switch (result)
            {
                case Result<double>.SuccessResult success:
                    totalTime += success.Value;
                    break;
                case Result<double>.FailureResult failure:
                    return Result<double>.Failure(failure.Errorr ?? "Error: Unknown");
            }
        }

        return train.Speed > RouteSpeedLimit
        ? Result<double>.Failure("Error: Train speed > Route speed limit")
        : Result<double>.Success(totalTime);
    }
}
