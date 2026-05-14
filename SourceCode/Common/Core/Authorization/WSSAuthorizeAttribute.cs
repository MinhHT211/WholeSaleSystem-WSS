
using Core.EnumModels;

namespace Core.Authorization
{
    /// <summary>
    /// Custom authorization attribute that generates role names from SystemFunction and Permission enums.
    /// Supports multiple roles with OR logic (user needs ANY of the specified roles).
    /// </summary>
    public class WSSAuthorizeAttribute : AuthorizeAttribute
    {
        /// <summary>
        /// Single function with ALL permissions (OR logic)
        /// Example: [SBSAuthorize(eSystemFunction.AccountGroup)]
        /// </summary>
        public WSSAuthorizeAttribute(eSystemFunction sysFunction)
        {
            var allPermissions = Enum.GetValues<ePermission>();
            var roles = allPermissions
                .Select(p => StringHelper.GeneratePolicy(sysFunction.ToString(), p.ToString()))
                .ToList();
            Roles = string.Join(",", roles);
        }

        /// <summary>
        /// Multiple functions with ALL permissions (OR logic)
        /// Example: [SBSAuthorize(eSystemFunction.AccountGroup, eSystemFunction.Account)]
        /// </summary>
        public WSSAuthorizeAttribute(params eSystemFunction[] sysFunctions)
        {
            var allPermissions = Enum.GetValues<ePermission>();
            var roles = sysFunctions
                .SelectMany(f => allPermissions
                    .Select(p => StringHelper.GeneratePolicy(f.ToString(), p.ToString())))
                .ToList();
            Roles = string.Join(",", roles);
        }

        /// <summary>
        /// Single role authorization: Requires specific function + permission
        /// Example: [SBSAuthorize(eSystemFunction.AccountGroup, ePermission.View)]
        /// </summary>
        public WSSAuthorizeAttribute(eSystemFunction sysFunction, ePermission permission)
        {
            Roles = StringHelper.GeneratePolicy(sysFunction.ToString(), permission.ToString());
        }

        /// <summary>
        /// Single function with multiple permissions (OR logic)
        /// Example: [SBSAuthorize(eSystemFunction.AccountGroup, ePermission.View, ePermission.Update)]
        /// </summary>
        public WSSAuthorizeAttribute(eSystemFunction sysFunction, params ePermission[] permissions)
        {
            var roles = permissions
                .Select(p => StringHelper.GeneratePolicy(sysFunction.ToString(), p.ToString()))
                .ToList();
            Roles = string.Join(",", roles);
        }

        /// <summary>
        /// Multiple function+permission pairs (OR logic)
        /// Example: [SBSAuthorize(new[] { eSystemFunction.AccountGroup, eSystemFunction.Account }, ePermission.View)]
        /// </summary>
        public WSSAuthorizeAttribute(eSystemFunction[] sysFunctions, ePermission permission)
        {
            var roles = sysFunctions
                .Select(f => StringHelper.GeneratePolicy(f.ToString(), permission.ToString()))
                .ToList();
            Roles = string.Join(",", roles);
        }

        /// <summary>
        /// Single function + permission with additional base roles (OR logic)
        /// Example: [SBSAuthorize(eSystemFunction.AccountGroup, ePermission.View, "admin", "manager")]
        /// </summary>
        public WSSAuthorizeAttribute(eSystemFunction sysFunction, ePermission permission, params string[] additionalRoles)
        {
            var generatedRole = StringHelper.GeneratePolicy(sysFunction.ToString(), permission.ToString());
            var allRoles = new List<string> { generatedRole };
            allRoles.AddRange(additionalRoles);
            Roles = string.Join(",", allRoles);
        }

        /// <summary>
        /// Include admin role automatically (common pattern)
        /// Example: [SBSAuthorize(eSystemFunction.AccountGroup, ePermission.View, includeAdmin: true)]
        /// </summary>
        public WSSAuthorizeAttribute(eSystemFunction sysFunction, ePermission permission, bool includeAdmin)
        {
            var generatedRole = StringHelper.GeneratePolicy(sysFunction.ToString(), permission.ToString());
            Roles = includeAdmin ? $"{generatedRole},admin" : generatedRole;
        }

        /// <summary>
        /// Include admin and manager roles automatically
        /// Example: [SBSAuthorize(eSystemFunction.AccountGroup, ePermission.View, includeAdmin: true, includeManager: true)]
        /// </summary>
        public WSSAuthorizeAttribute(eSystemFunction sysFunction, ePermission permission, bool includeAdmin, bool includeManager)
        {
            var generatedRole = StringHelper.GeneratePolicy(sysFunction.ToString(), permission.ToString());
            var roles = new List<string> { generatedRole };

            if (includeAdmin) roles.Add("admin");
            if (includeManager) roles.Add("manager");

            Roles = string.Join(",", roles);
        }

        /// <summary>
        /// Single function with ALL permissions + additional base roles (OR logic)
        /// Example: [SBSAuthorize(eSystemFunction.AccountGroup, "admin", "manager")]
        /// </summary>
        public WSSAuthorizeAttribute(eSystemFunction sysFunction, params string[] additionalRoles)
        {
            var allPermissions = Enum.GetValues<ePermission>();
            var roles = allPermissions
                .Select(p => StringHelper.GeneratePolicy(sysFunction.ToString(), p.ToString()))
                .ToList();
            roles.AddRange(additionalRoles);
            Roles = string.Join(",", roles);
        }
    }
}