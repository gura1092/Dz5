using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework5
{
    internal abstract class Spell
    {
        protected string name;
        protected string infospell;
        protected int countcooldown;
        
        protected Spell(string name, string infospell)
        {
            this.name = name;
            this.infospell = infospell;
        }

        public string Name{get {return name;}}
        public int CountCooldown { get { return countcooldown; } }
        public string Infospell{get {return infospell;}}

        public abstract void UseSpell(Character person, Character target);
        public void InfoSpell()
        {
            Console.WriteLine(infospell);
        }
        public void Cooldown(int cooldown)
        {
            countcooldown = cooldown;
        }
    }
}
