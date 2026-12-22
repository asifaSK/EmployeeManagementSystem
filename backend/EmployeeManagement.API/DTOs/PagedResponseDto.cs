namespace EmployeeManagement.API.DTOs
{
    public class PagedResponseDto<T>
    {
        // Records for the current page
        public List<T> Data { get; set; } = new();

        // Total records available
        public int TotalRecords { get; set; }

        // Current page number
        public int PageNumber { get; set; }

        // Number of records per page
        public int PageSize { get; set; }

        // Total number of pages
        public int TotalPages { get; set; }

        // Check whether a previous page exists
        public bool HasPreviousPage =>
            PageNumber > 1;

        // Check whether a next page exists
        public bool HasNextPage =>
            PageNumber < TotalPages;
    }
}
