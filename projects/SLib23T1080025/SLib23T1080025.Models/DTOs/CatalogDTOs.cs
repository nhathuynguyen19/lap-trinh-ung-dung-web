using SLib23T1080025.Models.Entities;
namespace SLib23T1080025.Models.DTOs;
public class PublisherDTO : Publisher { public int UsageCount { get; set; } public int SecondaryUsageCount { get; set; } }
public class AuthorDTO : Author { public int UsageCount { get; set; } public int SecondaryUsageCount { get; set; } }
public class CategoryDTO : Category { public int UsageCount { get; set; } public int SecondaryUsageCount { get; set; } public string? ParentCategoryName { get; set; } }
public class LanguageDTO : Language { public int UsageCount { get; set; } public int SecondaryUsageCount { get; set; } }
public class MemberTypeDTO : MemberType { public int UsageCount { get; set; } public int SecondaryUsageCount { get; set; } }
public class LocationDTO : Location { public int UsageCount { get; set; } public int SecondaryUsageCount { get; set; } }
