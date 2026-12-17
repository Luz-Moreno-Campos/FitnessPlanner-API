using FitnessPlanner.BLL.DTOs.Users;

namespace FitnessPlanner.Tests
{
    public class UserServiceTests
    {
        [Fact]
        public async Task Create_ThenGetById_ReturnsTheUser()
        {
            using var db = await TestDatabase.CreateSeededAsync();

            var created = await db.Users.CreateAsync(new UserCreateDto
            {
                FirstName = "Ana",
                LastName = "Lopez",
                Email = "ana.lopez@email.com"
            });

            var found = await db.Users.GetByIdAsync(created.UserId);

            Assert.Equal("ana.lopez@email.com", found.Email);
        }

        [Fact]
        public async Task Create_DuplicateEmail_ThrowsInvalidOperation()
        {
            using var db = await TestDatabase.CreateSeededAsync();

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                db.Users.CreateAsync(new UserCreateDto
                {
                    FirstName = "Other",
                    LastName = "John",
                    Email = "john.smith@email.com"
                }));
        }

        [Fact]
        public async Task GetById_UnknownId_ThrowsKeyNotFound()
        {
            using var db = await TestDatabase.CreateSeededAsync();

            await Assert.ThrowsAsync<KeyNotFoundException>(() => db.Users.GetByIdAsync(9999));
        }

        [Fact]
        public async Task Delete_RemovesTheUsersPlans()
        {
            using var db = await TestDatabase.CreateSeededAsync();
            var john = (await db.Users.GetAllAsync(1, 10)).Single(u => u.FirstName == "John");

            await db.Users.DeleteAsync(john.UserId);

            Assert.DoesNotContain(await db.WorkoutPlans.GetAllAsync(1, 10), p => p.UserId == john.UserId);
        }

        [Fact]
        public async Task Delete_UnknownId_ThrowsKeyNotFound()
        {
            using var db = await TestDatabase.CreateSeededAsync();

            await Assert.ThrowsAsync<KeyNotFoundException>(() => db.Users.DeleteAsync(9999));
        }
    }
}
