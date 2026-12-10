class Jumpwarrior:Unit
{
    Weapon _weapon1 = new Weapon("Sword", 1, 0, 3, true);
    Weapon _weapon2 = new Weapon("Pistol", 2, 6, 1, false);

    public Jumpwarrior(Game game, int cost):base("Jumpwarrior", 12, 2, 3, 12, "Coalition", 5, 1, game, cost)
    {
    }

    public override string PickAttackType()
    {
        if(GetAction() == "Mission" || CheckAllUnits() == true)
        {
            SetEquipped(_weapon1);
            return "melee";
        }
        else
        {
            SetEquipped(_weapon2);
            return "ranged";
        }
    }

    public void jump()
    {
        if(GetAction() == "mission" & GetDistanceToMission(_gameQuery.ObjectiveQuery()) <= 6)
            MoveTowardsMission(6);
        else if(GetAction() == "attack" & Getdistancetotarget(GetTarget()) <= 6)
            MoveTowardsTarget(6);
    }
}