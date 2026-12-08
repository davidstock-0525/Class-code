using System.ComponentModel;
using System.Runtime.CompilerServices;
abstract class Objective
{
    private string _name;
    private int _size;
    private double _xValue;
    private double _yValue;
    private Random _random = new Random();
    private Game _game;

    public Game GetGame()
    {
        return _game;
    }
    public string GetName()
    {
        return _name;
    }

    public Objective(Game game, string name)
    {
        _xValue = _random.Next(-12, 13);
        _yValue = _random.Next(-12, 13);
        _size = 4;
        _game = game;
        _name = name;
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