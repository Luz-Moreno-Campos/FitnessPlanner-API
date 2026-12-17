using FitnessPlanner.BLL.DTOs.Exercises;
using Microsoft.EntityFrameworkCore;

namespace FitnessPlanner.Tests
{
    public class ExerciseServiceTests
    {
        private static async Task<int> MuscleGroupIdAsync(TestDatabase db, string name)
        {
            return (await db.Context.MuscleGroups.SingleAsync(mg => mg.Name == name)).MuscleGroupId;
        }

        [Fact]
        public async Task GetById_ReturnsExerciseWithItsMuscleGroups()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var benchPress = await db.Context.Exercises.SingleAsync(e => e.Name == "Bench Press");

            var dto = await db.Exercises.GetByIdAsync(benchPress.ExerciseId);

            Assert.Equal("Bench Press", dto.Name);
            Assert.Equal(new[] { "Chest", "Shoulders", "Triceps" }, dto.MuscleGroups);
        }

        [Fact]
        public async Task GetById_UnknownId_ThrowsKeyNotFound()
        {
            using var db = await TestDatabase.CreateSeededAsync();

            await Assert.ThrowsAsync<KeyNotFoundException>(() => db.Exercises.GetByIdAsync(9999));
        }

        [Fact]
        public async Task Create_WithMuscleGroups_SavesThem()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var chestId = await MuscleGroupIdAsync(db, "Chest");

            var created = await db.Exercises.CreateAsync(new ExerciseCreateDto
            {
                Name = "Dumbbell Fly",
                Equipment = "Dumbbells",
                MuscleGroupIds = new List<int> { chestId, chestId }
            });

            Assert.Equal(new[] { "Chest" }, created.MuscleGroups);
        }

        [Fact]
        public async Task Create_DuplicateName_ThrowsInvalidOperation()
        {
            using var db = await TestDatabase.CreateSeededAsync();

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                db.Exercises.CreateAsync(new ExerciseCreateDto { Name = "Squat", Equipment = "Barbell" }));
        }

        [Fact]
        public async Task Create_UnknownMuscleGroup_ThrowsKeyNotFound()
        {
            using var db = await TestDatabase.CreateSeededAsync();

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                db.Exercises.CreateAsync(new ExerciseCreateDto
                {
                    Name = "Mystery Move",
                    Equipment = "None",
                    MuscleGroupIds = new List<int> { 9999 }
                }));
        }

        [Fact]
        public async Task Update_NullMuscleGroupIds_KeepsCurrentMuscleGroups()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var plank = await db.Context.Exercises.SingleAsync(e => e.Name == "Plank");

            var updated = await db.Exercises.UpdateAsync(plank.ExerciseId, new ExerciseUpdateDto
            {
                Name = "Forearm Plank",
                Equipment = "None",
                MuscleGroupIds = null
            });

            Assert.Equal("Forearm Plank", updated.Name);
            Assert.Equal(new[] { "Core" }, updated.MuscleGroups);
        }

        [Fact]
        public async Task Update_ReplacesMuscleGroups()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var plank = await db.Context.Exercises.SingleAsync(e => e.Name == "Plank");
            var glutesId = await MuscleGroupIdAsync(db, "Glutes");

            var updated = await db.Exercises.UpdateAsync(plank.ExerciseId, new ExerciseUpdateDto
            {
                Name = "Plank",
                Equipment = "None",
                MuscleGroupIds = new List<int> { glutesId }
            });

            Assert.Equal(new[] { "Glutes" }, updated.MuscleGroups);
        }

        [Fact]
        public async Task Update_NameOfAnotherExercise_ThrowsInvalidOperation()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var plank = await db.Context.Exercises.SingleAsync(e => e.Name == "Plank");

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                db.Exercises.UpdateAsync(plank.ExerciseId, new ExerciseUpdateDto
                {
                    Name = "Squat",
                    Equipment = "None"
                }));
        }

        [Fact]
        public async Task Update_KeepingItsOwnName_IsAllowed()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var plank = await db.Context.Exercises.SingleAsync(e => e.Name == "Plank");

            var updated = await db.Exercises.UpdateAsync(plank.ExerciseId, new ExerciseUpdateDto
            {
                Name = "Plank",
                Description = "New description",
                Equipment = "None"
            });

            Assert.Equal("New description", updated.Description);
        }

        [Fact]
        public async Task Delete_ExerciseNotUsedInAPlan_RemovesIt()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var plank = await db.Context.Exercises.SingleAsync(e => e.Name == "Plank");

            await db.Exercises.DeleteAsync(plank.ExerciseId);

            Assert.False(await db.Context.Exercises.AnyAsync(e => e.Name == "Plank"));
        }

        [Fact]
        public async Task Delete_ExerciseUsedInAPlan_ThrowsDbUpdateException()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var pushUp = await db.Context.Exercises.SingleAsync(e => e.Name == "Push Up");

            // Every API request gets a fresh context, so nothing is tracked yet:
            // the database itself refuses the delete (Restrict foreign key).
            db.Context.ChangeTracker.Clear();

            // The API turns this exception into a 409 Conflict (see GlobalExceptionHandlerTests).
            await Assert.ThrowsAsync<DbUpdateException>(() => db.Exercises.DeleteAsync(pushUp.ExerciseId));
        }

        [Fact]
        public async Task Search_ByMuscleGroup_ReturnsOnlyMatchingExercises()
        {
            using var db = await TestDatabase.CreateSeededAsync();

            var results = await db.Exercises.SearchAsync("Chest", null, 1, 10);

            Assert.Equal(new[] { "Bench Press", "Push Up" }, results.Select(e => e.Name));
        }

        [Fact]
        public async Task Search_ByMuscleGroupAndEquipment_CombinesBothFilters()
        {
            using var db = await TestDatabase.CreateSeededAsync();

            var results = await db.Exercises.SearchAsync("Back", "Barbell", 1, 10);

            Assert.Equal(new[] { "Deadlift" }, results.Select(e => e.Name));
        }

        [Fact]
        public async Task Search_Pages_AreOrderedAndDoNotOverlap()
        {
            using var db = await TestDatabase.CreateSeededAsync();

            var page1 = await db.Exercises.SearchAsync(null, null, 1, 3);
            var page2 = await db.Exercises.SearchAsync(null, null, 2, 3);
            var page3 = await db.Exercises.SearchAsync(null, null, 3, 3);

            Assert.Equal(3, page1.Count);
            Assert.Equal(3, page2.Count);
            Assert.Equal(2, page3.Count);

            var allIds = page1.Concat(page2).Concat(page3).Select(e => e.ExerciseId).ToList();
            Assert.Equal(8, allIds.Distinct().Count());
            Assert.Equal(allIds.OrderBy(id => id), allIds);
        }

        [Fact]
        public async Task GetAll_HugePageSize_IsCapped()
        {
            using var db = await TestDatabase.CreateSeededAsync();

            for (var i = 0; i < 120; i++)
            {
                await db.Exercises.CreateAsync(new ExerciseCreateDto
                {
                    Name = $"Extra Exercise {i}",
                    Equipment = "None"
                });
            }

            var results = await db.Exercises.GetAllAsync(1, 1_000_000);

            Assert.Equal(100, results.Count);
        }
    }
}
