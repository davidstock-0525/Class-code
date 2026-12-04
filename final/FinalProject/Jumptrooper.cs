class Jumpwarrior:Unit
{
    Weapon _weapon1 = new Weapon("Sword", 1, 0, 3, true);
    Weapon _weapon2 = new Weapon("Pistol", 2, 6, 1, false);

    public Jumpwarrior():base("Jumpwarrior", 12, 2, 3, 12, "Coalition", 5, 1)
    {
    }

    public override string pickAttackType()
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
}