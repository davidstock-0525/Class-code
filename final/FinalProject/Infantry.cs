using System.Diagnostics;

class Infantry:Unit
{
    Weapon _weapon1 = new Weapon("Rifle", 3, 12, 1, false);
    Weapon _weapon2 = new Weapon("Knife", 2, 0, 1, true);

    public Infantry(Game game, int cost):base("Infantry trooper", 10, 3, 6, 2, "Colalition", 5, 1, game, cost)
    {
        
    }

    public override string PickAttackType()
    {
        if (Getdistancetotarget(GetTarget()) == 0)
            {
            SetEquipped(_weapon2);
            return "Melee";
            }
        else
            {
            SetEquipped(_weapon1);
            return "ranged";
            }
    }
}