class Weapon
{
    private string _name;
    private int _damage;
    private int _range;
    private int _attackModifier;
    private bool _isMelee;

    public Weapon(string name, int damage, int range, int attackmodifier, bool isMelee)
    {
        _name = name;
        _damage = damage;
        _range = range;
        _attackModifier = attackmodifier;
        _isMelee = isMelee;
    }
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
