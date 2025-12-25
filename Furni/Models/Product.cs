namespace Furni.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public string ImageUrl { get; set; }

        public DateTime CreatedTable { get; set; }//https://localhost:7081/Assets/Images/img-grid-3.jpg

        public DateTime UpdatedTable { get; set; }

        public bool IsDeleted { get; set; }
    }
}
