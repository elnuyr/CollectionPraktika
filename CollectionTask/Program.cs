using CollectionTask.Helpers.Exceptions;
using CollectionTask.Services;

CustomerService customerService = new CustomerService();
//var customers = customerService.GetAll();

//foreach (var customer in customers)
//{
//    Console.WriteLine($"Id : {customer.Id}, Name : {customer.Name}, Age : {customer.Age}, Adress : {customer.Address}, CreatedDate: {customer.CreatedDate}");
//}

//try
//{
//    int id = Convert.ToInt32(Console.ReadLine());
//    var customer = customerService.GetById(id);
//    if (customer == null)
//    {
//        Console.WriteLine("not found");
//        return;
//    }
//    Console.WriteLine($"Id : {customer.Id}, Name : {customer.Name}, Age : {customer.Age}, Adress : {customer.Address}, CreatedDate: {customer.CreatedDate}");
//}
//catch(NotFoundException ex)
//{
//    Console.WriteLine(ex.Message);
//}

var customers = customerService.GetByAge(25);
foreach (var customer in customers)
{
    Console.WriteLine($"Id : {customer.Id}, Name : {customer.Name}, Age : {customer.Age}, Adress : {customer.Address}, CreatedDate: {customer.CreatedDate}");

}