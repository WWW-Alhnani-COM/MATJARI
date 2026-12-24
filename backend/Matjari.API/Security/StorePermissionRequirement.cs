using Microsoft.AspNetCore.Authorization;
namespace Matjari.API.Security;
public sealed record StorePermissionRequirement(string PermissionKey) : IAuthorizationRequirement;
