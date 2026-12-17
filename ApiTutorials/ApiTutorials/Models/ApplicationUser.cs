
using Microsoft.AspNetCore.Identity;

namespace EducationManagementAPIs.Models
{
    public class ApplicationUser : IdentityUser<int>
    {
        public int UserAge { get; set; }
    }
}
