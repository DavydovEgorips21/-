using berestov.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseSimple.Services
{
    public class OrganisationService
    {
        public List<Organisation> GetAll() => DataStore.Organisations;

        public void Add(Organisation org)
        {
            int newId = DataStore.Organisations.Any() ? DataStore.Organisations.Max(o => o.Id) + 1 : 1;
            org.Id = newId;
            DataStore.Organisations.Add(org);
        }

        public void Update(Organisation org)
        {
            var existing = DataStore.Organisations.FirstOrDefault(o => o.Id == org.Id);
            if (existing != null) existing.Name = org.Name;
        }

        public void Delete(int id)
        {
            var org = DataStore.Organisations.FirstOrDefault(o => o.Id == id);
            if (org != null) DataStore.Organisations.Remove(org);
        }
    }
}