namespace LSPISP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car();
            car.Drive();
            Ariplane ariplane = new Ariplane();
            ariplane.Drive();
            ariplane.Fly();
        }
    }
}
