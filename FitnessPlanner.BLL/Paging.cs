namespace FitnessPlanner.BLL
{
    /// <summary>Normalizes the page number and size received from the API.</summary>
    public static class Paging
    {
        public const int DefaultPageSize = 10;
        public const int MaxPageSize = 100;

        public static (int PageNumber, int PageSize) Normalize(int pageNumber, int pageSize)
        {
            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            if (pageSize < 1)
            {
                pageSize = DefaultPageSize;
            }
            else if (pageSize > MaxPageSize)
            {
                pageSize = MaxPageSize;
            }

            return (pageNumber, pageSize);
        }
    }
}
