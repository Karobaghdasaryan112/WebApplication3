namespace WebApplication3.Entities
{
    public class Users
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        //Navigation Reference
        public string Email { get; set; }

        public IEnumerable<Orders> Orders { get; set; }
    }
}
