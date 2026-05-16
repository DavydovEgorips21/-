using berestov.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseSimple.Services
{
    public class WarehouseService
    {
        public List<Warehouse> GetByOrganisationId(int orgId) =>
            DataStore.Warehouses.Where(w => w.OrganisationId == orgId).ToList();

        public void Add(Warehouse wh)
        {
            int newId = DataStore.Warehouses.Any() ? DataStore.Warehouses.Max(w => w.Id) + 1 : 1;
            wh.Id = newId;
            DataStore.Warehouses.Add(wh);
        }

        public void Update(Warehouse wh)
        {
            var existing = DataStore.Warehouses.FirstOrDefault(w => w.Id == wh.Id);
            if (existing != null) existing.Name = wh.Name;
        }

        public void Delete(int id)
        {
            var wh = DataStore.Warehouses.FirstOrDefault(w => w.Id == id);
            if (wh != null) DataStore.Warehouses.Remove(wh);
        }
    }
}