class Game
{
    private List<Unit> _army1;
    private List<Unit> _army2;
    private string _unit1Faction;
    private string _unit2Faction;

    private Objective _mission;

    public List<Unit> GetArmy(string Army)
    {
        if(Army == "army1")
        return _army1;
        else
        return _army2;
    }

    public Objective ObjectiveQuery()
    {
        return _mission;
    }

    

}