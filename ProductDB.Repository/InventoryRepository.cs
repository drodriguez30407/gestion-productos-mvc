using ProductDB.DataAcces;
using ProductDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace ProductDB.Repositories
{
    public class InventoryRepository : RepositoryBase<Inventory>

    {

        public IEnumerable<Inventory> MyInventories()
        {
            return _context.Set<Inventory>().ToList();
        }

    }
}