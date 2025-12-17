using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework5
{
    internal class Heal : Spell
    {
        public Heal() : base("Heal", "2. Heal — восстанавливает здоровье")
        {}
        public override void UseSpell(Character person, Character target)
        {
            int heal = 10;
            person.Heal(heal);
        }
    }
}
