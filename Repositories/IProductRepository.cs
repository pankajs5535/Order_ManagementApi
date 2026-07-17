using Order_ManagementApi.Models;

namespace Order_ManagementApi.Repositories
{
    public interface IProductRepository
    {
        public List<Product> GetAllProducts();
        public Product GetProductById(int id);
        public void CreateProduct(Product product);
        public void UpdateProduct(int id,Product product);
        public bool DeleteById(int id);
        //public void Save();

    }
}
