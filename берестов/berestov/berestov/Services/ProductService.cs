using berestov.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseSimple.Services
{
    public class ProductService
    {
        public List<Product> GetByWarehouseId(int warehouseId) =>
            DataStore.Products.Where(p => p.WarehouseId == warehouseId).ToList();

        public void Add(Product prod)
        {
            int newId = DataStore.Products.Any() ? DataStore.Products.Max(p => p.Id) + 1 : 1;
            prod.Id = newId;
            DataStore.Products.Add(prod);
        }

        public void Update(Product prod)
        {
            var existing = DataStore.Products.FirstOrDefault(p => p.Id == prod.Id);
            if (existing != null)
            {
                existing.Name = prod.Name;
                existing.Category = prod.Category;
                existing.Manufacturer = prod.Manufacturer;
                existing.Supplier = prod.Supplier;
                existing.Price = prod.Price;
                existing.Stock = prod.Stock;
                existing.Discount = prod.Discount;
                existing.PhotoPath = prod.PhotoPath;
                existing.WarehouseId = prod.WarehouseId;
            }
        }

        public void Delete(int id)
        {
            var prod = DataStore.Products.FirstOrDefault(p => p.Id == id);
            if (prod != null) DataStore.Products.Remove(prod);
        }
    }
}