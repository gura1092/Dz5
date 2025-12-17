using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Homework5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Mage mage = new Mage("Mage");
            Goblin goblin = new Goblin("Goblin");
            int goblindamage = 8;
            while (mage.Alive && goblin.Alive)
            {
                if (mage.Alive)
                {
                    Console.WriteLine("Начало боя, ход мага:");
                    mage.InfoSpellBook();
                    Console.WriteLine("Введите номер заклинания, который вы хотите использовать:");
                    bool spell = true;
                    mage.ProcessingEffect(mage, goblin);
                    while (spell)
                    {
                        int index = IntInput();
                        if (index == 1){mage.Spellbook(mage, goblin, index); spell = false; }
                        else if (index == 2) { mage.Spellbook(mage, goblin, index); spell = false; }
                        else if (index == 3) { mage.Spellbook(mage, goblin, index); spell = false; }
                        else { Console.WriteLine("Ввод неправильный! Введите число, которое соответствует вами выбранное заклинание!"); }
                    }
                    
                    mage.DisplayInfo();
                    goblin.DisplayInfo();
                }
                if (goblin.Alive)
                {
                    Console.WriteLine("Начало боя, ход гоблина:");
                    mage.Takingdamage(goblindamage);
                    mage.DisplayInfo();
                    goblin.DisplayInfo();
                }
                if (!mage.Alive)
                { Console.WriteLine("Маг умер!"); Journal.EndInformation(mage, goblin); }
                if (!goblin.Alive)
                { Console.WriteLine("Гоблин умер!"); Journal.EndInformation(mage, goblin); }
                }

        }
        static int IntInput()
        {
            while (true)
            {
                string num = Console.ReadLine();
                if (int.TryParse(num, out int tempnum))
                {
                    return tempnum;
                }
                else
                {
                    Console.WriteLine("Неправильный ввод, повторите еще раз!");
                }
            }
        }
        static string StringInput()
        {
            while (true)
            {
                Console.WriteLine("Введите не пустую строку:");
                string f = Console.ReadLine().Trim();
                if (f.Length > 0)
                {
                    return f;
                }
                else
                {
                    Console.WriteLine("Вы ввели пустую строку");
                }
            }
        }
    }
}
