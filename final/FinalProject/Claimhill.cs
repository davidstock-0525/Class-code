class ClaimHill:Objective
{
    public ClaimHill(Game game, string name):base(game, name)
    {}

    public override void AssignPoints()
    {
        int Points1 = 0;
        foreach(Unit u in GetGame().GetArmy("army1"))
        {
            if(u.getxValue() == getxValue() && u.getyValue() == getyValue())
            {
                Points1 += (u.GetSoldiers() * u.GetHealthperUnit() - u.GetDamageTaken());
            }
        }
        int Points2 = 0;
        foreach(Unit u in GetGame().GetArmy("army2"))
        {
            if(u.getxValue() == getxValue() && u.getyValue() == getyValue())
            {
                Points2 += (u.GetSoldiers() * u.GetHealthperUnit() - u.GetDamageTaken());
            }
        }
        if(Points1 > Points2)
        {
            GetGame().UpdatePointsArmy1(Points1);
            Console.WriteLine($"{GetGame().GetFaction1()} score");
            Thread.Sleep(3000); 
        } 
        else if(Points2 > Points1)
        {
            GetGame().UpdatePointsArmy2(Points2);
            Console.WriteLine($"{GetGame().GetFaction2()} score");
            Thread.Sleep(3000);
        }
        else
        {
            GetGame().UpdatePointsArmy1(0);
        }
    }
}