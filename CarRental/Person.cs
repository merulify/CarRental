using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental
{
  class Person
  {
    private String Address;
    private String Name;

    public String GetAddress()
    {
        return Address;
    }
    public String GetName()
    {
      return Name;
    }
    public Person(String name, String address)
    {
      Name = name;
      Address = address;
    }
  }
}
