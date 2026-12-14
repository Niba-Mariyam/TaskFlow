using Microsoft.AspNetCore.Identity;

namespace TaskFlow.Api.Entities
{
    public class AppUser:IdentityUser<int>
    {
        public string FullName { get; set; } = string.Empty;
    }
}
