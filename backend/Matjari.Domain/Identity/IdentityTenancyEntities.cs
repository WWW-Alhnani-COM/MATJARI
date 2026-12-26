namespace Matjari.Domain.Identity;
public sealed class User
{
    private User() { }
    public User(Guid id, string? normalizedEmail, string? normalizedPhone, string status, DateTimeOffset createdAt, string? passwordHash = null)
    { Id=id; NormalizedEmail=normalizedEmail; NormalizedPhone=normalizedPhone; Status=status; CreatedAt=createdAt; PasswordHash=passwordHash; }
    public Guid Id { get; private set; }
    public string? NormalizedEmail { get; private set; }
    public string? NormalizedPhone { get; private set; }
    public string Status { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }
    public string? PasswordHash { get; private set; }
    public DateTimeOffset? EmailVerifiedAt { get; private set; }
    public void SetPasswordHash(string passwordHash) { ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash); PasswordHash=passwordHash; }
    public void MarkEmailVerified(DateTimeOffset verifiedAt) => EmailVerifiedAt=verifiedAt;
}
public sealed class UserSession
{
    private UserSession() { }
    public UserSession(Guid id, Guid userId, string tokenHash, DateTimeOffset createdAt, DateTimeOffset expiresAt)
    { Id=id; UserId=userId; TokenHash=tokenHash; CreatedAt=createdAt; ExpiresAt=expiresAt; }
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? LastSeenAt { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }
    public void Revoke(DateTimeOffset revokedAt) => RevokedAt ??= revokedAt;
}
public sealed class Store
{
    private Store() { }
    public Store(Guid id, string slug, string name, string status, string defaultCurrency, string defaultLocale, DateTimeOffset createdAt, string? description = null)
    { Id=id; Slug=slug; Name=name; Status=status; DefaultCurrency=defaultCurrency; DefaultLocale=defaultLocale; CreatedAt=createdAt; Description=description; }
    public Guid Id { get; private set; }
    public string Slug { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public string Status { get; private set; } = null!;
    public string DefaultCurrency { get; private set; } = null!;
    public string DefaultLocale { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }
    public Guid? ActivityCategoryId { get; private set; }
    public void SetActivityCategory(Guid activityCategoryId) { if (activityCategoryId == Guid.Empty) throw new ArgumentException("Activity category is required.", nameof(activityCategoryId)); ActivityCategoryId = activityCategoryId; }
    public void UpdateIdentity(string name, string? description)
    {
        var normalizedName = (name ?? string.Empty).Trim();
        var normalizedDescription = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        if (normalizedName.Length is < 2 or > 160) throw new ArgumentException("Store name must contain between 2 and 160 characters.", nameof(name));
        if (normalizedDescription?.Length > 1000) throw new ArgumentException("Store description cannot exceed 1000 characters.", nameof(description));
        Name = normalizedName;
        Description = normalizedDescription;
    }

    /// <summary>Moves a fully validated draft store into the published state.</summary>
    public void MarkPublished(DateTimeOffset publishedAt)
    {
        if (Status != "draft")
            throw new InvalidOperationException("Only draft stores can be published.");
        Status = "active";
    }
}
public sealed class StoreOwnership
{
    private StoreOwnership() { }
    public StoreOwnership(Guid storeId, Guid userId, string ownershipType, DateTimeOffset createdAt)
    { StoreId=storeId; UserId=userId; OwnershipType=ownershipType; CreatedAt=createdAt; }
    public Guid StoreId { get; private set; }
    public Guid UserId { get; private set; }
    public string OwnershipType { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }
}
public sealed class StoreMembership
{
    private StoreMembership() { }
    public StoreMembership(Guid id, Guid storeId, Guid userId, string status, DateTimeOffset createdAt)
    { Id=id; StoreId=storeId; UserId=userId; Status=status; CreatedAt=createdAt; }
    public Guid Id { get; private set; }
    public Guid StoreId { get; private set; }
    public Guid UserId { get; private set; }
    public string Status { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }
}
public sealed class Role
{
    private Role() { }
    public Role(Guid id, Guid storeId, string key, string name, string scope, DateTimeOffset createdAt)
    { Id=id; StoreId=storeId; Key=key; Name=name; Scope=scope; CreatedAt=createdAt; }
    public Guid Id { get; private set; }
    public Guid StoreId { get; private set; }
    public string Key { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string Scope { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }
}
public sealed class Permission
{
    private Permission() { }
    public Permission(Guid id, string key, string description) { Id=id; Key=key; Description=description; }
    public Guid Id { get; private set; }
    public string Key { get; private set; } = null!;
    public string Description { get; private set; } = null!;
}
public sealed class MembershipRole
{
    private MembershipRole() { }
    public MembershipRole(Guid storeId, Guid membershipId, Guid roleId) { StoreId=storeId; MembershipId=membershipId; RoleId=roleId; }
    public Guid StoreId { get; private set; }
    public Guid MembershipId { get; private set; }
    public Guid RoleId { get; private set; }
}
public sealed class RolePermission
{
    private RolePermission() { }
    public RolePermission(Guid storeId, Guid roleId, Guid permissionId) { StoreId=storeId; RoleId=roleId; PermissionId=permissionId; }
    public Guid StoreId { get; private set; }
    public Guid RoleId { get; private set; }
    public Guid PermissionId { get; private set; }
}
public sealed class StoreDomain
{
    private StoreDomain() { }
    public StoreDomain(Guid id, Guid storeId, string hostname, string verificationStatus, string sslStatus, DateTimeOffset createdAt)
    { Id=id; StoreId=storeId; Hostname=hostname; VerificationStatus=verificationStatus; SslStatus=sslStatus; CreatedAt=createdAt; }
    public Guid Id { get; private set; }
    public Guid StoreId { get; private set; }
    public string Hostname { get; private set; } = null!;
    public string VerificationStatus { get; private set; } = null!;
    public string SslStatus { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }
}

public sealed class AuditEvent
{
 private AuditEvent() { }
 public AuditEvent(Guid id, Guid storeId, Guid actorUserId, string action, string resourceType, Guid resourceId, DateTimeOffset occurredAt, string? correlationId, string? ipAddress, string? userAgent, string metadataJson)
 { Id=id; StoreId=storeId; ActorUserId=actorUserId; Action=action; ResourceType=resourceType; ResourceId=resourceId; OccurredAt=occurredAt; CorrelationId=correlationId; IpAddress=ipAddress; UserAgent=userAgent; MetadataJson=metadataJson; }
 public Guid Id { get; private set; } public Guid StoreId { get; private set; } public Guid ActorUserId { get; private set; }
 public string Action { get; private set; } = null!; public string ResourceType { get; private set; } = null!; public Guid ResourceId { get; private set; }
 public DateTimeOffset OccurredAt { get; private set; } public string? CorrelationId { get; private set; } public string? IpAddress { get; private set; }
 public string? UserAgent { get; private set; } public string MetadataJson { get; private set; } = "{}";
}

public sealed class StoreOnboardingStep
{
    private StoreOnboardingStep() { }
    public StoreOnboardingStep(Guid storeId, string stepKey, int sortOrder, string status, bool isRequired, DateTimeOffset updatedAt, DateTimeOffset? completedAt = null)
    { StoreId=storeId; StepKey=stepKey; SortOrder=sortOrder; Status=status; IsRequired=isRequired; UpdatedAt=updatedAt; CompletedAt=completedAt; }
    public Guid StoreId { get; private set; }
    public string StepKey { get; private set; } = null!;
    public int SortOrder { get; private set; }
    public string Status { get; private set; } = null!;
    public bool IsRequired { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public void SetProgress(string status, DateTimeOffset updatedAt)
    {
        if (Status == "completed") throw new InvalidOperationException("A completed onboarding step cannot be reopened.");
        if (status is not ("in_progress" or "deferred")) throw new ArgumentOutOfRangeException(nameof(status));
        if (status == "deferred" && IsRequired)
            throw new InvalidOperationException("Required onboarding steps cannot be deferred.");
        Status=status; UpdatedAt=updatedAt;
    }
    public void MarkCompleted(DateTimeOffset completedAt)
    { Status="completed"; UpdatedAt=completedAt; CompletedAt=completedAt; }
}
