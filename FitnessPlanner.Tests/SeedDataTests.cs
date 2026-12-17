using FitnessPlanner.DAL.Seed;
using Microsoft.EntityFrameworkCore;

namespace FitnessPlanner.Tests
{
    public class SeedDataTests
    {
        [Fact]
        public async Task Seed_CreatesExpectedData()
        {
            using var db = await TestDatabase.CreateSeededAsync();

            Assert.Equal(8, await db.Context.MuscleGroups.CountAsync());
            Assert.Equal(8, await db.Context.Exercises.CountAsync());
            Assert.Equal(2, await db.Context.Users.CountAsync());
            Assert.Equal(3, await db.Context.WorkoutPlans.CountAsync());
            Assert.Equal(6, await db.Context.WorkoutExercises.CountAsync());
        }

        [Fact]
        public async Task Seed_RunTwice_DoesNotDuplicateData()
        {
            using var db = await TestDatabase.CreateSeededAsync();

            await SeedData.InitializeAsync(db.Context);

            Assert.Equal(8, await db.Context.Exercises.CountAsync());
            Assert.Equal(2, await db.Context.Users.CountAsync());
        }
    }
}
