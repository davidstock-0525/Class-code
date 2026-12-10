class Sniper:Unit
{
    Weapon _weapon1 = new Weapon("Sniper", 4, 24, 4, false);
    Weapon _weapon2 = new Weapon("Large pistol", 2, 3, 2, false);

    public Sniper(Game game, int cost):base("Sniper", 8, 2, 1, 3, "coalition", 1, 1, game, cost)
    {}
    

    public override string PickAttackType()
    {
        if(CheckAllUnits() == true)
        {
            SetEquipped(_weapon2);
            return "far";
        }
        else
        {
            SetEquipped(_weapon1);
            return "Close";
        }
        
    }

}