namespace Labb_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Circle circle1 = new Circle();
            Circle circle2 = new Circle();

            circle1.Radie = 5;
            circle2.Radie = 6;

            //Circle 1
            Console.WriteLine($"Arean för cirkeln med radien 5 är: {circle1.GetArea(circle1.Radie)}");
            Console.WriteLine($"Omkretsen för cirkeln med radien 5 är: {circle1.GetOmkrets(circle1.Radie)}");
            Console.WriteLine($"Volymen av ett klot med radien 5 är: {circle1.GetVolym(circle1.Radie)} \n");


            //Circle 2
            Console.WriteLine($"Arean för cirkeln med radien 6 är: {circle2.GetArea(circle2.Radie)}");
            Console.WriteLine($"Omkretsen för cirkeln med radien 6 är: {circle2.GetOmkrets(circle2.Radie)}");
            Console.WriteLine($"Volymen av ett klot med radien 6 är: {circle2.GetVolym(circle2.Radie)}");

        }
    }
}
