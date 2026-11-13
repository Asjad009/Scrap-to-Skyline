using System;

namespace Studio.Core.Objectives
{
    /// <summary>
    /// Theme-neutral objective contract for tracking and evaluating material requirements and deposits.
    /// Pure core domain contract; does not reference any game-specific entities or restoration types.
    /// </summary>
    public interface IObjectiveEvaluator
    {
        string ObjectiveId { get; }
        bool IsComplete { get; }
        int GetRequired(int materialId);
        int GetDelivered(int materialId);
        int GetRemaining(int materialId);
        int EvaluateDeposit(int materialId, int heldCount);
        bool TryDeposit(int materialId, int count);
    }
}
