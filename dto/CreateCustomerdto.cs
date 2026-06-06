namespace  Delivery_Management_System.dto
{
    /// <summary>
    /// Represents the input payload used to create a new customer.
    /// </summary>
    public class CreateCustomerdto
     {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Address { get; set; } = null!;
     }

}