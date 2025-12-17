using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework5
{
    internal abstract class Character
    {
        protected string name;
        protected int health;
        protected int maxhealth;
        protected bool alive = true;
        protected Effect[] effects;

        protected Character(string name, int health, int maxhealth)
        {
            this.name = name;
            this.health = health;
            this.maxhealth = maxhealth;
            effects = new Effect[2];
        }
        public string Name{get{ return name;}}
        public int Health { get { return health; } }
        public int MaxHealth { get { return maxhealth; }}
        public bool Alive { get { return alive; } }
        public virtual void Takingdamage(int damage) 
        {
            if (!alive) { return; }
            if (health <= 0)
            {
                health = 0;
                alive = false;
                Console.WriteLine($"{Name} погиб!");
            }
            //bool shieldplayer = false;
            //for (int i = 0; i < effects.Length; i++)
            //{
            //    if (effects[i].Name == "Shielded")
            //    {
            //        shieldplayer = true; break;
            //    }
            //}
            //if (shieldplayer)
            //{
            //    health = health - damage + 5;
            //}
            else { health -= damage; }
        }
        public void Heal(int heal)
        {
            if (!alive) { return; }
            health += heal;
            if (health >= maxhealth)
            {
                health = maxhealth;

            }
            else { Console.WriteLine($"{Name} вылечился на {heal} хп, теперь у него {Health}/{MaxHealth} здоровья!"); }
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"{Name}: текущее здоровье {Health}/{MaxHealth}");
        }
        public void AddEffect(Effect effect)
        {
            for (int i = 0; i < effects.Length; i++)
            {
                if (effects[i] == null)
                {
                    effects[i] = effect;
                    break;
                }
            }
        }
        public void ProcessingEffect(Character person, Character target)
        {
            for (int i = 0; i < effects.Length; i++)
            {
                if (effects[i] != null)
                {
                    effects[i].UseEffect(person, target);
                    if (effects[i] != null && effects[i].Name == "Burning") { effects[i].EndEffect(); effects[i] = null; }
                    if (effects[i] != null && effects[i].Name == "Shielded") { effects[i].EndEffect(); effects[i] = null; }
                }
            }
        }
    }
}
