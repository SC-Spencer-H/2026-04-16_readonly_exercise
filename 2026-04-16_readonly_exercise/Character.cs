using System;
using System.Collections.Generic;
using System.Text;

namespace _2026_04_16_readonly_exercise
{
    internal class Character
    {
        public readonly Guid Id;
        public string Name { get; set; }
        public int Health { get; set; }

        public Character(string name)
        {
            Id = Guid.NewGuid();
            Name = name;
            Health = 100;
        }
    }
}
