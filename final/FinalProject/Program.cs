using System;

class Program
{
    static void Main(string[] args)
    {
        Game game = new Game();
        game.BuildArmyies();
        game.missionselect();

        while (game.gameOver() == false)
        {
            game.RunGame();
        }

        Console.WriteLine("Game finished.");
    }
}