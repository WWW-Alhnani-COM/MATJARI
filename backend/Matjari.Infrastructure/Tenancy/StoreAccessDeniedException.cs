namespace Matjari.Infrastructure.Tenancy;
public sealed class StoreAccessDeniedException : Exception
{
    public StoreAccessDeniedException() : base("The authenticated user does not have the required access to this store.") { }
}
