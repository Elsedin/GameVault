using Market.Domain.Common;

namespace Market.Domain.Entities.Acquisition;

public class SupplierEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string? ContactPerson { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public bool IsEnabled { get; set; } = true;

    public static class Constraints
    {
        public const int NameMaxLength = 200;
        public const int ContactPersonMaxLength = 200;
        public const int EmailMaxLength = 200;
        public const int PhoneMaxLength = 50;
    }
}
