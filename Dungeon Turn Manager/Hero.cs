using System;
using System.Collections.Generic;
using System.Text;

namespace Heroes
{
    public class Heroes1
    {
        public string Name { get; set; }
        public string Class { get; set; }
        public int Health { get; set; }

       public Heroes1(string name, string class1, int health)
        {
            Name = name;
            Class = class1;
            Health = health;
        }
    }
}