using ViewModel;
using Model;
namespace Test2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CityDB cdb = new();
            CityList cList = cdb.SelectAll();
            foreach (City c in cList)
                Console.WriteLine(c.CityName);
        }
    }
}
