using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental
{
  class Container
  {
    public Car SearchAndGetCar(int regCertificate)
    {
      for (int i = 0; i < carList.Count; i++)
      {
        if (carList[i].GetRegCertificate() == regCertificate)
        {
          return carList[i];
        }        
      }
      return null;
    }
    public void addPrivateCar(Private newPrivate)
    {
      carList.Add(newPrivate);
    }
    public void addLorry(Lorry newLorry)
    {
      carList.Add(newLorry);
    }
    public Container()
    {
      carList = new List<Car>();
    }
        
    private List<Car> carList;
  }
}
