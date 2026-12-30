using GymManagementSystem.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
#region Configurations

//namespace GymManagementSystem.Configurations
//{
//    public class PlanConfguration : IEntityTypeConfiguration<Plan>
//    {
//        public void Configure(EntityTypeBuilder<Plan> builder)
//        {
//            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
//            builder.ToTable(t =>
//            {
//                t.HasCheckConstraint("DurationBays_Check", "DurationDays between 1 AND 365");
//            });
//        }
//    }
//}
#endregion
