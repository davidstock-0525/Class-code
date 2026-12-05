using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net.WebSockets;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Serialization;

abstract class Unit
{
    private string _name;
    private int _armorClass;
    private Weapon _equpiedWeapon;
    private int _attackNumber;
    private Unit _target;
    private double _distanceFromTarget;
    private double _distanceFromObjective;
    
    private int _speed;
    private int _damageTaken;
    private double _xValue;
    private double _yValue;

    private string _faction;
    private int _numberOfSoldiers;

    private int _healthperunit;
    private int _size;
    private string _combatSide;
    protected Game _gameQuery;

    private Random _random = new Random();

    private string _army;

    private string _action;
    private List<string> _actions = ["Attack", "Manuver", "Mission"];


    public Unit(string name, int armorClass, int healthperunit, int attackNumber, int speed, string faction,
    int numberOfSoldiers, int size)
    {
        name = _name;
        _healthperunit = healthperunit;
        armorClass = _armorClass;
        attackNumber = _attackNumber;
        speed = _speed;
        _damageTaken = 0;
        if(_army == "army1")
        {
            _combatSide = "left";
        }
        else _combatSide = "right";
        if(_combatSide == "left")
            _xValue = _random.Next(-24, 1);
        else
            _xValue = _random.Next(0, 25);
        _yValue = _random.Next(-49, 48);
        faction = _faction;
        size = _size;
    }

    int MakeAttack(Unit PoorSop)
    {
        int Damage = 0;
        for(int i = _attackNumber*_numberOfSoldiers; i == 0; i--)
        {
            int result = _random.Next(1,21);
            if(result+_equpiedWeapon.GetDamage() > PoorSop._armorClass)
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

    public Unit GetTarget()
    {
        return _target;
    }

    public double Getdistancetotarget(Unit check)
    {
        double x = check.getxValue() - _xValue;
        double y = check.getyValue() - _yValue;
        return Math.Sqrt((x*x) + (y*y));
    }

    public double GetDistanceToMission(Objective check)
    {
        double x = check.getxValue()-_xValue;
        double y = check.getyValue()-_yValue;
        return Math.Sqrt((x*x)+(y*y));
    }


    public void Picktarget(List<Unit> enemy)
    {
        int index = enemy.Count();
        int choice = _random.Next(0, index+1);
        _target = enemy[choice];
    }

    public void MoveTowardsTarget(double speed)
    {
        double distance = Getdistancetotarget(_target);

        if (distance == 0)
        {
            return;
        }

        double xDistance = _target.getxValue() - _xValue;
        double yDistance = _target.getyValue() - _yValue;

        double movementPercentage = Math.Min(speed / distance, 1.0);

        double xMovement = xDistance * movementPercentage;
        double yMovement = yDistance * movementPercentage;

        _xValue += xMovement;
        _yValue += yMovement;
    } 

    public void MoveTowardsMission(double speed)
    {
        double distance = GetDistanceToMission(_gameQuery.ObjectiveQuery());

        if (distance == 0)
        {
            return;
        }

        double xDistance = _target.getxValue() - _xValue;
        double yDistance = _target.getyValue() - _yValue;

        double movementPercentage = Math.Min(speed / distance, 1.0);

        double xMovement = xDistance * movementPercentage;
        double yMovement = yDistance * movementPercentage;

        _xValue += xMovement;
        _yValue += yMovement;
    }  

    public void PickAction()
    {
        if(_action == null)
        {
           int choice = _random.Next(0,4); 
           _action = _actions[choice];
        }
        else if(_action == "attack")
        {
            Picktarget(_gameQuery.GetArmy(_army));
            MoveTowardsTarget(_speed);
        }
        else if(_action == "mission")
        {
            if(GetDistanceToMission(_gameQuery.ObjectiveQuery()) == 0)
            {
                return;
            }
            else
            {
                MoveTowardsMission(_speed);
            }
        }
        else
        {
            if(_army == "army1")
            {
                _xValue = _xValue - _speed;
            }
            else
            {
                _xValue = _xValue + _speed;
            }
        }
    }
    public void AttackOfOpertunity()
    {
        List<Unit> options = [];
            foreach(Unit u in _gameQuery.GetArmy(_army))
            {
                if(Getdistancetotarget(u) < _equpiedWeapon.GetRange())
                {
                    options.Add(u);
                }
            }
        int index = options.Count();
        int choice = _random.Next(0, index+1);
        MakeAttack(options[choice]);
    }

    public bool CheckSafeMove()
    {
        bool Safe = true;
        foreach(Unit u in _gameQuery.GetArmy(_army))
        {
            double check = u.Getdistancetotarget(u);
            if(check == 0)
            {
                Safe =  false;
            }
        }
        return Safe;
    }

    public void LoseSoldier()
    {
        _numberOfSoldiers--;
    }

    public void takedamage(int Damage)
    {
        for (int i = 0; i < Damage; i++)
{
    _damageTaken++;

    if (_damageTaken == _healthperunit)
    {
        LoseSoldier();
        _damageTaken = 0;
    }
}
    }


    public void SetEquipped(Weapon weapon)
    {
        _equpiedWeapon = weapon;
    }

    public abstract string PickAttackType();

    public string GetAction()
    {
        return _action;
    }

    public bool CheckAllUnits()
    {
        bool touch = false;
        foreach(Unit u in _gameQuery.GetArmy(_army))
        {
            double check = u.Getdistancetotarget(u);
            if(check == 0)
            {
               touch = true;
            }
        }
        return touch;
    }

    public double GetSpeed()
    {
        return _speed;
    }

    


}