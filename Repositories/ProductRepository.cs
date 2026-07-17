using Microsoft.AspNetCore.Http.HttpResults;
using Order_ManagementApi.Data;
using Order_ManagementApi.Models;

namespace Order_ManagementApi.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly MyDbContext _context;

        public ProductRepository(MyDbContext context)
        {
            _context = context;
        }

        public List<Product> GetAllProducts()
        {
            return _context.Products.ToList();
        }

        public Product GetProductById(int id)
        {
            return _context.Products.Where(x => x.ProductId == id).FirstOrDefault();
        }

        public void CreateProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void UpdateProduct(int id, Product product)
        {
            var getproductbyId = _context.Products.Where(x => x.ProductId == id).FirstOrDefault();


            if (getproductbyId != null)
            {
                //_context.Products.Update(product);

                getproductbyId.Name= product.Name;
                getproductbyId.Price= product.Price;

                _context.SaveChanges();
            }
        }

        public bool DeleteById(int id)
        {

            var pro = _context.Products.Find(id);

            if (pro != null)
            {
                _context.Products.Remove(pro);
                _context.SaveChanges();
                return true;
            }

            return false;
        }

        
    }
}
