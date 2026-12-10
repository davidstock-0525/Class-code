class IceWarrior:Unit
{
    Weapon _weapon1 = new Weapon("Rifle", 3, 3, 3, false);
    Weapon _weapon2 =  new Weapon("Claw", 2, 0, 2, true);

    public IceWarrior(Game game, int cost):base("Ice Warrior", 12, 2, 3, 6, "Eolian", 5, 1, game, cost)
    {}

    public override string PickAttackType()
    {
        if(Getdistancetotarget(GetTarget()) < _weapon1.GetRange())
        {
            SetEquipped(_weapon2);
            return "Charge";
        }
        else
        {
            SetEquipped(_weapon1);
            return "fire";
        }
    }
}