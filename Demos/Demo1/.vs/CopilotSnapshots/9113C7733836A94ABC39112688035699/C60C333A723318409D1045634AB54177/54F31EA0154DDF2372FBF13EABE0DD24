using Demo1.DBContext;

namespace Demo1.Repositories
{
    public class IProductRepo : IProduct
    {
        private readonly CompanyContext _context;
        public IProductRepo(CompanyContext context)
        {
            this._context = context;
        }
        public void AddProduct(Products product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }

        public List<Products> GetAllProducts()
        {
            return _context.Products.ToList();
        }

        public Products GetByID(int id)
        {
            return _context.Products.Find(id);
        }
        

        public void UpdateProduct(Products product)
        {
            var existingProduct = _context.Products.Find(product.ProductId);
            if (existingProduct != null)
            {
                existingProduct.ProductName = product.ProductName;
                existingProduct.ProductPrice = product.ProductPrice;
                existingProduct.ProductMFG = product.ProductMFG;
                _context.SaveChanges();
            }
        }
    }
}
