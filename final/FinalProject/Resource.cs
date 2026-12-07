class Resources
{
    private double _xValue;
    private double _yValue;
    private Unit _Attached;
    private Random _random = new Random();
    public Resources()
    {
        _xValue = _random.Next(-48, 49);
        _yValue = _random.Next(-48, 49);
    }
    public void LinkToUnit()
    {}
    public void CheckComplete()
    {}
    public int GetxValue()
    {
        return 0;
    }
    public int GetyValue()
    {
        return 0;
    }
}