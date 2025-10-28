using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental
{
  class Car
  {
    
    protected String FuelType;
    protected int ChassisNumber;
    protected int RegCertificate;
    protected Person CarOwner;

    public Car()
    {
    }
    public string GetFuel()
    {
        return FuelType;
    }
    public int GetChassisNumber()
    {
      return ChassisNumber;
    }
    public int GetRegCertificate()
    {
      return RegCertificate;
    }    
  }
}
