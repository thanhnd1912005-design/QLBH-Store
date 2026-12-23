using System.Text.Json.Serialization;
namespace QLBH.Domain;

public record AccountRow(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? Id,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? FullName,
    string Email,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Role,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? IsActive,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] int? Sessions);

public record SessionRow(Guid Id, DateTime CreatedAt, DateTime ExpiresAt, DateTime? RevokedAt, bool IsActive);
