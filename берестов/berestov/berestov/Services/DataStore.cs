using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using berestov.Models;

namespace WarehouseSimple.Services
{
    public static class DataStore
    {
        public static List<Organisation> Organisations = new List<Organisation>();
        public static List<Warehouse> Warehouses = new List<Warehouse>();
        public static List<Product> Products = new List<Product>();

        public static void InitTestData()
        {
            Organisations.Add(new Organisation { Id = 1, Name = "ООО Ромашка" });
            Organisations.Add(new Organisation { Id = 2, Name = "ИП Иванов" });

            Warehouses.Add(new Warehouse { Id = 1, Name = "Склад Ромашка №1", OrganisationId = 1 });
            Warehouses.Add(new Warehouse { Id = 2, Name = "Склад Ромашка №2", OrganisationId = 1 });
            Warehouses.Add(new Warehouse { Id = 3, Name = "Склад Иванова", OrganisationId = 2 });

            Products.Add(new Product
            {
                Id = 1,
                Name = "Ноутбук",
                Category = "Электроника",
                Manufacturer = "Lenovo",
                Supplier = "ООО Техно",
                Price = 50000,
                Stock = 10,
                Discount = 5,
                WarehouseId = 1
            });
            Products.Add(new Product
            {
                Id = 2,
                Name = "Мышь",
                Category = "Электроника",
                Manufacturer = "Logitech",
                Supplier = "ООО Техно",
                Price = 1500,
                Stock = 50,
                Discount = 0,
                WarehouseId = 1
            });
        }
    }
}