using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework5
{
    internal class Burning : Effect
    {
        public Burning(int duration = 4) : base("Burning"){}
        public override void UseEffect(Character person, Character target)
        {
            Console.WriteLine($"Сработан эффект {Name}, он будет длиться - {Duration}");
            target.Takingdamage(5);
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
