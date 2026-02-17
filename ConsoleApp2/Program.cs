using System;
using System.Collections.Generic;

namespace XYZ
{
    class Program
    {
        static Random rnd = new Random();
        static int wins = 0;

        public enum AttackType
        {
            Damage,
            Self,
            Heal
        }


        static void Main(string[] args)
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
                    StartBattle(name);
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

        static void StartBattle(string name)
        {
            float max_hp_player = 100f, max_hp_bot = 100f;
            float hp_player = 100f, hp_bot = 100f;

            float player_damage = 2f;
            float firedamage = 100f;
            float firedamage1 = 5f;

            int mana = 50;

            float bot_damage = 4f;
            int bot_multi = 3;

            bool playerShield = false;
            bool lastBotUsedAbility = false;
            bool botUsedAbilityLastTurn = false;

            Dictionary<AttackType, List<float>> damagesToPlayer = new Dictionary<AttackType, List<float>>();
            Dictionary<AttackType, List<float>> damagesToBot = new Dictionary<AttackType, List<float>>();


            foreach (AttackType t in Enum.GetValues(typeof(AttackType)))
            {
                damagesToPlayer[t] = new List<float>();
                damagesToBot[t] = new List<float>();
            }

            Console.Clear();
            Console.WriteLine("Бой начинается! Ваши победы: " + wins);

            while (hp_player > 0 && hp_bot > 0)
            {
                HP(hp_player, max_hp_player);
                Console.WriteLine("Ваше здоровье: " + hp_player);
                Console.ResetColor();

                HP(hp_bot, max_hp_bot);
                Console.WriteLine("Здоровье бота: " + hp_bot);
                Console.ResetColor();

                Console.WriteLine("Мана: " + mana);
                Console.WriteLine("1 Ударить (" + player_damage + ")");
                Console.WriteLine("2 Щит");
                Console.WriteLine("3 Огненный шар (" + firedamage + ") 40 мана");
                Console.WriteLine("4 Исцеление (100 HP, если противник не бил оружием)");
                Console.WriteLine("Q Выход");

                string input = Console.ReadLine().ToUpper();
                if (input == "Q") return;

                if (input == "1")
                {
                    hp_bot -= player_damage;
                    damagesToBot[AttackType.Damage].Add(player_damage);
                    WriteDamage(player_damage);
                }
                else if (input == "2")
                {
                    playerShield = true;
                    Console.WriteLine("Вы подняли щит!");
                }
                else if (input == "3")
                {
                    if (mana >= 40)
                    {
                        float dmg = firedamage * 0.7f;
                        hp_bot -= dmg;
                        damagesToBot[AttackType.Damage].Add(dmg);
                        WriteDamage(dmg);
                        Console.WriteLine("Бот восстановил 30% урона");
                        mana -= 40;
                    }
                    else
                    {
                        float dmg = firedamage1 * 0.7f;
                        hp_bot -= dmg;
                        damagesToBot[AttackType.Damage].Add(dmg);
                        WriteDamage(dmg);
                        Console.WriteLine("Уменьшенная версия!");
                        mana -= 1;
                        if (mana < 0) mana = 0;
                    }
                }
                else if (input == "4")
                {
                    if (botUsedAbilityLastTurn)
                    {
                        hp_player += 100;
                        if (hp_player > max_hp_player)
                            hp_player = max_hp_player;

                        damagesToPlayer[AttackType.Heal].Add(100);
                        HealMessage("вы", 100);
                    }
                    else
                        Console.WriteLine("Исцеление недоступно!");
                }
                else
                {
                    Console.WriteLine("Неверная команда");
                    continue;
                }

                if (hp_bot <= 0)
                {
                    Console.WriteLine("Вы победили!");
                    wins++;
                    Console.WriteLine("W — снова, Q — выход");

                    var k = Console.ReadKey(true).Key;
                    if (k == ConsoleKey.W)
                        StartBattle(name);
                    return;
                }

                int bot_input = rnd.Next(1, 4);
                float Shield_mult = rnd.Next(10, 91) / 100f;
                botUsedAbilityLastTurn = false;

                if (bot_input == 1)
                {
                    float dmg = bot_damage;
                    if (playerShield)
                        dmg *= (1 - Shield_mult);

                    hp_player -= dmg;
                    damagesToPlayer[AttackType.Damage].Add(dmg);
                    WriteDamage(dmg);
                }
                else if (bot_input == 2)
                {
                    float dmg = bot_damage * bot_multi;
                    if (playerShield)
                        dmg *= (1 - Shield_mult);

                    hp_player -= dmg;
                    hp_bot -= bot_damage;

                    damagesToPlayer[AttackType.Damage].Add(dmg);
                    damagesToBot[AttackType.Damage].Add(bot_damage);
                    WriteDamage(dmg);
                }
                else if (bot_input == 3)
                {
                    botUsedAbilityLastTurn = true;
                    hp_bot += 30;
                    if (hp_bot > 100)
                        hp_bot = 100;

                    damagesToBot[AttackType.Heal].Add(30);
                    HealMessage("бот", 30);
                }

                if (hp_player <= 0)
                    EndTurn(name);

                playerShield = false;

                mana += 10;
                if (mana > 75)
                    mana = 75;
            }
        }

        static void EndTurn(string name)
        {
            Console.WriteLine("Вы проиграли!");
            Console.WriteLine("W — снова, Q — выход");

            var k = Console.ReadKey(true).Key;
            if (k == ConsoleKey.W)
                StartBattle(name);
        }

        static void WriteDamage(float dmg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Урон: " + dmg);
            Console.ResetColor();
        }

        static void DamageMessage(string damager, float dmg, string defender)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"{damager} наносит {defender} урон: {dmg}");
            Console.ResetColor();
        }

        static void HealMessage(string healer, float value)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{healer} восстановил здоровье: {value}");
            Console.ResetColor();
        }

        static void WriteDamagesWithType(
            AttackType attackType,
            string damagerName,
            string defenderName,
            List<float> damages)
        {
            foreach (var dmg in damages)
            {
                switch (attackType)
                {
                    case AttackType.Damage:
                        DamageMessage(damagerName, dmg, defenderName);
                        break;
                    case AttackType.Heal:
                        HealMessage(damagerName, dmg);
                        break;
                    case AttackType.Self:
                        DamageMessage(damagerName, dmg, damagerName);
                        break;
                }
            }

            damages.Clear();
        }

        public void WriteDamageFromTo(
            Dictionary<AttackType, List<float>> damages,
            string damagerName,
            string damageName,
            string defenderName)
        {
            foreach (var dmg in damages)
            {
                WriteDamagesWithType(dmg.Key, damagerName, defenderName, dmg.Value);
            }
        }

        public void WriteUnitHealth()
        {

        }

        public void WriteUnitMana()
        {

        }

        public void WriteAllAbilies()
        {

        }
    }
}    
