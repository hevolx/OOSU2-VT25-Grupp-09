using Businesslayer;
using Datalayer;
using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;


namespace EntityFramework
{
    class Program
    {
        static void Main(string[] args)
        {
            // Setup Dependency Injection
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);

            var serviceProvider = serviceCollection.BuildServiceProvider();

            // Resolve the CoachController to use it
            var coachController = serviceProvider.GetService<CoachController>();

            // Create a new Coach and add it

            coachController.AddCoach(new Coach
            {
                FirstName = "Jonas",
                LastName = "Johnsson",
                Password = "password",
                Specialization = "Soccer"
            });

            //using (var unitOfWork = new UnitOfWork(new SportsystemContext()))
            //{
            //    // Example 1 Get all trainingpasses with id 1
            //    var course = unitOfWork.TrainingPasses.Get(1);

            //    // Example 2 Get all coaches
            //    var coach = unitOfWork.Coaches.GetAll();

            //    unitOfWork.Save();
            //}
        }
        private static void ConfigureServices(IServiceCollection services)
        {
            // Register DbContext
            services.AddDbContext<SportsystemContext>(options =>
                options.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=Sportsystem;Integrated Security=True"));

            // Register UnitOfWork
            services.AddScoped<UnitOfWork>();

            // Register CoachController
            services.AddScoped<CoachController>();
        }
    }
}
