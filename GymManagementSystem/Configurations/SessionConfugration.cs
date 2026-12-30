
using GymManagementSystem.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
#region Configurations

//namespace GymManagementSystem.Configurations
//{
//    public class SessionConfiguration : IEntityTypeConfiguration<Session>
//    {
//        public void Configure(EntityTypeBuilder<Session> builder)
//        {
//            builder.Property(x => x.CreatedAt)
//                .HasDefaultValueSql("GETDATE()");

//            builder.ToTable(t =>
//            {
//                t.HasCheckConstraint(
//                    "Session_CapacityConstraint",
//                    "Capacity BETWEEN 1 AND 25");

//                t.HasCheckConstraint(
//                    "Session_StartEnd",
//                    "EndDate > StartDate");
//            });

//            builder.HasOne(s => s.Trainer)
//                .WithMany(x => x.Sessions)
//                .OnDelete(DeleteBehavior.Restrict);
//        }
//    }
//}

//namespace GymManagementSystem.Configurations
//{
//    public class SessionConfiguration : IEntityTypeConfiguration<Session>
//    {
//        public void Configure(EntityTypeBuilder<Session> builder)
//        {
//            builder.Property(x => x.CreatedAt)
//                .HasDefaultValueSql("GETDATE()");

//            builder.ToTable(t =>
//            {
//                t.HasCheckConstraint(
//                    "Session_CapacityConstraint",
//                    "Capacity BETWEEN 1 AND 25");

//                t.HasCheckConstraint(
//                    "Session_StartEnd",
//                    "EndDate > StartDate");
//            });

//            builder.HasOne(s => s.Trainer)
//                .WithMany(x => x.Sessions)
//                .OnDelete(DeleteBehavior.Restrict);
//        }
//    }
//}
#endregion
