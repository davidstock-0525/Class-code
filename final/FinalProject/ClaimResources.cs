using System.Diagnostics.Contracts;
using System.Runtime.Versioning;

class ClaimResources:Objective
{
    private List<Resources> _resources;

    public ClaimResources(Game game, string name):base(game, name)
    {}

    public override void AssignPoints()
    {
        int PointsEarned = 0;
        foreach (Resources r in _resources)
        {
            if(r.GetxValue() == getxValue() & r.GetyValue() == getyValue())
            {
                PointsEarned += 5;
            }
        }
        GetGame().UpdatePointsArmy1(5);
    }
}