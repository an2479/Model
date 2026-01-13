using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
namespace Test
{
    internal class Program
    {
        CityDB cdb = new();
        CityList cList = cdb.SelectAll();
        foreach(City c in cList)
                Console.WriteLine(c.CityName);
        static void Main(string[] args)
        {
            
        }
    }
}
