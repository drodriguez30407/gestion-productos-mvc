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
    public class ProductsRepository : RepositoryBase<Products>

    {

        public IEnumerable<Products> MyProducts()
        {
            return _context.Set<Products>().ToList();
        }

    }
}