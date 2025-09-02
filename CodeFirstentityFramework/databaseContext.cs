using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeFirstentityFramework
{
    class databaseContext : DbContext
    {
         public DbSet<empClass> student { get; set; }
    }
}
