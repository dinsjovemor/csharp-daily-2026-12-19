using System.Security.Cryptography.X509Certificates;

namespace CSharpDaily20261219
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PirateShip piratskibet = new PirateShip("Purple Pearl", "Capitain Dino", 100);
            piratskibet.NumberOfCannons = 75;
            Console.WriteLine(piratskibet.Name);
            Console.WriteLine(piratskibet.Capitain);
            Console.WriteLine(piratskibet.NumberOfCannons);

            PirateShip piratskibto = new PirateShip("The Flying Unicorn","Capitain Musegøj", 25);
            piratskibto.NumberOfCannons = 15;
            Console.WriteLine(piratskibet.NumberOfCannons);
            Console.WriteLine(piratskibto.NumberOfCannons);



        }
    }
}
