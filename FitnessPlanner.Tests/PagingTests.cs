using FitnessPlanner.BLL;

namespace FitnessPlanner.Tests
{
    public class PagingTests
    {
        [Theory]
        [InlineData(1, 10, 1, 10)]
        [InlineData(3, 25, 3, 25)]
        [InlineData(0, 10, 1, 10)]
        [InlineData(-5, 10, 1, 10)]
        [InlineData(1, 0, 1, 10)]
        [InlineData(1, -1, 1, 10)]
        [InlineData(1, 100, 1, 100)]
        [InlineData(1, 101, 1, 100)]
        [InlineData(1, 1000000, 1, 100)]
        public void Normalize_KeepsValidValuesAndFixesInvalidOnes(
            int pageNumber, int pageSize, int expectedPage, int expectedSize)
        {
            var (page, size) = Paging.Normalize(pageNumber, pageSize);

            Assert.Equal(expectedPage, page);
            Assert.Equal(expectedSize, size);
        }
    }
}
