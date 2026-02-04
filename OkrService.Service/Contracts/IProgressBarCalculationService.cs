using OKRService.EF;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OKRService.Service.Contracts
{
    public interface IProgressBarCalculationService
    {
        Task<KrCalculationResponse> UpdateKrValue(KrValueUpdate krValueUpdate, UserIdentity userIdentity, string token, GoalKey goalKeyRecord = null, bool isScoreUpdate = false, bool isEngagement = false, bool isScoreRoleOverRequired = false, decimal remainingParentKrScore = 0, bool IsContriMetricValueChanged = false);
        void UpdateGoalKeyAndMaintainHistory(GoalKey goalKey, UserIdentity userIdentity);
        Task<List<KrCalculationAlignmentMapResponse>> UpdateKrValueAlignmentMap(KrValueUpdate krValueUpdate, UserIdentity userIdentity, string token, GoalKey goalKeyRecord = null, bool isScoreUpdate = false);
        GoalObjective UpdateGoalObjectScore(GoalKey goalKey, TeamCycleDetails currentCycle);
        void MaintainGoalKeyHistory(GoalKey goalKey, UserIdentity userIdentity);
        decimal Score(GoalKey goalKey, decimal myScore, decimal totalProgressToAchive, decimal ownProgress, decimal ownProgressToAchive);
        Task<bool> UpdatePercentageScore(int cycleId);
        Task<bool> UpdateContributorValueOfPercentage();
    }
}
