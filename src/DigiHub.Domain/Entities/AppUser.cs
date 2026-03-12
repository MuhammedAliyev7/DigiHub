using DigiHub.Domain.Common;
using DigiHub.Domain.Enums;

namespace DigiHub.Domain.Entities;

public class AppUser : AuditableEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.User;

    public ICollection<PcBuild> Builds { get; set; } = new List<PcBuild>();
    public ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();
    public ICollection<ProductQuestion> Questions { get; set; } = new List<ProductQuestion>();
}
