namespace WebApplication3.Entities
{
    public class Orders
    {
        public int Id { get; set; }

        //Navigration Property
        public int UserId { get; set; }
        //Navigation Reference
        public Users User { get; set; }
    }
}
