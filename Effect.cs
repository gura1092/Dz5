using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework5
{
    internal abstract class Effect
    {
        protected string name;
        protected int duration;
        protected Effect(string name)
        {
            this.name = name;
        }
        public string Name { get { return name; } }
        public int Duration { get { return duration; } }
        public virtual void UseEffect(Character person, Character target){}
        public virtual void EveryStep(){}
        public virtual void EndEffect() {}

    } 
}
