namespace EF_Home_Work_Five.Entities
{
    public class Shop
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ID_ShopInfo { get; set; }
        public ShopInfo ShopInfo { get; set; }
    }
}
