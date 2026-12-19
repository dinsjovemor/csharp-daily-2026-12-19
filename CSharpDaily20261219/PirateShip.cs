using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpDaily20261219
{
    internal class PirateShip
    {
        public string Name { get; set; }
        public string Capitain { get; set; }
        public int NumberOfCannons { get; set; }
        public PirateShip (string name, string capitain, int numberOfCannons)
        {
            Name = name;
            Capitain = capitain;
            NumberOfCannons = numberOfCannons;
        }           
        
    }
}
