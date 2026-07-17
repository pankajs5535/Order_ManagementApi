using Microsoft.AspNetCore.Http.HttpResults;
using Order_ManagementApi.Models;
using Order_ManagementApi.Repositories;

namespace Order_ManagementApi.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public void CreateProduct(Product product)
        {
             _repository.CreateProduct(product);
        }

        public void UpdateProduct(int id, Product product)
        {
            _repository.UpdateProduct(id, product);
        }
        public bool DeleteProduct(int id)
        {
            return _repository.DeleteById(id);
        }

        public List<Product> GetAllProducts()
        {
            return _repository.GetAllProducts();
        }

        //public Product GetProductById(int id)
        //{
        //    return _repository.GetProductById(id);
        //}

        public List<Product> GetProductByName(string name)
        {
            var getByName=  _repository.GetAllProducts().Where(x=>x.Name.Contains(name)).ToList();

            if (getByName.Count > 0)
            {
                return getByName;
            }

            return new List<Product>(); 
        }

        public int GetProductCount()
        {
            var productCount=  _repository.GetAllProducts().Count();
            return productCount;
        }

        public bool ProductExist(int id)
        {
            var productExit= _repository.GetProductById(id);
            
            if(productExit != null)
            {
                return true;
            }
            return false;
        }



        public Product GetProductById(int id)
        {
            throw new Exception("Testing Middleware");

            // return _repository.GetProductById(id);
        }
    }
}



/*


"Instead of writing a try-catch block in every controller or service method, 
we create a Global Exception Handling Middleware. During development, 
we temporarily throw an exception (like throw new Exception("Testing Middleware")) 
to verify that the middleware is working. Once it's verified, we remove or comment 
out that test exception. After that, the middleware remains in the project permanently 
and automatically catches real unhandled exceptions."

Browser/Postman
        │
        ▼
ASP.NET Core
        │
        ▼
ExceptionMiddleware
        │
        ▼
Authentication Middleware
        │
        ▼
Authorization Middleware
        │
        ▼
Controller
        │
        ▼
Service
        │
        ▼
Database



"Middleware is global because it is registered in the ASP.NET Core request pipeline.
Every HTTP request passes through the pipeline, so the middleware executes for every request.
That's why a Global Exception Handling Middleware can catch unhandled exceptions from any controller, 
service, or repository."
*/