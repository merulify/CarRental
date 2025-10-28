using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental
{
  class Private : Car
  {
    private int seats;

    public int GetSeatNumber()
    {
        return seats;
    }
    public Private(int seatNumber, String fuelType, int chassisNumber, int regCertificate, Person person)
    {
      seats = seatNumber;
      FuelType = fuelType;
      ChassisNumber = chassisNumber;
      RegCertificate = regCertificate;
      CarOwner = person;
    }

  }
}
