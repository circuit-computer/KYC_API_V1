using AuthenticationAndAuthorization;
using LiveExController.API.APIMODELS;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace LiveExController.API.Models.DbContextClass
{
    public class DbContextMain : DbContext
    {
        public DbContextMain(DbContextOptions<DbContextMain> options) : base(options)
        {

        }

        public DbSet<Authorization_api> Authorization_SPTbl { get; set; }
     
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Authorization_api>(builder => { builder.HasNoKey(); });
     
        }
    }
}
