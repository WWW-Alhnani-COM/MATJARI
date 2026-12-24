namespace Matjari.Infrastructure.Tenancy;
public sealed class StoreCreationDeniedException() : Exception("Only an active account can create a store.");
