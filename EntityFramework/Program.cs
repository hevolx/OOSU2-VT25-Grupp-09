using Datalayer;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework
{
    class Program
    {
        static void Main(string[] args)
        {
            using (var unitOfWork = new UnitOfWork(new SportsystemContext()))
            {
                // Example 1 Get all trainingpasses with id 1
                var course = unitOfWork.TrainingPasses.Get(1);

                // Example 2 Get all coaches
                var coach = unitOfWork.Coaches.GetAll();

                unitOfWork.Save();
            }
        }
    }
}
