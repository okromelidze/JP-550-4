using C_18.Menus;
using C_18.Repositories;
using C_18.Services;

namespace C_18
{
    internal class Program
    {
        static void Main(string[] args)
        {

            CarRepository carRepository = new CarRepository();

            CarService carService = new CarService(carRepository);


            CarMenu carMenu = new CarMenu(carService);

            Console.WriteLine("enter x to exit, or ennter to continue");
            string exit = Console.ReadLine();

            while (exit != "x")
            {
                carMenu.ShowMenu();
            }




        }
    }
}