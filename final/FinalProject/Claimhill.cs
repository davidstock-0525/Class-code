class ClaimHill:Objective
{
    private Game _game;
    public ClaimHill(Game game):base(game)
    {}

    public override void AssignPoints()
    {
        CheckUnitPlacement();
        int Points1 = 0;
        foreach(Unit u in _game.GetArmy("Army1"))
        {
            if(u.getxValue() == getxValue() & u.getyValue() == getyValue())
            {
                Points1 += (u.GetSoldiers() * u.GetHealthperUnit() + u.GetDamageTaken());
            }
        }
        int Points2 = 0;
        foreach(Unit u in _game.GetArmy("Army2"))
        {
            if(u.getxValue() == getxValue() & u.getyValue() == getyValue())
            {
                Points2 += (u.GetSoldiers() * u.GetHealthperUnit() + u.GetDamageTaken());
            }
        }
        if(Points1 > Points2)
        {
            _game.UpdatePointsArmy1(Points1);
        } 
        else
        {
            _game.UpdatePointsArmy2(Points2);
        }
    }
}