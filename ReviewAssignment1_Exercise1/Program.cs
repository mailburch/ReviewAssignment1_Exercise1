namespace ReviewAssignment_Exercise1
{
    // Base class
    public class Creature
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public int Health { get; set; }
        public int Strength { get; set; }

        public Creature(string name, string type, int health, int strength)
        {
            Name = name;
            Type = type;
            Health = health;
            Strength = strength;
        }

        // basic attack
        public virtual void Attack()
        {
            Random rand = new Random();
            int attackUnits = rand.Next(0, Strength);
            Console.WriteLine($"{Name} attacks with {attackUnits} strength");
            Strength -= attackUnits;
        }

        // take damage
        public void TakeDamage(int damage)
        {
            Health -= damage;
            Console.WriteLine($"{Name} takes {damage} damage. Health: {Health}");
        }

        // heal up
        public virtual void IncreaseHealth(int amount)
        {
            Health += amount;
            Console.WriteLine($"{Name}'s health increased by {amount}. New health: {Health}");
        }

        // show info
        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Type: {Type}, Health: {Health}, Strength: {Strength}");
        }
    }

    // Derived class
    public class Warrior : Creature
    {
        public string Weapon { get; set; }
        public int Armor { get; set; }
        public int Rage { get; set; }

        private static readonly Random rand = new Random();

        // constructor that calls base
        public Warrior(string name, int health, int strength, string weapon, int armor, int rage)
            : base(name, "Warrior", health, strength)
        {
            Weapon = weapon;
            Armor = armor;
            Rage = rage;
        }

        // override base attack
        public override void Attack()
        {
            int hit = rand.Next(1, Strength / 2 + 1);
            int total = hit + Rage / 2;
            Console.WriteLine($"{Name} attacks with {Weapon} for {total} damage!");
            Rage = Math.Max(0, Rage - 3);
        }

        // new method
        public void Defend(int damage)
        {
            int reduced = Math.Max(0, damage - Armor);
            TakeDamage(reduced);
            Console.WriteLine($"{Name} blocks part of the attack using armor.");
        }

        // another method that could be overridden later
        public virtual void SpecialAbility()
        {
            Rage += 5;
            Console.WriteLine($"{Name} uses Battle Cry! Rage now {Rage}.");
        }

        // show everything
        public void DisplayFullInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Weapon: {Weapon}, Armor: {Armor}, Rage: {Rage}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Inheritance Example ===");

            // base class
            Creature goblin = new Creature("Goblin", "Monster", 40, 15);
            goblin.DisplayInfo();
            goblin.Attack();
            goblin.IncreaseHealth(5);
            goblin.TakeDamage(10);
            Console.WriteLine();

            // derived class
            Warrior hero = new Warrior("Conan", 80, 30, "Greatsword", 5, 10);
            hero.DisplayFullInfo();
            hero.SpecialAbility();
            hero.Attack();
            hero.Defend(12);
            hero.IncreaseHealth(6);
            hero.DisplayFullInfo();

            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}
