abstract class Objective
{
    private int _size;
    private double _xValue;
    private double _yValue;

    public Objective(Game game)
    {}
    public double getxValue()
    {
        return _xValue;
    }

    public double getyValue()
    {
        return _yValue;
    }

    public void CheckUnitPlacement()
    {}

    public abstract int AssignPoints();
}