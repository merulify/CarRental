using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental
{
  class Lorry : Car
  {
    private double weight;

    public double GetWeight()
    {
        return weight;
    }
    public Lorry(double maxWeight, String fuelType, int chassisNumber, int regCertificate, Person person)
    {
      weight = maxWeight;
      FuelType = fuelType;
      ChassisNumber = chassisNumber;
      RegCertificate = regCertificate;
      CarOwner = person;
    }
  }
}
