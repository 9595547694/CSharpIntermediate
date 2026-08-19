namespace CSharpIntermediate
{

    class Program
    {
        static void Main(string[] args)
        {
            //var customer = new Customer(1, "john");
            var customer = new Customer();
            customer.Id = 1;
            customer.Name = "AVP";
                        
            var order = new Order();
            customer.Orders.Add(order);

            Console.WriteLine(customer.Id);
            Console.WriteLine(customer.Name);

        }
    }
}