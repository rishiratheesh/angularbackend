namespace ProductAPI.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public string Image { get; set; } = "";
        public string Category {get;set;}="";
        public bool IsInStock  {get;set;}=true;
        
    }
}
