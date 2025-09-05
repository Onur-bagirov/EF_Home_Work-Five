namespace EF_Home_Work_Five.Entities
{
    public class Store
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int ID_Shop { get; set; }
        public Shop Shop { get; set; }

        public ICollection<StoreSItems> StoreItems { get; set; }
    }
}
