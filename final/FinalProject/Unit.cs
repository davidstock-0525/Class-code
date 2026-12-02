using System.ComponentModel;
using System.Globalization;
using System.Net.WebSockets;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;

class Unit
{
    private string _name;
    private int _armorClass;
    private Weapon _equpiedWeapon;
    private int _attackNumber;
    private Unit _target;
    private double _distanceFromTarget;
    
    private int _speed;
    private int _health;
    private double _xValue;
    private double _yValue;

    private string _faction;
    private int _numberOfSoldiers;
    private int _size;
    private string _combatSide;
    private Game _gameQuery;

    private Random _random = new Random();

    private string _army;

    public Unit(string name, int armorClass, Weapon primaryWeapon, int attackNumber, int speed, int health, string faction,
    int numberOfSoldiers, int size, string combatSide, double xValue, double yValue)
    {
        name = _name;
        armorClass = _armorClass;
        attackNumber = _attackNumber;
        speed = _speed;
        health = _health;
        xValue = _xValue;
        yValue = _yValue;
        combatSide = _combatSide;
        faction = _faction;
        size = _size;
    }

    int MakeAttack()
    {
        int Damage = 0;
        for(int i = _attackNumber*_numberOfSoldiers; i == 0; i--)
        {
            int result = _random.Next(1,21);
            if(result+_equpiedWeapon.GetDamage() > _target._armorClass)
            {
                Damage += 1;
            }

        }
        return Damage;
    }

    Double getxValue()
    {
        return _xValue;
    }

    public Double getyValue()
    {
        return _yValue;
    }

    public double Getdistance(Unit check)
    {
        double x = check.getxValue() - _xValue;
        double y = check.getyValue() - _yValue;
        return Math.Sqrt((x*x) + (y*y));
    }

    public void Picktarget()
    {
        List<Unit> options = [];
        if(_army == "army1")
        {
            foreach(Unit u in _gameQuery.GetArmy(_army))
            {
                if(Getdistance(u) < _speed*_equpiedWeapon.GetRange())
                {
                    options.Add(u);
                }
            }
        }
        int index = options.Count();
        int choice = _random.Next(0, index+1);
        _target = options[choice];
    }

   

}