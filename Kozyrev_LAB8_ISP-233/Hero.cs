using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    internal class Hero
    {
        public string Name { get; set; }
        public int Mana { get; set; }
        public int Level { get; set; }
        private int _health;
        private int _maxHealth;
        public Hero(string name, int maxHealth)
        {
            Name = name;
            Mana = 100;
            Level = 1;
            _maxHealth = maxHealth;
            _health = maxHealth;

        }
        public int Health
        {
            get => _health; 
            set
            {
                if (value < 0) _health = 0;
                else if (value > _maxHealth) _health = _maxHealth;
                else _health = value;



            }
        }
        public string Status => _health > 0 ? "Жив" : "Погиб";
        public void TakeDamage(int damage)
        {
            if (_health <= 0)
            {
                Console.WriteLine($"{Name} уже погиб и не может получать урон.");
                return;

            }
            Health -= damage;
            Console.WriteLine($"{Name} получил {damage} урона его хп {Health} он {Status}");
            if (_health > 0) {
                Console.WriteLine($"{Name} погиб!");
            }

        }
        public void Heal(int amount)
        {
            if (_health <= 0)
            {
                Console.WriteLine($"{Name} не может быть исцелён так как погиб");
                return;

            }
            Health += amount;
            Console.WriteLine($"{Name} исцелён на {amount} ХП: {Health} | Статус:{Status}");
        }
    }
}
