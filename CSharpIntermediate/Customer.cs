
namespace CSharpIntermediate
{
    public class Customer
    {
        public int Id;
        public string Name;
        public List<Order> Orders; // Generic Class Order parameter, Type of objects will be of type Order

        public Customer()
        {
            Orders = new List<Order>();
        }
        public Customer(int id)
            : this()  // Calls the default constructor to initialize the Orders list
        {
            this.Id = id;            
        }

        public Customer(int id, string name)
            : this(id)  // Calls the constructor that initializes the Id and Orders list

        {
            this.Id = id;
            this.Name = name;
        }
    }
}