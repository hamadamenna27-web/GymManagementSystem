
using GymManagementSystem.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
#region Configurations

//namespace GymManagementSystem.Configurations
//{
//    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShip>
//    {
//        public void Configure(EntityTypeBuilder<MemberShip> builder)
//        {
//            builder.HasKey(X => X.Id);
//            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
//            builder.HasOne(Ms => Ms.Plan)
//                .WithMany(P => P.PlanSubscription)
//                .HasForeignKey(Ms => Ms.PlanId)
//                .OnDelete(DeleteBehavior.Restrict);


//            builder.HasOne(Ms => Ms.Member)
//                .WithMany(M => M.MemberShipSubscriptions)
//                .HasForeignKey(Ms => Ms.MemberId)
//                .OnDelete(DeleteBehavior.Restrict);

//            builder.Ignore(x => x.status);
//        }


//    }
//}
#endregion
