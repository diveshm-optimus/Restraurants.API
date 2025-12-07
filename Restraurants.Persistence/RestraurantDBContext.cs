using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Restraurants.Domain.Entities;

namespace Restraurants.Persistence
{
    internal class RestraurantDBContext(DbContextOptions<RestraurantDBContext> options) : IdentityDbContext<User>(options)
    {

        internal DbSet<Restraurant> Restraurants { get; set; }
        internal DbSet<Dish> Dishes { get; set; }

        //public RestraurantDBContext(DbContextOptions<RestraurantDBContext> options) : base(options)
        //{

        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // with this the Address entity no longer needs any key defined
            //it states that the address is owned by the Restraurant entity
            modelBuilder.Entity<Restraurant>()
                .OwnsOne(r => r.Address);
            modelBuilder.Entity<Restraurant>()
                .HasMany(r => r.Dishes)
                .WithOne()
                .HasForeignKey(d=>d.RestraurantId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<User>()
                .HasMany(or => or.OwnedRestraurants)
                .WithOne(r=>r.Owner)
                .HasForeignKey(r => r.OwnerId);
        }
    }
}
