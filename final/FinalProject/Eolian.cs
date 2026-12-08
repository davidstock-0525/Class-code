class Eolian:Unit
{
    Weapon _weapon1 = new Weapon("One shot", 3, 12, 2, false);
    Weapon _weapon2 = new Weapon("Claw", 3, 0, 4, true);
    
    public Eolian(Game game):base("Eolian", 2, 4, 3, 6, "Eolian", 3, 2, game)
    {}

    public void RileUp()
    {
        SetSpeed(12);
        _weapon2.SetDamage(5);
        SetEquipped(_weapon2);
    }

    public override string PickAttackType()
    {
        return "String";
    }
}
        
    
    