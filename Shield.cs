using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework5
{
    internal class Shield : Spell
    {
        public Shield() : base("Shield", "3. Shield — даёт временную защиту.")
        {}
        public override void UseSpell(Character person, Character target)
        {
            Shielded shielded = new Shielded();
            shielded.UseEffect(person, target);
            target.AddEffect(shielded);
        }
    }
}
