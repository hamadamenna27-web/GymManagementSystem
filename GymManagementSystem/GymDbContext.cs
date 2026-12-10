using GymManagementSystem.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
#region GymDbContextext


//namespace GymManagementSystem
//{
//    public class GymDbContextext : DbContext
//    {
//         protected override void OnConfiguring(DbContextOptionsBuilder optionBuilder)
//        {
//            optionBuilder.UseSqlServer("Server=.;DataBase=GymManagement;Trusted_Connection=true;TrustServerCertificate=true");
//        }

//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
//        }

//        public DbSet<Trainer> Trainers { get; set; } 
//        public DbSet<Session> Sessions { get; set; } 
//        public DbSet<Member> Members { get; set; }
//        public DbSet<MemberShip> MemberShips { get; set; } 
//        public DbSet<Plan> Plans { get; set; }


//    }
//}
#endregion