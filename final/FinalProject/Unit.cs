using System.ComponentModel;
using System.Globalization;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

class Unit
{
    private string _name;
    private int _armorClass;
    private Weapon _primaryWeapon;
    private int _attackNumber;
    private Unit _target;
    private int _distanceFromTarget;
    private int _speed;
    private int _health;
    private double _xValue;
    private List<double> _additionalSoldiersx;
    private double _yValue;
    private List<double> _additionalSoldiersy;
    private string _faction;
    private int _numberOfSoldiers;
    private int _size;
    private string _combatSide;

    public Unit(string name, int armorClass, Weapon primaryWeapon, int attackNumber, int speed, int health, string faction,
    int numberOfSoldiers, int size, string combateSide)
    {
        if (_combatSide == "West")
        {
            Random random = new Random();
            _xValue = random.Next(-24, -1);
            _yValue = random.Next(24, -24);
            for (_numberOfSoldiers)
            {
                _additionalSoldiersx.Add(_xValue);
                _xValue =
            }
        }
    }

}