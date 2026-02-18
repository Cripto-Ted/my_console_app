using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace XYZ
{

    public enum AttackType
    {
        Damage,
        Self,
        Heal
    }

    public class Program
    {
        static Random rnd = new Random();
        static int wins = 0;

        public static void Main(string[] args)
        {
            Console.Write("Введите ваш ник: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name) || name == "None")
                name = "player" + rnd.Next(1000, 9999).ToString();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Добро пожаловать, " + name + "!");
                Console.WriteLine("Ваши победы: " + wins);
                Console.WriteLine("1. Играть\n2. Магазин\n3. Выход");

                string input = Console.ReadLine();

                if (input == "1")
                    Program.StartBattle(name);
                else if (input == "2")
                {
                    Console.Clear();
                    Console.Write("Команда времено не доступна");
                    Console.Clear();
                }
                else if (input == "3")
                    return;
                else
                {
                    Console.WriteLine("Команда не найдена");
                    Console.ReadKey();
                }
            }
        }

        static void HP(float hp, float max)
        {
            if (hp <= max * 0.3f)
                Console.ForegroundColor = ConsoleColor.Red;
            else
                Console.ForegroundColor = ConsoleColor.Green;
        }

        public static void StartBattle(string name)
        {
            Input Input = new Input();
            ConsoleWrite consoleWriter = new ConsoleWrite();
            Unit playerUnit = new Unit(50, 1000);
            Unit enemyUnit = new Unit(150, 10000);
            Player player = new Player(name, playerUnit, enemyUnit, Input, consoleWriter);
            Enemy enemy = new Enemy(playerUnit, enemyUnit, Input);


            Console.Clear();
            Console.WriteLine("Бой начинается! Ваши победы: " + wins);

            while (playerUnit.IsAlive && enemyUnit.IsAlive)
            {
                player.Turn();
                enemy.Turn();


                consoleWriter.WriteDamageFromTo(enemyUnit.DamageHistore, name, "Enemy");
                consoleWriter.WriteDamageFromTo(playerUnit.DamageHistore, "Enemy", name);
                EndTurn(name);

            }


            static void EndTurn(string name)
            {
                Console.WriteLine("Вы проиграли!");
                Console.WriteLine("W — снова, Q — выход");

                var k = Console.ReadKey(true).Key;
                if (k == ConsoleKey.W)
                    StartBattle(name);
            }

        }
    }
}
