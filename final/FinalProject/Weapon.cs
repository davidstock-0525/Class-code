class Weapon
{
    private string _name;
    private int _damage;
    private int _range;
    private int _attackModifier;
    private bool _isMelee;

    public int GetDamage()
    {
        return _damage;
    }

    public int GetRange()
    {
        return _range;
    }

    public bool GetMelee()
    {
        return _isMelee;
    }

    public int GetModifier()
    {
        return _attackModifier;
    }
}
