using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework5
{
    internal class Mage : Character
    {
        private Spell[] spells;
        public Mage(string name, int maxhealth = 80) : base(name, maxhealth, maxhealth)
        {
            spells = new Spell[3] { new Fireball(), new Heal(), new Shield()};
        }
        
        public void Spellbook(Character person, Character target, int index)
        {
            spells[index - 1].UseSpell(person, target);
        }
        public void InfoSpellBook()
        {
            Console.WriteLine("Книга заклинаний: ");
            for (int i = 0; i < spells.Length; i++) { spells[i].InfoSpell(); }
        }
        }
}
