namespace EF_Home_Work_Five.Entities
{
    public class StoreSItems
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
        public int ID_Store { get; set; }
        public Store Store { get; set; }
    }
}
