using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework5
{
    internal class Goblin : Character
    {
        public Goblin(string name, int maxhealth = 100) : base(name, maxhealth, maxhealth)
        {
        }
        public override void Takingdamage(int damage)
        {
            damage -= 1;
            base.Takingdamage(damage);
        }
    }
}
