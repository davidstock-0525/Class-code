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
    private int _army1cost;
    private int _army2cost;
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
        Thread.Sleep(3000);
    }
   
    
    public void BuildArmyies()
    {
        _army1.Clear();
        _army2.Clear();

        _army1health = 0;
        _army2health = 0;

        _army1cost = 0;
        _army2cost = 0;

        _coalition = [
            new Infantry(this, 10),
            new Jumpwarrior(this, 10),
            new Sniper(this, 10)
        ];

        _eolians = [
            new Thrall(this, 10),
            new Eolian(this, 10),
            new IceWarrior(this, 10)
        ];

        // Randomly select factions
        int choice = _random.Next(0, 2);

        if (choice == 0)
        {
            _unit1Faction = "eolians";
            _unit2Faction = "Coalition";
        }
        else
        {
            _unit1Faction = "Coalition";
            _unit2Faction = "eolians";
        }

        // Build Army 1
        List<Unit> army1Types =
            _unit1Faction == "eolians" ? _eolians : _coalition;

        while (true)
        {
            int unitChoice = _random.Next(0, army1Types.Count);

            // Create a new instance of the selected unit type
            Unit selectedUnit = army1Types[unitChoice];

            int cost = selectedUnit.GetPointValue();

            if (_army1cost + cost > 100)
                break;

            // Add a new unit of the selected type
            Unit newUnit = (Unit)Activator.CreateInstance(
                selectedUnit.GetType(), this, 10
            );

            _army1.Add(newUnit);
            _army1cost += cost;
            _army1health++;
        }

        // Build Army 2
        List<Unit> army2Types =
            _unit2Faction == "eolians" ? _eolians : _coalition;

        while (true)
        {
            int unitChoice = _random.Next(0, army2Types.Count);

            Unit selectedUnit = army2Types[unitChoice];

            int cost = selectedUnit.GetPointValue();

            if (_army2cost + cost > 100)
                break;

            Unit newUnit = (Unit)Activator.CreateInstance(
                selectedUnit.GetType(), this, 10
            );

            _army2.Add(newUnit);
            _army2cost += cost;
            _army2health++;
        }

        foreach (Unit u in _army1)
            u.SetArmy("army1");

        foreach (Unit u in _army2)
            u.SetArmy("army2");
    }

    public void PrintArmyCost()
    {
        Console.WriteLine(_army1cost);
        Console.WriteLine(_army2cost);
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
        for (int i = _army1.Count - 1; i >= 0; i--)
        {
            Unit active = _army1[i];

            if (active.IsDead() <= 0)
            {
                _army1.RemoveAt(i);
                _army1health -= 1;
                Console.WriteLine($"{active.GetName()} has fallen");
                Thread.Sleep(3000);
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
        _mission.AssignPoints();
        
        if(_army1points >= 100)
        {
            Console.WriteLine($"{_unit1Faction} wins by points");
            _gameOver = true;
        }
        else if (_army2points >= 100)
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