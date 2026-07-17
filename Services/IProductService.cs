using Order_ManagementApi.Models;

namespace Order_ManagementApi.Services
{
    public interface IProductService
    {
        public List<Product> GetAllProducts();

        public Product GetProductById(int id);

        public void CreateProduct(Product product);

        public void UpdateProduct(int id, Product product);

        public bool DeleteProduct(int id);

        // Extra Function
        public bool ProductExist(int id);
        
        public List<Product> GetProductByName(string name);

        public int GetProductCount();

    }
}
