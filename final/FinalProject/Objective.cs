using System.ComponentModel;
using System.Runtime.CompilerServices;
abstract class Objective
{
    private int _size;
    private double _xValue;
    private double _yValue;
    private Random _random = new Random();
    private Game _game;

    public Game GetGame()
    {
        return _game;
    }

    public Objective(Game game)
    {
        _xValue = _random.Next(-12, 13);
        _yValue = _random.Next(-12, 13);
        _size = 4;
        _game = game;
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

    public abstract void AssignPoints();
}