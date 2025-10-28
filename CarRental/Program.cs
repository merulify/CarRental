using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental
{
  class Program
  {
    static void Menu()
    {
      Console.WriteLine("Choose your action:");
      Console.WriteLine("1. Search a car");
      Console.WriteLine("2. Add a Private car");
      Console.WriteLine("3. Add a Lorry");
      Console.WriteLine("4. Exit\r\n");
    }

    static void showCarDetails(Car v_car)
    {
      Console.WriteLine("***Car Details***");
      Console.WriteLine("Registration Certificate:");
      Console.WriteLine(v_car.GetRegCertificate());
      Console.WriteLine("Chassis Number:");
      Console.WriteLine(v_car.GetChassisNumber());
      Console.WriteLine("Fuel type:");
      Console.WriteLine(v_car.GetFuel());
    }
    
    static void Main(string[] args)
    {
      Container searchAndAdd=new Container();
      int choice;

      Console.WriteLine("***Car Rental***\r\n");

      do
      {
        Menu();

      choice = Convert.ToInt32(Console.ReadLine());

      if (choice == 1)
      {
        int regCertificate;
        Car aCar;

        Console.WriteLine("\r\nEnter search details");
        Console.WriteLine("Registration certificate:");
        regCertificate = Convert.ToInt32(Console.ReadLine());
        aCar = searchAndAdd.SearchAndGetCar(regCertificate);

        showCarDetails(aCar);

        Console.WriteLine();
      }
      else if (choice == 2)
      {
        string fuel;
        int chassis;
        int regCertificate;
        int seats;
        string name;
        string address;
        
        Console.WriteLine("\r\nEnter new private car details");
        Console.WriteLine("Fuel type:");
        fuel = Console.ReadLine();
        Console.WriteLine("Chassis number:");
        chassis = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Registration certificate:");
        regCertificate = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Number of seats:");
        seats=Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Enter owner details");
        Console.WriteLine("Name:");
        name = Console.ReadLine();
        Console.WriteLine("Address:");
        address = Console.ReadLine();

        Person ownerPrivate = new Person(name, address);
        Private newPrivate = new Private(seats, fuel, chassis, regCertificate,ownerPrivate);
        searchAndAdd.addPrivateCar(newPrivate);

        Console.WriteLine("***New private car added***\r\n");
      }
      else if (choice == 3)
      {
        string fuel;
        int chassis;
        int regCertificate;
        double maxWeight;
        string name;
        string address;

        Console.WriteLine("\r\nEnter new lorry details");
        Console.WriteLine("Fuel type:");
        fuel = Console.ReadLine();
        Console.WriteLine("Chassis number:");
        chassis = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Registration certificate:");
        regCertificate = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Maximum weight:");
        maxWeight = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Enter owner details");
        Console.WriteLine("Name:");
        name = Console.ReadLine();
        Console.WriteLine("Address:");
        address = Console.ReadLine();

        Person ownerLorry = new Person(name, address);
        Lorry newLorry = new Lorry(maxWeight, fuel, chassis, regCertificate, ownerLorry);
        searchAndAdd.addLorry(newLorry);

        Console.WriteLine("***New lorry added***\r\n");
      }
      } while(choice!=4);
    }
  }
}
