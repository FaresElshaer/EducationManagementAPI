using Microsoft.AspNetCore.Identity;

namespace EducationManagementAPIs.Models
{
    public class ApplicationRole : IdentityRole<int>
    {
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }
}
