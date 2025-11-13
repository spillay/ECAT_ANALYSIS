namespace Nop.Plugin.SITA.Core.Models
{
    /// <summary>
    /// Data Transfer Object for Preferential Goals
    /// </summary>
    public record PreferentialGoalDto(
        int? Id, 
        int RfqId, 
        string PreferentialGoal, 
        string PreferentialGoalDisplayName, 
        string Percentage, 
        decimal Points, 
        Guid? DraftKey, 
        string RequiredDocuments);

    /// <summary>
    /// Data Transfer Object for Preferential Goal Types
    /// </summary>
    public record PreferentialGoalTypeDto(
        int Id,
        string GoalKey,
        string DisplayName,
        string Description,
        bool IsActive,
        bool IsSystemDefined,
        int DisplayOrder);

    /// <summary>
    /// Request model for validating custom goals
    /// </summary>
    public class CustomGoalValidationRequest
    {
        public string GoalName { get; set; }
    }

    /// <summary>
    /// Request model for adding custom goals
    /// </summary>
    public class AddCustomGoalRequest
    {
        public string GoalName { get; set; }
    }

    // Required Documents DTOs
    
    /// <summary>
    /// Data Transfer Object for Required Document Types
    /// </summary>
    public record RequiredDocumentTypeDto(
        int Id,
        string DocumentKey,
        string DisplayName,
        string Description,
        bool IsActive,
        bool IsSystemDefined,
        int DisplayOrder,
        string Category,
        bool IsCommonlyRequired);

    /// <summary>
    /// Request model for validating custom documents
    /// </summary>
    public class CustomDocumentValidationRequest
    {
        public string DocumentName { get; set; }
        public string Category { get; set; }
    }

    /// <summary>
    /// Request model for adding custom documents
    /// </summary>
    public class AddCustomDocumentRequest
    {
        public string DocumentName { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public bool IsCommonlyRequired { get; set; }
    }
}