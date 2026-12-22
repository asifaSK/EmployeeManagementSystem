namespace EmployeeManagement.API.DTOs
{
    public class EmployeeQueryParametersDto
    {
        // Search by employee name or email
        public string? SearchTerm { get; set; }

        // Filter by department
        public int? DepartmentId { get; set; }

        // Filter by designation
        public int? DesignationId { get; set; }

        // Filter by active status
        public bool? IsActive { get; set; }

        // Sorting
        public string SortBy { get; set; } = "EmployeeId";

        public string SortOrder { get; set; } = "asc";

        // Pagination
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
