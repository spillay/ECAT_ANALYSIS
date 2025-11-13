using Nop.Plugin.SITA.EvaluationPortal.Domain;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    /// <summary>
    /// Represents an event that occurs when an evaluation message is sent
    /// </summary>
    public class EvaluationMessageSentEvent
    {
        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="evaluationMessage">Evaluation message</param>
        public EvaluationMessageSentEvent(EvaluationMessage evaluationMessage)
        {
            EvaluationMessage = evaluationMessage;
        }

        /// <summary>
        /// Gets the evaluation message
        /// </summary>
        public EvaluationMessage EvaluationMessage { get; }
    }

    /// <summary>
    /// Represents an event that occurs when an evaluation reply is received
    /// </summary>
    public class EvaluationReplyReceivedEvent
    {
        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="evaluationMessage">Evaluation reply message</param>
        public EvaluationReplyReceivedEvent(EvaluationMessage evaluationMessage)
        {
            EvaluationMessage = evaluationMessage;
        }

        /// <summary>
        /// Gets the evaluation reply message
        /// </summary>
        public EvaluationMessage EvaluationMessage { get; }
    }
}
