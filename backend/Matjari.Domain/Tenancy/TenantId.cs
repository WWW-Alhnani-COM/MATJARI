namespace Matjari.Domain.Tenancy;

/// <summary>Strongly typed store identifier. Instances can only be created with a non-empty value.</summary>
public sealed record TenantId
{
    public Guid Value { get; }

    private TenantId(Guid value) => Value = value;

    public static TenantId From(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("Tenant identifier cannot be empty.", nameof(value));
        }

        return new TenantId(value);
    }

    public override string ToString() => Value.ToString();
}
