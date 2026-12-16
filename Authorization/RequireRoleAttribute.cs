using System;

namespace PreasticWeb.Authorization
{
    /// <summary>
    /// Marks a Razor Page as requiring authentication.
    /// If Role is specified, only that role can access it.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class RequireRoleAttribute : Attribute
    {
        public string? Role { get; }

        // No role = any logged-in user
        public RequireRoleAttribute()
        {
        }

        // Role specified = only that specific role
        public RequireRoleAttribute(string role)
        {
            Role = role;
        }
    }
}