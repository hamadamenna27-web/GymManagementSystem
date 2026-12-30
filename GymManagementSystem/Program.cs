
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.Services.Implementation;
using GymManagementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
#region Program

//namespace GymManagementSystem
//{
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            var builder = WebApplication.CreateBuilder(args);

//            // Add services to the container.
//            builder.Services.AddControllersWithViews();
//            //builder.Services.AddScoped<IPlanRepositroy, PlanRepository>();
//            builder.Services.AddScoped<IMemberShipRepoistory, MemberShipRepository>();
//            builder.Services.AddScoped<IMemberRepository, MemberRepo>();
//            builder.Services.AddScoped<IMemberService, MemberService>();
//            builder.Services.AddScoped<ITrainerRepository, TrainerRepo>();
//            builder.Services.AddScoped<ITrainerService, TrainerService>();
//            builder.Services.AddAutoMapper(mapper =>
//            {
//                mapper.AddProfile(new MappingProfiler());
//            });
//            builder.Services.AddDbContext<GymDbContextet>(options =>
//            {
//                options.UseSqlServer(
//                    builder.Configuration.GetConnectionString("DefaultConnection"));
//            });
//            //Singleton cant depned no scoped
//            //singleton=>singleton
//            //singleton=> not allowed=>scoped
//            //scoped =>allowed=>singleton 
//            //transient


//            var app = builder.Build();

//            // Configure the HTTP request pipeline.
//            if (!app.Environment.IsDevelopment())
//            {
//                app.UseExceptionHandler("/Home/Error");
//                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//                app.UseHsts();
//            }

//            app.UseHttpsRedirection();
//            app.UseRouting();

//            app.UseAuthorization();

//            app.MapStaticAssets();
//            app.MapControllerRoute(
//                name: "default",
//                pattern: "{controller=Home}/{action=Index}/{id?}")
//                .WithStaticAssets();

//            app.Run();
//        }
//    }
//}
#endregion