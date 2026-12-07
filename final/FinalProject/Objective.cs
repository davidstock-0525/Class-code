using System.ComponentModel;

abstract class Objective
{
    private int _size;
    private double _xValue;
    private double _yValue;
    private Random _random = new Random();

    public Objective(Game game)
    {
        _xValue = _random.Next(-12, 13);
        _yValue = _random.Next(-12, 13);
        _size = 4;
    }
    public double getxValue()
    {
        return _xValue;
    }

    public double getyValue()
    {
        return _yValue;
    }
    public int GetSize()
    {
        return  _size;
    }

    public void CheckUnitPlacement()
    {}

    public abstract void AssignPoints();
}