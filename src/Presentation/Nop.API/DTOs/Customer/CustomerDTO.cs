namespace Nop.API.DTOs.Customer
{
    public class CustomerDTO
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string City{ get; set; }
        public string Address{ get; set; }
        public string ZipPostalCode{ get; set; }
        public string PhoneNumber{ get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
    public class CustomerUpdateDTO
    {
        public string UserName { get; set; }
        public string? Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender{ get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}
