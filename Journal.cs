using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework5
{
    internal class Journal
    {
        private static int alldamage = 0;
        private static int allhealth = 0;
        private static int allshielded = 0;
        private static int allburning = 0;
        public static void AllDamage(int damage)
        {
            alldamage += damage;
        }

        public static void AllHealth(int health)
        {
            allhealth += health;
        }

        public static void AllShielded(int shielded)
        {
            allshielded += shielded;
        }

        public static void AllBurning(int burning)
        {
            allburning += burning;
        }
        public static void EndInformation(Character person1, Character person2)
        {
            Console.WriteLine("Краткая сводка по бою: ");
            Console.WriteLine($"Оставшееся здоровья игрока {person1.Name}/{person1.Health}");
            Console.WriteLine($"Оставшееся здоровья игрока {person2.Name}/{person2.Health}");
            Console.WriteLine($"Урона нанесено: {alldamage}");
            Console.WriteLine($"Здоровья восстановлено: {allhealth}");
            Console.WriteLine($"Использовано эффектов защиты: {allshielded}");
            Console.WriteLine($"Использовано эффектов поджога: {allburning}");
        }
    }
}
