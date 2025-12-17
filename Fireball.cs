using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework5
{
    internal class Fireball : Spell
    {
        public Fireball() : base("Fireball", "1. Fireball — наносит урон;"){}
        public override void UseSpell(Character person, Character target)
        {
            int damage = 15;
            target.Takingdamage(damage);
            Burning burning = new Burning();
            burning.UseEffect(person, target);
            target.AddEffect(burning);
        }
    }
}
