using CollectionTask.Data;
using CollectionTask.Helpers.Exceptions;
using CollectionTask.Models;
using CollectionTask.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionTask.Services
{
    internal class CustomerService : ICustomerService
    {
        public List<Customer> GetAll()
        {
            return AppDbContext.customers;

        }

        public List<Customer> GetByAge(int age)
        {
            var customer = AppDbContext.customers.Where(customer => customer.Age >= age).ToList();
            return customersByAge;
           

        }

        public Customer GetById(int? id)
        {
                
            var customers = AppDbContext.customers;
            foreach(var item in customers)
            {
                if (item.Id == id)
                    return item;
            }
            throw new NotFoundException("id not found");



        }

        List<CustomerService> ICustomerService.GetAll()
        {
            throw new NotImplementedException();
        }
    }
}
