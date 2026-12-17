using FitnessPlanner.BLL.DTOs.WorkoutPlans;
using Microsoft.EntityFrameworkCore;

namespace FitnessPlanner.Tests
{
    public class WorkoutPlanServiceTests
    {
        private static async Task<int> PlanIdAsync(TestDatabase db, string title)
        {
            return (await db.Context.WorkoutPlans.SingleAsync(p => p.Title == title)).WorkoutPlanId;
        }

        private static async Task<int> ExerciseIdAsync(TestDatabase db, string name)
        {
            return (await db.Context.Exercises.SingleAsync(e => e.Name == name)).ExerciseId;
        }

        [Fact]
        public async Task GetById_IncludesTheExercisesOfThePlan()
        {
            using var db = await TestDatabase.CreateSeededAsync();

            var plan = await db.WorkoutPlans.GetByIdAsync(await PlanIdAsync(db, "Upper Body Strength"));

            Assert.Equal(2, plan.Exercises.Count);
            var bench = plan.Exercises.Single(e => e.ExerciseName == "Bench Press");
            Assert.Equal(4, bench.Sets);
            Assert.Equal(8, bench.Reps);
            Assert.Equal(60m, bench.WeightKg);
            Assert.Equal(90, bench.RestSeconds);
        }

        [Fact]
        public async Task GetAll_IncludesExercisesForEveryPlan()
        {
            using var db = await TestDatabase.CreateSeededAsync();

            var plans = await db.WorkoutPlans.GetAllAsync(1, 10);

            Assert.Equal(3, plans.Count);
            Assert.All(plans, p => Assert.Equal(2, p.Exercises.Count));
        }

        [Fact]
        public async Task Create_UnknownUser_ThrowsKeyNotFound()
        {
            using var db = await TestDatabase.CreateSeededAsync();

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                db.WorkoutPlans.CreateAsync(new WorkoutPlanCreateDto
                {
                    Title = "Orphan plan",
                    Difficulty = "Beginner",
                    DurationMinutes = 30,
                    UserId = 9999
                }));
        }

        [Fact]
        public async Task Create_NewPlanStartsWithoutExercises()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var userId = (await db.Context.Users.FirstAsync()).UserId;

            var plan = await db.WorkoutPlans.CreateAsync(new WorkoutPlanCreateDto
            {
                Title = "Fresh plan",
                Difficulty = "Beginner",
                DurationMinutes = 30,
                UserId = userId
            });

            Assert.Empty(plan.Exercises);
        }

        [Fact]
        public async Task AddExercise_SavesTheSettingsAndShowsInThePlan()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var planId = await PlanIdAsync(db, "Beginner Full Body");
            var plankId = await ExerciseIdAsync(db, "Plank");

            var added = await db.WorkoutPlans.AddExerciseAsync(planId, new WorkoutExerciseCreateDto
            {
                ExerciseId = plankId,
                Sets = 3,
                Reps = 1,
                WeightKg = 0,
                RestSeconds = 45
            });

            Assert.True(added.WorkoutExerciseId > 0);
            Assert.Equal("Plank", added.ExerciseName);

            var plan = await db.WorkoutPlans.GetByIdAsync(planId);
            Assert.Equal(3, plan.Exercises.Count);
            Assert.Contains(plan.Exercises, e => e.ExerciseName == "Plank" && e.RestSeconds == 45);
        }

        [Fact]
        public async Task AddExercise_AlreadyInThePlan_ThrowsInvalidOperation()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var planId = await PlanIdAsync(db, "Beginner Full Body");
            var squatId = await ExerciseIdAsync(db, "Squat");

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                db.WorkoutPlans.AddExerciseAsync(planId, new WorkoutExerciseCreateDto
                {
                    ExerciseId = squatId,
                    Sets = 3,
                    Reps = 10
                }));
        }

        [Fact]
        public async Task AddExercise_UnknownPlanOrExercise_ThrowsKeyNotFound()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var planId = await PlanIdAsync(db, "Beginner Full Body");
            var plankId = await ExerciseIdAsync(db, "Plank");
            var dto = new WorkoutExerciseCreateDto { ExerciseId = plankId, Sets = 3, Reps = 10 };

            await Assert.ThrowsAsync<KeyNotFoundException>(() => db.WorkoutPlans.AddExerciseAsync(9999, dto));

            dto.ExerciseId = 9999;
            await Assert.ThrowsAsync<KeyNotFoundException>(() => db.WorkoutPlans.AddExerciseAsync(planId, dto));
        }

        [Fact]
        public async Task UpdateExercise_ChangesTheSettings()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var planId = await PlanIdAsync(db, "Upper Body Strength");
            var benchId = await ExerciseIdAsync(db, "Bench Press");

            var updated = await db.WorkoutPlans.UpdateExerciseAsync(planId, benchId, new WorkoutExerciseUpdateDto
            {
                Sets = 5,
                Reps = 5,
                WeightKg = 80,
                RestSeconds = 150
            });

            Assert.Equal(5, updated.Sets);
            Assert.Equal(80m, updated.WeightKg);

            var plan = await db.WorkoutPlans.GetByIdAsync(planId);
            Assert.Equal(150, plan.Exercises.Single(e => e.ExerciseId == benchId).RestSeconds);
        }

        [Fact]
        public async Task UpdateExercise_NotInThePlan_ThrowsKeyNotFound()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var planId = await PlanIdAsync(db, "Upper Body Strength");
            var squatId = await ExerciseIdAsync(db, "Squat");

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                db.WorkoutPlans.UpdateExerciseAsync(planId, squatId, new WorkoutExerciseUpdateDto
                {
                    Sets = 1,
                    Reps = 1
                }));
        }

        [Fact]
        public async Task RemoveExercise_TakesItOutOfThePlanButKeepsTheExercise()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var planId = await PlanIdAsync(db, "Upper Body Strength");
            var benchId = await ExerciseIdAsync(db, "Bench Press");

            await db.WorkoutPlans.RemoveExerciseAsync(planId, benchId);

            var plan = await db.WorkoutPlans.GetByIdAsync(planId);
            Assert.Single(plan.Exercises);
            Assert.True(await db.Context.Exercises.AnyAsync(e => e.ExerciseId == benchId));
        }

        [Fact]
        public async Task RemoveExercise_ThenDeletingTheExercise_Works()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var planId = await PlanIdAsync(db, "Beginner Full Body");
            var pushUpId = await ExerciseIdAsync(db, "Push Up");

            await db.WorkoutPlans.RemoveExerciseAsync(planId, pushUpId);
            await db.Exercises.DeleteAsync(pushUpId);

            Assert.False(await db.Context.Exercises.AnyAsync(e => e.ExerciseId == pushUpId));
        }

        [Fact]
        public async Task Delete_RemovesThePlanAndItsExercises()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var planId = await PlanIdAsync(db, "Upper Body Strength");

            await db.WorkoutPlans.DeleteAsync(planId);

            Assert.False(await db.Context.WorkoutPlans.AnyAsync(p => p.WorkoutPlanId == planId));
            Assert.False(await db.Context.WorkoutExercises.AnyAsync(we => we.WorkoutPlanId == planId));
        }
    }
}
