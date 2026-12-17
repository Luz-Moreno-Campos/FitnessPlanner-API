using FitnessPlanner.BLL.Services;
using FitnessPlanner.DAL.Context;
using FitnessPlanner.DAL.Repositories;
using FitnessPlanner.DAL.Seed;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FitnessPlanner.Tests
{
    /// <summary>
    /// A real database (SQLite in memory) created from the EF model and filled with the seed data,
    /// so unique indexes and foreign keys behave like they do in SQL Server.
    /// </summary>
    public sealed class TestDatabase : IDisposable
    {
        private readonly SqliteConnection _connection;

        public FitnessPlannerDbContext Context { get; }

        public ExerciseService Exercises { get; }

        public UserService Users { get; }

        public WorkoutPlanService WorkoutPlans { get; }

        private TestDatabase()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<FitnessPlannerDbContext>()
                .UseSqlite(_connection)
                .Options;

            Context = new FitnessPlannerDbContext(options);
            Context.Database.EnsureCreated();

            var userRepository = new UserRepository(Context);
            var exerciseRepository = new ExerciseRepository(Context);
            var muscleGroupRepository = new MuscleGroupRepository(Context);
            var workoutPlanRepository = new WorkoutPlanRepository(Context);

            Exercises = new ExerciseService(exerciseRepository, muscleGroupRepository);
            Users = new UserService(userRepository);
            WorkoutPlans = new WorkoutPlanService(workoutPlanRepository, userRepository, exerciseRepository);
        }

        public static async Task<TestDatabase> CreateSeededAsync()
        {
            var database = new TestDatabase();
            await SeedData.InitializeAsync(database.Context);
            return database;
        }

        public void Dispose()
        {
            Context.Dispose();
            _connection.Dispose();
        }
    }
}
