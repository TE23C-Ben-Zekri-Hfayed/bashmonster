using System;

namespace BashAMonster
{
    class Program
    {
        static void Main(string[] args)
        {
            Paladin player = new Paladin("Spartan");
            Monster enemy = new Monster("Goomba", 20);

            Console.WriteLine($"{enemy.Name} starts with {enemy.Health} HP.");

            enemy.Health -= 5;
            Console.WriteLine($"{player.Name} hits {enemy.Name}! Now it has {enemy.Health} HP.");

            Console.WriteLine("Press ENTER to exit...");
            Console.ReadLine(); // <--- detta gör att fönstret väntar
        }
    }
}
