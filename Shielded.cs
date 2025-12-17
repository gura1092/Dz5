using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Homework5
{
    internal class Shielded : Effect
    {
        public Shielded() : base("Shielded"){ }
        public override void UseEffect(Character person, Character target)
        {
            Console.WriteLine($"Сработан эффект {Name}, он будет длиться - {Duration}");
            duration -= 1;
        }
        public override void EveryStep()
        {
            Console.WriteLine($"Эффект будет еще длиться - {Duration}");
        }

        public override void EndEffect()
        {
                Console.WriteLine("Эффект закончился");

        }
    }
}
