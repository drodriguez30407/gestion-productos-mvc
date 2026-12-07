using ProductDB.DataAcces;
using ProductDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;

namespace ProductDB.Repositories
{
    public class TaskRepository : RepositoryBase<ProductDB.DataAcces.Tasks>

    {

        public IEnumerable<ProductDB.DataAcces.Tasks> MyTasks()
        {
            return _context.Set<ProductDB.DataAcces.Tasks>().ToList();
        }

    }
}