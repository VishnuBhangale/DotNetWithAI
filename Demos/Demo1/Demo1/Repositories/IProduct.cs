using Demo1.DBContext;

namespace Demo1.Repositories
{
    public interface IProduct
    {
        List<Products> GetAllProducts();
        Products GetByID(int id);
        void AddProduct(Products product);
        void UpdateProduct(Products product);
        void DeleteProduct(int id);
    }
}
