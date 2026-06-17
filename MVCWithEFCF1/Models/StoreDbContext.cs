using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MVCWithEFCF1.Models;
using System.Data.Entity;

namespace MVCWithEFCF1.Models
{
    public class StoreDbContext:DbContext
    {
        public StoreDbContext() : base("ConStr")
        {
            Database.SetInitializer(new DropCreateDatabaseIfModelChanges<StoreDbContext>());
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}