using Microsoft.AspNetCore.Authorization;

namespace SupportTicketSystem.Api.Attributes
{
    public class HasPermissionAttribute : AuthorizeAttribute
    {
        public HasPermissionAttribute(string permission)
        {
            // Points at the policy with the same name that Program.cs registers.
            Policy = permission;
        }
    }
}
