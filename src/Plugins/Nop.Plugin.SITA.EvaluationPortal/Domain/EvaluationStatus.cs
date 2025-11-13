namespace Nop.Plugin.SITA.Core.Domain
{
    /// <summary>
    /// Represents Evaluation status enumeration
    /// </summary>
    public enum EvaluationStatus
    {
        NotStarted = 10,
        PreEvaluationPending = 15,
        PreEvaluationInProgress = 18,
        PreEvaluationCompleted = 19,
        InProgress = 20,
        Disqualified = 30,
        Qualified = 40,
        Awarded = 50,
    }
}
