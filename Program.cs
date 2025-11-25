using Homework13;
using System.Collections.Immutable;
using System.Reflection.Metadata;
using static System.Net.Mime.MediaTypeNames;

using System.Text;

namespace Homework13
{
    interface ISpells
    {
        void  Cast()
        {
            Console.WriteLine("is cast");
        }
        int GetPower()
        {
            return 0;
        }
    }
    class Spellbook<T> where T : ISpells,IComparable<T>, new()
    {
        protected T innerObject;
        int damage;
        public Spellbook()
        {
            innerObject = new T();
        }
        public Spellbook(T st)
        {
            innerObject = st;
        }

        public  void Cast()
        {
            Console.WriteLine(innerObject);
        }
        public int GetPower()
        {
            return 1;
        }
        public int CompareTo(Spellbook<T> f)
        {
            return f.damage.CompareTo(damage);
        }
    }

    class Fire:ISpells,IComparable<Fire>
    {
        int damage = 0;
        public Fire(int damage)
        {
            this.damage = damage;
        }
        public Fire()
        {
        }
        public  void Cast()
        {
            Console.WriteLine("FIRE");
        }
       public int GetPower()
        {

            return damage;
        }
        public int CompareTo(Fire? f)
        {
            return f.damage.CompareTo(damage);
        }
    }
    class Water : ISpells, IComparable<Water>
    {
        int damage = 0;
        public Water(int damage)
        {
            this.damage = damage;
        }
        public Water()
        {
        }
        public void Cast()
        {
            Console.WriteLine("WATER");
        }
        public int GetPower()
        {

            return damage;
        }
        public int CompareTo(Water? f)
        {
            return f.damage.CompareTo(damage);
        }
    }
    class Wind : ISpells, IComparable<Wind>
    {
        int damage = 0;
        public Wind(int damage)
        {
            this.damage = damage;
        }
        public Wind()
        {
        }
        public void Cast()
        {
            Console.WriteLine("WIND");
        }
        public int GetPower()
        {

            return damage;
        }
        public int CompareTo(Wind? f)
        {
            return f.damage.CompareTo(damage);
        }
    }
    class Heal : ISpells, IComparable<Heal>
    {
        int damage = 0;
        public Heal(int damage)
        {
            this.damage = damage;
        }
        public Heal()
        {
        }
        public void Cast()
        {
            Console.WriteLine("HEAL");
        }
        public int GetPower()
        {

            return damage;
        }
        public int CompareTo(Heal? f)
        {
            return f.damage.CompareTo(damage);
        }
    }
    class Ground : ISpells, IComparable<Ground>
    {
        int damage = 0;
        public Ground(int damage)
        {
            this.damage = damage;
        }
        public Ground()
        {
        }
        public void Cast()
        {
            Console.WriteLine("GORUND");
        }
        public int GetPower()
        {

            return damage;
        }
        public int CompareTo(Ground? f)
        {
            return f.damage.CompareTo(damage);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // var a = new Box<int>(); // тип 'int' має бути типом посилання, щоб використовувати його як параметр 'T' у загальному типі або методі

            var a = new Spellbook<Fire>();
            var b = new Spellbook<Ground>();
            var c = new Spellbook<Water>();
            var d = new Spellbook<Wind>();
            var e = new Spellbook<Heal>();
            a.Cast();
            b.Cast();
            c.Cast();
            d.Cast();
            e.Cast();


        }
    }
}