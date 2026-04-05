namespace Itmo.ObjectOrientedProgramming.Lab1;

public class Station : RouteSegment
{
    private double CongestionOn { get; }

    private double CongestionOff { get; }

    private double StationSpeedLimit { get; }

    public Station(double stationSpeedLimit, double congestionOn, double congestionOff)
    {
        StationSpeedLimit = stationSpeedLimit;
        CongestionOn = congestionOn;
        CongestionOff = congestionOff;
    }

    public override Result<double> ParseTrain(Train train)
    {
        return train.CalculateTimeToPassSegment(StationSpeedLimit, CongestionOn, CongestionOff);
    }
}
