using System.Text.Json;
using FitnessPlanner.API.ExceptionHandlers;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace FitnessPlanner.Tests
{
    public class GlobalExceptionHandlerTests
    {
        private static async Task<(int Status, string Title, string Detail)> HandleAsync(Exception exception)
        {
            var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            var handled = await handler.TryHandleAsync(context, exception, CancellationToken.None);

            Assert.True(handled);

            context.Response.Body.Position = 0;
            using var json = await JsonDocument.ParseAsync(context.Response.Body);

            return (
                context.Response.StatusCode,
                json.RootElement.GetProperty("title").GetString()!,
                json.RootElement.GetProperty("detail").GetString()!);
        }

        [Fact]
        public async Task KeyNotFound_Returns404WithTheMessage()
        {
            var (status, title, detail) = await HandleAsync(new KeyNotFoundException("Exercise with ID 5 was not found."));

            Assert.Equal(404, status);
            Assert.Equal("Resource not found", title);
            Assert.Equal("Exercise with ID 5 was not found.", detail);
        }

        [Fact]
        public async Task InvalidOperation_Returns409WithTheMessage()
        {
            var (status, title, detail) = await HandleAsync(new InvalidOperationException("Already exists."));

            Assert.Equal(409, status);
            Assert.Equal("Conflict", title);
            Assert.Equal("Already exists.", detail);
        }

        [Fact]
        public async Task DbUpdateException_Returns409WithoutLeakingDatabaseDetails()
        {
            var (status, title, detail) = await HandleAsync(
                new DbUpdateException("FOREIGN KEY constraint failed", new Exception("inner secret")));

            Assert.Equal(409, status);
            Assert.Equal("Conflict", title);
            Assert.DoesNotContain("FOREIGN KEY", detail);
            Assert.DoesNotContain("secret", detail);
        }

        [Fact]
        public async Task UnexpectedException_Returns500WithAGenericMessage()
        {
            var (status, title, detail) = await HandleAsync(new Exception("database password is hunter2"));

            Assert.Equal(500, status);
            Assert.Equal("Internal Server Error", title);
            Assert.Equal("An unexpected error occurred.", detail);
        }
    }
}
