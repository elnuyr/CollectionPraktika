using CollectionTask.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionTask.Services.Interfaces
{
    internal interface ICustomerService
    {
        List<CustomerService> GetAll();

        Customer GetById(int? id);

        List<Customer> GetByAge(int  age);
    }
}
