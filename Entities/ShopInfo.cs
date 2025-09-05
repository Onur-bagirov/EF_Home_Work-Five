namespace EF_Home_Work_Five.Entities
{
    public class ShopInfo
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public string Email { get; set; }
        public string Location { get; set; }
        public Shop Shop { get; set; }
    }
}
