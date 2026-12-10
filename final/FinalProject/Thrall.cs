class Thrall:Unit
{
    private Weapon _weapon1 = new Weapon("Claws", 1, 0, 1, true);

    public Thrall(Game game, int cost):base("Ice thrall", 12, 1, 2, 3, "Eloian", 10, 1, game, cost)
    {}

    public override string PickAttackType()
    {
        SetEquipped(_weapon1);
        return "Melee";
    }
}