using CollectionTask.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionTask.Data
{
    internal static class AppDbContext
    {
        public static List<Customer> customers;

        static AppDbContext()
        {
            customers = new List<Customer>()
            {
                new Customer{Id=1,Name="bAHRUZ aLIYEV",Age=22,Address="sEBAIL"},
                 new Customer{Id=2,Name="Elnur Nesirli",Age=19,Address="Masazir"},
                  new Customer{Id=3,Name="Terlan Sirinov",Age=33,Address="Sulutepe"},
                   new Customer{Id=4,Name="Fexri aLIYEV",Age=45,Address="Sumqayit"},
                    new Customer{Id=5,Name="Vusal Abbas",Age=20,Address="Sumqayit"}
            };
        }
    }
}
