using System.Collections;
using System.Runtime.CompilerServices;

class Game
{
    private List<Unit> _army1 = new List<Unit>();
    private int _army1health;
    private int _army2health;
    private List<Unit> _army2 = new List<Unit>();
    private string _unit1Faction;
    private string _unit2Faction;
    private List<Unit> _eolians;
    private List<Unit> _coalition;
    private Random _random = new Random();
    private bool _gameOver = false;
    private int _army1points;
    private int _army2points;
    private List<Cover> _cover;
    private List<Objective> _missionselect;


    private Objective _mission;
    public Game()
    {}

    public bool gameOver()
    {
        return _gameOver;
    }

    public void missionselect()
    {
        int choice = _random.Next(0,2);
        _missionselect = [new ClaimHill(this, "Take and hold"), new ClaimResources(this, "Resource Grab")];
        _mission = _missionselect[0];
        Console.WriteLine($"The mission is {_mission.GetName()}");
        Thread.Sleep(3);
    }
   
    public void BuildArmyies()
    {
        _army1.Clear();
        _army2.Clear();

        _army1health = 0;
        _army2health = 0;

        _coalition = [new Infantry(this), new Jumpwarrior(this), new Sniper(this)];
        _eolians = [new Thrall(this), new Eolian(this), new IceWarrior(this)];

        int choice = 1;

        switch (choice)
        {
            case 1:
                _unit1Faction = "eolians";

                for (int i = 0; i < 10; i++)
                {
                    _army1.Add(new Thrall(this));
                    _army1health++;
                }
                break;

            case 2:
                _unit1Faction = "Coalition";

                for (int i = 0; i < 5; i++)
                {
                    choice = _random.Next(0, 2);

                    if (choice == 0)
                        _army1.Add(new Infantry(this));
                    else
                        _army1.Add(new Jumpwarrior(this));

                    _army1health++;
                }
                break;
        }

        switch (_unit1Faction)
        {
            case "eolians":
                _unit2Faction = "Coalition";

                for (int i = 0; i < 5; i++)
                {
                    choice = _random.Next(0, 2);

                    if (choice == 0)
                        _army2.Add(new Infantry(this));
                    else
                        _army2.Add(new Jumpwarrior(this));

                    _army2health++;
                }
                break;

            case "Coalition":
                _unit2Faction = "eolians";

                for (int i = 0; i < 10; i++)
                {
                    _army2.Add(new Thrall(this));
                    _army2health++;
                }
                break;
        }
        foreach (Unit u in _army1)
        {
            u.SetArmy("army1");
        }

        foreach (Unit u in _army2)
        {
            u.SetArmy("army2");
        }
    }

    
    public List<Unit> GetArmy(string Army)
    {
        if(Army == "army1")
        return _army2;
        else
        return _army1;
    }

    public Objective ObjectiveQuery()
    {
        return _mission;
    }

    
    
    public void RunGame()
    {
        missionselect();
        for (int i = _army1.Count - 1; i >= 0; i--)
        {
            Unit active = _army1[i];

            if (active.IsDead() <= 0)
            {
                _army1.RemoveAt(i);
                _army1health -= 1;
                Console.WriteLine($"{active.GetName()} has fallen");
                Thread.Sleep(3);
            }
            else
            {
                active.PickAction();
            }

        }

        if (_army1health <= 0)
        {
            Console.WriteLine($"{_unit2Faction} wins by kills");
            _gameOver = true;
            return;
        }

        for (int i = _army2.Count - 1; i >= 0; i--)
        {
            Unit active = _army2[i];

            if (active.IsDead() <= 0)
            {
                _army2.RemoveAt(i);
                _army2health -= 1;
            }
            else
            {
                active.PickAction();
            }
        }

        if (_army2health <= 0)
        {
            Console.WriteLine($"{_unit1Faction} wins by kills");
            _gameOver = true;
            return;
        }
        for(int i = 0; i < 5; i++)
        {
            _mission.AssignPoints();
        }
        if(_army1points > _army2points)
        {
            Console.WriteLine($"{_unit1Faction} wins by points");
            _gameOver = true;
        }
        else if (_army2points > _army1points)
        {
            Console.WriteLine($"{_unit2Faction} wins by points");
            _gameOver = true;
        }
    }
    public void UpdatePointsArmy1(int points)
    {
        _army1points += points;
    }

    public void UpdatePointsArmy2(int points)
    {
        _army2points += points;
    }

    public string GetFaction1()
    {
        return _unit1Faction;
    }
    public string GetFaction2()
    {
        return _unit2Faction;
    }
}