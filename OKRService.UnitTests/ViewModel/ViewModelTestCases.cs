using OKRService.EF;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Reflection;
using Xunit;
using static OKRService.ViewModel.Request.Gremlin;

namespace OKRService.UnitTests.ViewModel
{
    public class ViewModelTestCases
    {
        [Fact]
        public void AlignKeyResponseModel()
        {
            AlignKeyResponse model = new AlignKeyResponse();
            AlignKeyResponse resultGet = GetModelTestData(model);
            AlignKeyResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void AlignmentMapResponseModel()
        {
            AlignmentMapResponse model = new AlignmentMapResponse();
            AlignmentMapResponse resultGet = GetModelTestData(model);
            AlignmentMapResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void GoalMapAlignmentModel()
        {
            GoalMapAlignment model = new GoalMapAlignment();
            GoalMapAlignment resultGet = GetModelTestData(model);
            GoalMapAlignment resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void AlignOkrResponseModel()
        {
            AlignOkrResponse model = new AlignOkrResponse();
            AlignOkrResponse resultGet = GetModelTestData(model);
            AlignOkrResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void AlignParentRequestModel()
        {
            AlignParentRequest model = new AlignParentRequest();
            AlignParentRequest resultGet = GetModelTestData(model);
            AlignParentRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void AlignResponseModel()
        {
            AlignResponse model = new AlignResponse();
            AlignResponse resultGet = GetModelTestData(model);
            AlignResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void AvgOkrScoreResponseModel()
        {
            AvgOkrScoreResponse model = new AvgOkrScoreResponse();
            AvgOkrScoreResponse resultGet = GetModelTestData(model);
            AvgOkrScoreResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ContributorsDotResponseModel()
        {
            ContributorsDotResponse model = new ContributorsDotResponse();
            ContributorsDotResponse resultGet = GetModelTestData(model);
            ContributorsDotResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ContributorsResponseModel()
        {
            ContributorsResponse model = new ContributorsResponse();
            ContributorsResponse resultGet = GetModelTestData(model);
            ContributorsResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ReportContributorsWithScoreModel()
        {
            ReportContributorsWithScore model = new ReportContributorsWithScore();
            ReportContributorsWithScore resultGet = GetModelTestData(model);
            ReportContributorsWithScore resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void CycleLockDateModel()
        {
            CycleLockDate model = new CycleLockDate();
            CycleLockDate resultGet = GetModelTestData(model);
            CycleLockDate resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void DashboardKeyResponseModel()
        {
            DashboardKeyResponse model = new DashboardKeyResponse();
            DashboardKeyResponse resultGet = GetModelTestData(model);
            DashboardKeyResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void DashboardOkrResponseModel()
        {
            DashboardOkrResponse model = new DashboardOkrResponse();
            DashboardOkrResponse resultGet = GetModelTestData(model);
            DashboardOkrResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void DeleteKrResponseModel()
        {
            DeleteKrResponse model = new DeleteKrResponse();
            DeleteKrResponse resultGet = GetModelTestData(model);
            DeleteKrResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void FeedbackResponseModel()
        {
            FeedbackResponse model = new FeedbackResponse();
            FeedbackResponse resultGet = GetModelTestData(model);
            FeedbackResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void GoalUnlockDateModel()
        {
            GoalUnlockDate model = new GoalUnlockDate();
            GoalUnlockDate resultGet = GetModelTestData(model);
            GoalUnlockDate resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void EmployeeResultModel()
        {
            EmployeeResult model = new EmployeeResult();
            EmployeeResult resultGet = GetModelTestData(model);
            EmployeeResult resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void KeyContributorsResponseModel()
        {
            KeyContributorsResponse model = new KeyContributorsResponse();
            KeyContributorsResponse resultGet = GetModelTestData(model);
            KeyContributorsResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void KeyScoreUpdateModel()
        {
            KeyScoreUpdate model = new KeyScoreUpdate();
            KeyScoreUpdate resultGet = GetModelTestData(model);
            KeyScoreUpdate resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void KrContributorsModel()
        {
            KrContributors model = new KrContributors();
            KrContributors resultGet = GetModelTestData(model);
            KrContributors resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void MailerTemplateModel()
        {
            MailerTemplate model = new MailerTemplate();
            MailerTemplate resultGet = GetModelTestData(model);
            MailerTemplate resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void MailRequestModel()
        {
            MailRequest model = new MailRequest();
            MailRequest resultGet = GetModelTestData(model);
            MailRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void MyGoalDetailResponseModel()
        {
            MyGoalDetailResponse model = new MyGoalDetailResponse();
            MyGoalDetailResponse resultGet = GetModelTestData(model);
            MyGoalDetailResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void GoalKeyDetailsModel()
        {
            GoalKeyDetails model = new GoalKeyDetails();
            GoalKeyDetails resultGet = GetModelTestData(model);
            GoalKeyDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void MyGoalKeyResponseModel()
        {
            MyGoalKeyResponse model = new MyGoalKeyResponse();
            MyGoalKeyResponse resultGet = GetModelTestData(model);
            MyGoalKeyResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void MyGoalOkrResponseModel()
        {
            MyGoalOkrResponse model = new MyGoalOkrResponse();
            MyGoalOkrResponse resultGet = GetModelTestData(model);
            MyGoalOkrResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void MyGoalResponseModel()
        {
            MyGoalResponse model = new MyGoalResponse();
            MyGoalResponse resultGet = GetModelTestData(model);
            MyGoalResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void AlignmentResponseModel()
        {
            AlignmentResponse model = new AlignmentResponse();
            AlignmentResponse resultGet = GetModelTestData(model);
            AlignmentResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void MyGoalsPdfResponseModel()
        {
            MyGoalsPdfResponse model = new MyGoalsPdfResponse();
            MyGoalsPdfResponse resultGet = GetModelTestData(model);
            MyGoalsPdfResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void PdfGoalKeyResponseModel()
        {
            PdfGoalKeyResponse model = new PdfGoalKeyResponse();
            PdfGoalKeyResponse resultGet = GetModelTestData(model);
            PdfGoalKeyResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void PdfOkrResponseModel()
        {
            PdfOkrResponse model = new PdfOkrResponse();
            PdfOkrResponse resultGet = GetModelTestData(model);
            PdfOkrResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void PdfUniqueContributorsResponseModel()
        {
            PdfUniqueContributorsResponse model = new PdfUniqueContributorsResponse();
            PdfUniqueContributorsResponse resultGet = GetModelTestData(model);
            PdfUniqueContributorsResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void MyGoalsRequestModel()
        {
            MyGoalsRequest model = new MyGoalsRequest();
            MyGoalsRequest resultGet = GetModelTestData(model);
            MyGoalsRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ContributorsResponseForPdfModel()
        {
            ContributorPdfResponse model = new ContributorPdfResponse();
            ContributorPdfResponse resultGet = GetModelTestData(model);
            ContributorPdfResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void MyGoalsDetailsModel()
        {
            MyGoalsDetails model = new MyGoalsDetails();
            MyGoalsDetails resultGet = GetModelTestData(model);
            MyGoalsDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void NotificationsCommonRequestModel()
        {
            NotificationsCommonRequest model = new NotificationsCommonRequest();
            NotificationsCommonRequest resultGet = GetModelTestData(model);
            NotificationsCommonRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void NotificationsRequestModel()
        {
            NotificationsRequest model = new NotificationsRequest();
            NotificationsRequest resultGet = GetModelTestData(model);
            NotificationsRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ObjectiveContributorsModel()
        {
            ObjectiveContributors model = new ObjectiveContributors();
            ObjectiveContributors resultGet = GetModelTestData(model);
            ObjectiveContributors resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void OrganizationCycleDetailsModel()
        {
            OrganisationCycleDetails model = new OrganisationCycleDetails();
            OrganisationCycleDetails resultGet = GetModelTestData(model);
            OrganisationCycleDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void CycleDetailsModel()
        {
            CycleDetails model = new CycleDetails();
            CycleDetails resultGet = GetModelTestData(model);
            CycleDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void QuarterDetailsModel()
        {
            QuarterDetails model = new QuarterDetails();
            QuarterDetails resultGet = GetModelTestData(model);
            QuarterDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void PassportEmployeeResponseModel()
        {
            PassportEmployeeResponse model = new PassportEmployeeResponse();
            PassportEmployeeResponse resultGet = GetModelTestData(model);
            PassportEmployeeResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ContactDetailsModel()
        {
            ContactDetails model = new ContactDetails();
            ContactDetails resultGet = GetModelTestData(model);
            ContactDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void PeopleAlignmentResponseModel()
        {
            PeopleAlignmentResponse model = new PeopleAlignmentResponse();
            PeopleAlignmentResponse resultGet = GetModelTestData(model);
            PeopleAlignmentResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void PeopleKeyResponseModel()
        {
            PeopleKeyResponse model = new PeopleKeyResponse();
            PeopleKeyResponse resultGet = GetModelTestData(model);
            PeopleKeyResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void PeopleMapResponseModel()
        {
            PeopleMapResponse model = new PeopleMapResponse();
            PeopleMapResponse resultGet = GetModelTestData(model);
            PeopleMapResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void PeopleOkrResponseModel()
        {
            PeopleOkrResponse model = new PeopleOkrResponse();
            PeopleOkrResponse resultGet = GetModelTestData(model);
            PeopleOkrResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void PeopleResponseModel()
        {
            PeopleResponse model = new PeopleResponse();
            PeopleResponse resultGet = GetModelTestData(model);
            PeopleResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ProgressDetailModel()
        {
            ProgressDetail model = new ProgressDetail();
            ProgressDetail resultGet = GetModelTestData(model);
            ProgressDetail resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ProgressReportResponseModel()
        {
            ProgressReportResponse model = new ProgressReportResponse();
            ProgressReportResponse resultGet = GetModelTestData(model);
            ProgressReportResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void QuarterReportResponseModel()
        {
            QuarterReportResponse model = new QuarterReportResponse();
            QuarterReportResponse resultGet = GetModelTestData(model);
            QuarterReportResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ReportMostLeastObjectiveModel()
        {
            ReportMostLeastObjective model = new ReportMostLeastObjective();
            ReportMostLeastObjective resultGet = GetModelTestData(model);
            ReportMostLeastObjective resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ReportMostLeastObjectiveKeyResultModel()
        {
            ReportMostLeastObjectiveKeyResult model = new ReportMostLeastObjectiveKeyResult();
            ReportMostLeastObjectiveKeyResult resultGet = GetModelTestData(model);
            ReportMostLeastObjectiveKeyResult resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void RoleDetailsModel()
        {
            RoleDetails model = new RoleDetails();
            RoleDetails resultGet = GetModelTestData(model);
            RoleDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void StatusReportResponseModel()
        {
            StatusReportResponse model = new StatusReportResponse();
            StatusReportResponse resultGet = GetModelTestData(model);
            StatusReportResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void UnLockRequestModel()
        {
            UnLockRequest model = new UnLockRequest();
            UnLockRequest resultGet = GetModelTestData(model);
            UnLockRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void UserGoalKeyResponseModel()
        {
            UserGoalKeyResponse model = new UserGoalKeyResponse();
            UserGoalKeyResponse resultGet = GetModelTestData(model);
            UserGoalKeyResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void UserIdentityModel()
        {
            UserIdentity model = new UserIdentity();
            UserIdentity resultGet = GetModelTestData(model);
            UserIdentity resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void UserResponseModel()
        {
            UserResponse model = new UserResponse();
            UserResponse resultGet = GetModelTestData(model);
            UserResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void WeeklyReportResponseModel()
        {
            WeeklyReportResponse model = new WeeklyReportResponse();
            WeeklyReportResponse resultGet = GetModelTestData(model);
            WeeklyReportResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void KrGrowthCycleResponseModel()
        {
            KrGrowthCycleResponse model = new KrGrowthCycleResponse();
            KrGrowthCycleResponse resultGet = GetModelTestData(model);
            KrGrowthCycleResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ModelStateError()
        {
            ModelStateError model = new ModelStateError();
            ModelStateError resultGet = GetModelTestData(model);
            ModelStateError resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]

        public void AssignmentTypeResponse()
        {

            AssignmentTypeResponse model = new AssignmentTypeResponse();
            AssignmentTypeResponse resultGet = GetModelTestData(model);
            AssignmentTypeResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]

        public void MetricDataMasterResponse()
        {

            MetricDataMasterResponse model = new MetricDataMasterResponse();
            MetricDataMasterResponse resultGet = GetModelTestData(model);
            MetricDataMasterResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }


        [Fact]

        public void MetricMasterResponse()
        {

            MetricMasterResponse model = new MetricMasterResponse();
            MetricMasterResponse resultGet = GetModelTestData(model);
            MetricMasterResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }



        [Fact]
        public void OrganizationCycleResponseModel()
        {
            OrganisationCycleResponse model = new OrganisationCycleResponse();
            OrganisationCycleResponse resultGet = GetModelTestData(model);
            OrganisationCycleResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void KrValueUpdateModel()
        {
            KrValueUpdate model = new KrValueUpdate();
            KrValueUpdate resultGet = GetModelTestData(model);
            KrValueUpdate resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void UpdateGoalDescriptionRequestModel()
        {
            UpdateGoalDescriptionRequest model = new UpdateGoalDescriptionRequest();
            UpdateGoalDescriptionRequest resultGet = GetModelTestData(model);
            UpdateGoalDescriptionRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void AddContributorRequestModel()
        {
            AddContributorRequest model = new AddContributorRequest();
            AddContributorRequest resultGet = GetModelTestData(model);
            AddContributorRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }



        [Fact]

        public void AllOkrViewResponseModel()
        {
            AllOkrViewResponse model = new AllOkrViewResponse();
            AllOkrViewResponse resultGet = GetModelTestData(model);
            AllOkrViewResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);

        }
        [Fact]
        public void TeamOkrResponseModel()
        {
            TeamOkrResponse model = new TeamOkrResponse();

            TeamOkrResponse resultGet = GetModelTestData(model);
            TeamOkrResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]

        public void OkrViewResponseModel()
        {
            OkrViewResponse model = new OkrViewResponse();
            OkrViewResponse resultGet = GetModelTestData(model);
            OkrViewResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);

        }
        [Fact]
        public void OkrStatusMasterDetailsModel()
        {
            OkrStatusMasterDetails model = new OkrStatusMasterDetails();

            OkrStatusMasterDetails resultGet = GetModelTestData(model);
            OkrStatusMasterDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]

        public void OkrViewKeyResultsModel()
        {
            OkrViewKeyResults model = new OkrViewKeyResults();
            OkrViewKeyResults resultGet = GetModelTestData(model);
            OkrViewKeyResults resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void LeaderDetailsResponseModel()
        {
            LeaderDetailsResponse model = new LeaderDetailsResponse();

            LeaderDetailsResponse resultGet = GetModelTestData(model);
            LeaderDetailsResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]

        public void OkrViewContributorsModel()
        {
            OkrViewContributors model = new OkrViewContributors();
            OkrViewContributors resultGet = GetModelTestData(model);
            OkrViewContributors resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);

        }

        [Fact]
        public void TeamHeadDetailsModel()
        {
            TeamHeadDetails model = new TeamHeadDetails();
            TeamHeadDetails resultGet = GetModelTestData(model);
            TeamHeadDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void TeamOkrCardResponseModel()
        {
            TeamOkrCardResponse model = new TeamOkrCardResponse();
            TeamOkrCardResponse resultGet = GetModelTestData(model);
            TeamOkrCardResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void UpdateTeamSequenceRequestModel()
        {
            UpdateTeamSequenceRequest model = new UpdateTeamSequenceRequest();
            UpdateTeamSequenceRequest resultGet = GetModelTestData(model);
            UpdateTeamSequenceRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }


        [Fact]
        public void KrCalculationResponseModel()
        {
            KrCalculationResponse model = new KrCalculationResponse();
            KrCalculationResponse resultGet = GetModelTestData(model);
            KrCalculationResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void TeamDetailsModel()
        {
            TeamDetails model = new TeamDetails();
            TeamDetails resultGet = GetModelTestData(model);
            TeamDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void NotificationsDetailsModel()
        {
            NotificationsDetails model = new NotificationsDetails();
            NotificationsDetails resultGet = GetModelTestData(model);
            NotificationsDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }


        [Fact]
        public void AllTeamOkrViewModel()
        {
            AllTeamOkrViewResponse model = new AllTeamOkrViewResponse();

            AllTeamOkrViewResponse resultGet = GetModelTestData(model);
            AllTeamOkrViewResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]

        public void ContributorKeyResultRequestModel()
        {
            ContributorKeyResultRequest model = new ContributorKeyResultRequest();
            ContributorKeyResultRequest resultGet = GetModelTestData(model);
            ContributorKeyResultRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void LeaderDetailsModel()
        {
            LeaderDetailsAlignmentResponse model = new LeaderDetailsAlignmentResponse();

            LeaderDetailsAlignmentResponse resultGet = GetModelTestData(model);
            LeaderDetailsAlignmentResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]

        public void KeyDetailsResponseModel()
        {
            KeyDetailsResponse model = new KeyDetailsResponse();
            KeyDetailsResponse resultGet = GetModelTestData(model);
            KeyDetailsResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void PeopleViewResponseModel()
        {
            PeopleViewResponse model = new PeopleViewResponse();

            PeopleViewResponse resultGet = GetModelTestData(model);
            PeopleViewResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]

        public void ContributorDetailsModel()
        {
            ContributorDetails model = new ContributorDetails();
            ContributorDetails resultGet = GetModelTestData(model);
            ContributorDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }


        [Fact]
        public void PeopleViewRequestModel()
        {
            PeopleViewRequest model = new PeopleViewRequest();

            PeopleViewRequest resultGet = GetModelTestData(model);
            PeopleViewRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }


        [Fact]
        public void KrStatusContributorResponseModel()
        {
            KrStatusContributorResponse model = new KrStatusContributorResponse();
            KrStatusContributorResponse resultGet = GetModelTestData(model);
            KrStatusContributorResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void TeamOkrRequestModel()
        {
            TeamOkrRequest model = new TeamOkrRequest();
            TeamOkrRequest resultGet = GetModelTestData(model);
            TeamOkrRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void CycleLockDetailsModel()
        {
            CycleLockDetails model = new CycleLockDetails();
            CycleLockDetails resultGet = GetModelTestData(model);
            CycleLockDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void UpdateGoalRequestModel()
        {
            UpdateGoalRequest model = new UpdateGoalRequest();
            UpdateGoalRequest resultGet = GetModelTestData(model);
            UpdateGoalRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void UpdateSequenceRequestModel()
        {
            UpdateSequenceRequest model = new UpdateSequenceRequest();
            UpdateSequenceRequest resultGet = GetModelTestData(model);
            UpdateSequenceRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void AlignStatusResponseModel()
        {
            AlignStatusResponse model = new AlignStatusResponse();
            AlignStatusResponse resultGet = GetModelTestData(model);
            AlignStatusResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void KrContributorResponseModel()
        {
            KrContributorResponse model = new KrContributorResponse();
            KrContributorResponse resultGet = GetModelTestData(model);
            KrContributorResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void UpdateNotificationUrlRequestModel()
        {
            UpdateNotificationUrlRequest model = new UpdateNotificationUrlRequest();
            UpdateNotificationUrlRequest resultGet = GetModelTestData(model);
            UpdateNotificationUrlRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void LinkedObjectiveResponseModel()
        {
            LinkedObjectiveResponse model = new LinkedObjectiveResponse();
            LinkedObjectiveResponse resultGet = GetModelTestData(model);
            LinkedObjectiveResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void DirectReportsResponseModel()
        {
            DirectReportsResponse model = new DirectReportsResponse();
            DirectReportsResponse resultGet = GetModelTestData(model);
            DirectReportsResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void LastSevenDaysProgressResponseModel()
        {
            LastSevenDaysProgressResponse model = new LastSevenDaysProgressResponse();
            LastSevenDaysProgressResponse resultGet = GetModelTestData(model);
            LastSevenDaysProgressResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ContributorsLastSevenDaysProgressResponseModel()
        {
            ContributorsLastSevenDaysProgressResponse model = new ContributorsLastSevenDaysProgressResponse();
            ContributorsLastSevenDaysProgressResponse resultGet = GetModelTestData(model);
            ContributorsLastSevenDaysProgressResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void LastSevenDaysStatusCardProgressModel()
        {
            LastSevenDaysStatusCardProgress model = new LastSevenDaysStatusCardProgress();
            LastSevenDaysStatusCardProgress resultGet = GetModelTestData(model);
            LastSevenDaysStatusCardProgress resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ScoringKeyModel()
        {
            ScoringKey model = new ScoringKey();
            ScoringKey resultGet = GetModelTestData(model);
            ScoringKey resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void AllOkrDashboardResponseModel()
        {
            AllOkrDashboardResponse model = new AllOkrDashboardResponse();
            AllOkrDashboardResponse resultGet = GetModelTestData(model);
            AllOkrDashboardResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DeltaResponseModel()
        {
            DeltaResponse model = new DeltaResponse();
            DeltaResponse resultGet = GetModelTestData(model);
            DeltaResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void AllOkrDashboardProgressDetailModel()
        {
            AllOkrDashboardProgressDetail model = new AllOkrDashboardProgressDetail();
            AllOkrDashboardProgressDetail resultGet = GetModelTestData(model);
            AllOkrDashboardProgressDetail resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void AllOkrDashboardOkrKRResponseModel()
        {
            AllOkrDashboardOkrKRResponse model = new AllOkrDashboardOkrKRResponse();
            AllOkrDashboardOkrKRResponse resultGet = GetModelTestData(model);
            AllOkrDashboardOkrKRResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void AllOkrDashboardKeyResponseModel()
        {
            AllOkrDashboardKeyResponse model = new AllOkrDashboardKeyResponse();
            AllOkrDashboardKeyResponse resultGet = GetModelTestData(model);
            AllOkrDashboardKeyResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void UpdateTeamLeaderOkrRequestModel()
        {
            UpdateTeamLeaderOkrRequest model = new UpdateTeamLeaderOkrRequest();
            UpdateTeamLeaderOkrRequest resultGet = GetModelTestData(model);
            UpdateTeamLeaderOkrRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamPerformanceResponseModel()
        {
            TeamPerformanceResponse model = new TeamPerformanceResponse();
            TeamPerformanceResponse resultGet = GetModelTestData(model);
            TeamPerformanceResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);

        }

        [Fact]
        public void CoachViewDashboardResponseModel()
        {
            CoachDashboardResponse model = new CoachDashboardResponse();
            CoachDashboardResponse resultGet = GetModelTestData(model);
            CoachDashboardResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);

        }

        #region Request
        [Fact]
        public void AllTeamsWithUserRequest()
        {
            AllTeamsWithUserRequest model = new AllTeamsWithUserRequest();
            AllTeamsWithUserRequest resultGet = GetModelTestData(model);
            AllTeamsWithUserRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);

        }
        [Fact]
        public void AzureBusPayload()
        {
            AzureBusPayload<string> model = new AzureBusPayload<string>();
            AzureBusPayload<string> resultGet = GetModelTestData(model);
            AzureBusPayload<string> resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);

        }
        [Fact]
        public void ConfidenceAuditRequest()
        {
            ConfidenceAuditRequest model = new ConfidenceAuditRequest();
            ConfidenceAuditRequest resultGet = GetModelTestData(model);
            ConfidenceAuditRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ContributorDetailRequest()
        {
            ContributorDetailRequest model = new ContributorDetailRequest();
            ContributorDetailRequest resultGet = GetModelTestData(model);
            ContributorDetailRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CreateEngagementReportRequest()
        {
            CreateEngagementReportRequest model = new CreateEngagementReportRequest();
            CreateEngagementReportRequest resultGet = GetModelTestData(model);
            CreateEngagementReportRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CycleDetailRequest()
        {
            CycleDetailRequest model = new CycleDetailRequest();
            CycleDetailRequest resultGet = GetModelTestData(model);
            CycleDetailRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void Gremlin()
        {
            Gremlin model = new Gremlin();
            Gremlin resultGet = GetModelTestData(model);
            Gremlin resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void KRProgressAuditRequest()
        {
            KRProgressAuditRequest model = new KRProgressAuditRequest();
            KRProgressAuditRequest resultGet = GetModelTestData(model);
            KRProgressAuditRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void MailerTemplateRequest()
        {
            MailerTemplateRequest model = new MailerTemplateRequest();
            MailerTemplateRequest resultGet = GetModelTestData(model);
            MailerTemplateRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void NoteDraftEmailRequest()
        {
            NoteDraftEmailRequest model = new NoteDraftEmailRequest();
            NoteDraftEmailRequest resultGet = GetModelTestData(model);
            NoteDraftEmailRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void NotificationKrRequest()
        {
            NotificationKrRequest model = new NotificationKrRequest();
            NotificationKrRequest resultGet = GetModelTestData(model);
            NotificationKrRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void OkrViewRequest()
        {
            OkrViewRequest model = new OkrViewRequest();
            OkrViewRequest resultGet = GetModelTestData(model);
            OkrViewRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void SignalrRequestModel()
        {
            SignalrRequestModel model = new SignalrRequestModel();
            SignalrRequestModel resultGet = GetModelTestData(model);
            SignalrRequestModel resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void TeamOkrRequest()
        {
            TeamOkrRequest model = new TeamOkrRequest();
            TeamOkrRequest resultGet = GetModelTestData(model);
            TeamOkrRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void UpdateDueDateRequest()
        {
            UpdateDueDateRequest model = new UpdateDueDateRequest();
            UpdateDueDateRequest resultGet = GetModelTestData(model);
            UpdateDueDateRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ClientDetail()
        {
            ClientDetail model = new ClientDetail();
            ClientDetail resultGet = GetModelTestData(model);
            ClientDetail resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EmployeeMapResult()
        {
            EmployeeMapResult model = new EmployeeMapResult();
            EmployeeMapResult resultGet = GetModelTestData(model);
            EmployeeMapResult resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void UserProperties()
        {
            UserProperties model = new UserProperties();
            UserProperties resultGet = GetModelTestData(model);
            UserProperties resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void UserModel()
        {
            UserModel model = new UserModel();
            UserModel resultGet = GetModelTestData(model);
            UserModel resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ObjProperties()
        {
            ObjProperties model = new ObjProperties();
            ObjProperties resultGet = GetModelTestData(model);
            ObjProperties resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ObjModel()
        {
            ObjModel model = new ObjModel();
            ObjModel resultGet = GetModelTestData(model);
            ObjModel resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void KRProperties()
        {
            KRProperties model = new KRProperties();
            KRProperties resultGet = GetModelTestData(model);
            KRProperties resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void KRModel()
        {
            KRModel model = new KRModel();
            KRModel resultGet = GetModelTestData(model);
            KRModel resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void Element()
        {
            Element model = new Element();
            Element resultGet = GetModelTestData(model);
            Element resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void PropertyDetail()
        {
            PropertyDetail model = new PropertyDetail();
            PropertyDetail resultGet = GetModelTestData(model);
            PropertyDetail resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GraphMyGoalResponse()
        {
            GraphMyGoalResponse model = new GraphMyGoalResponse();
            GraphMyGoalResponse resultGet = GetModelTestData(model);
            GraphMyGoalResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GraphOkrResponse()
        {
            GraphOkrResponse model = new GraphOkrResponse();
            GraphOkrResponse resultGet = GetModelTestData(model);
            GraphOkrResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GraphGoalKeyResponse()
        {
            GraphGoalKeyResponse model = new GraphGoalKeyResponse();
            GraphGoalKeyResponse resultGet = GetModelTestData(model);
            GraphGoalKeyResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GraphContributorsResponse()
        {
            GraphContributorsResponse model = new GraphContributorsResponse();
            GraphContributorsResponse resultGet = GetModelTestData(model);
            GraphContributorsResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamEmployee()
        {
            TeamEmployee model = new TeamEmployee();
            TeamEmployee resultGet = GetModelTestData(model);
            TeamEmployee resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void SoCreationPageRequest()
        {
            SoCreationPageRequest model = new SoCreationPageRequest();
            SoCreationPageRequest resultGet = GetModelTestData(model);
            SoCreationPageRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void OkrRecommendationRequest()
        {
            OkrRecommendationRequest model = new OkrRecommendationRequest();
            OkrRecommendationRequest resultGet = GetModelTestData(model);
            OkrRecommendationRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void OkrRecommendationInternalRequest()
        {
            OkrRecommendationInternalRequest model = new OkrRecommendationInternalRequest();
            OkrRecommendationInternalRequest resultGet = GetModelTestData(model);
            OkrRecommendationInternalRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void SoUpdateRequest()
        {
            SoUpdateRequest model = new SoUpdateRequest();
            SoUpdateRequest resultGet = GetModelTestData(model);
            SoUpdateRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void AddKrRequest()
        {
            AddKrRequest model = new AddKrRequest();
            AddKrRequest resultGet = GetModelTestData(model);
            AddKrRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void AddObjRequest()
        {
            AddObjRequest model = new AddObjRequest();
            AddObjRequest resultGet = GetModelTestData(model);
            AddObjRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ChatGPTRequestModel()
        {
            ChatGPTRequestModel model = new ChatGPTRequestModel();
            ChatGPTRequestModel resultGet = GetModelTestData(model);
            ChatGPTRequestModel resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CreateRecentSearchRequest()
        {
            CreateRecentSearchRequest model = new CreateRecentSearchRequest();
            CreateRecentSearchRequest resultGet = GetModelTestData(model);
            CreateRecentSearchRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void SoLinkedRequest()
        {
            SoLinkedRequest model = new SoLinkedRequest();
            SoLinkedRequest resultGet = GetModelTestData(model);
            SoLinkedRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EditTimeFrameRequest()
        {
            EditTimeFrameRequest model = new EditTimeFrameRequest();
            EditTimeFrameRequest resultGet = GetModelTestData(model);
            EditTimeFrameRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GenerateMoreOkrRequest()
        {
            GenerateMoreOkrRequest model = new GenerateMoreOkrRequest();
            GenerateMoreOkrRequest resultGet = GetModelTestData(model);
            GenerateMoreOkrRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void MyGoalsRequest()
        {
            MyGoalsRequest model = new MyGoalsRequest();
            MyGoalsRequest resultGet = GetModelTestData(model);
            MyGoalsRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void AddContributorRequest()
        {
            AddContributorRequest model = new AddContributorRequest();
            AddContributorRequest resultGet = GetModelTestData(model);
            AddContributorRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ContributorDetails()
        {
            ContributorDetails model = new ContributorDetails();
            ContributorDetails resultGet = GetModelTestData(model);
            ContributorDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void KrCalculationResponse()
        {
            KrCalculationResponse model = new KrCalculationResponse();
            KrCalculationResponse resultGet = GetModelTestData(model);
            KrCalculationResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ConfidenceRequest()
        {
            ConfidenceRequest model = new ConfidenceRequest();
            ConfidenceRequest resultGet = GetModelTestData(model);
            ConfidenceRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void AlignParentRequest()
        {
            AlignParentRequest model = new AlignParentRequest();
            AlignParentRequest resultGet = GetModelTestData(model);
            AlignParentRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CloneDefaultOkrRequest()
        {
            CloneDefaultOkrRequest model = new CloneDefaultOkrRequest();
            CloneDefaultOkrRequest resultGet = GetModelTestData(model);
            CloneDefaultOkrRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CreateDefaultOkrRequest()
        {
            CreateDefaultOkrRequest model = new CreateDefaultOkrRequest();
            CreateDefaultOkrRequest resultGet = GetModelTestData(model);
            CreateDefaultOkrRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DefaultCopyKeyResultsRequest()
        {
            DefaultCopyKeyResultsRequest model = new DefaultCopyKeyResultsRequest();
            DefaultCopyKeyResultsRequest resultGet = GetModelTestData(model);
            DefaultCopyKeyResultsRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DefaultCopyObjectiveRequest()
        {
            DefaultCopyObjectiveRequest model = new DefaultCopyObjectiveRequest();
            DefaultCopyObjectiveRequest resultGet = GetModelTestData(model);
            DefaultCopyObjectiveRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DefaultCopyOkrRequest()
        {
            DefaultCopyOkrRequest model = new DefaultCopyOkrRequest();
            DefaultCopyOkrRequest resultGet = GetModelTestData(model);
            DefaultCopyOkrRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DefaultOkrListRequest()
        {
            DefaultOkrListRequest model = new DefaultOkrListRequest();
            DefaultOkrListRequest resultGet = GetModelTestData(model);
            DefaultOkrListRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DeleteDefaultOkrNotificationRequest()
        {
            DeleteDefaultOkrNotificationRequest model = new DeleteDefaultOkrNotificationRequest();
            DeleteDefaultOkrNotificationRequest resultGet = GetModelTestData(model);
            DeleteDefaultOkrNotificationRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EditDefaultOkrRequest()
        {
            EditDefaultOkrRequest model = new EditDefaultOkrRequest();
            EditDefaultOkrRequest resultGet = GetModelTestData(model);
            EditDefaultOkrRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EditDefaultGoalKeyAssignMappingRequest()
        {
            EditDefaultGoalKeyAssignMappingRequest model = new EditDefaultGoalKeyAssignMappingRequest();
            EditDefaultGoalKeyAssignMappingRequest resultGet = GetModelTestData(model);
            EditDefaultGoalKeyAssignMappingRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void RepublishDefaultOkrRequest()
        {
            RepublishDefaultOkrRequest model = new RepublishDefaultOkrRequest();
            RepublishDefaultOkrRequest resultGet = GetModelTestData(model);
            RepublishDefaultOkrRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EditDefaultGoalKeyRequest()
        {
            EditDefaultGoalKeyRequest model = new EditDefaultGoalKeyRequest();
            EditDefaultGoalKeyRequest resultGet = GetModelTestData(model);
            EditDefaultGoalKeyRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DefaultGoalObjectiveAssignMappingRequest()
        {
            DefaultGoalObjectiveAssignMappingRequest model = new DefaultGoalObjectiveAssignMappingRequest();
            DefaultGoalObjectiveAssignMappingRequest resultGet = GetModelTestData(model);
            DefaultGoalObjectiveAssignMappingRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DefaultGoalKeyRequest()
        {
            DefaultGoalKeyRequest model = new DefaultGoalKeyRequest();
            DefaultGoalKeyRequest resultGet = GetModelTestData(model);
            DefaultGoalKeyRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void DefaultGoalKeyAssignMappingRequest()
        {
            DefaultGoalKeyAssignMappingRequest model = new DefaultGoalKeyAssignMappingRequest();
            DefaultGoalKeyAssignMappingRequest resultGet = GetModelTestData(model);
            DefaultGoalKeyAssignMappingRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EditDefaultGoalObjectiveAssignMappingRequest()
        {
            EditDefaultGoalObjectiveAssignMappingRequest model = new EditDefaultGoalObjectiveAssignMappingRequest();
            EditDefaultGoalObjectiveAssignMappingRequest resultGet = GetModelTestData(model);
            EditDefaultGoalObjectiveAssignMappingRequest resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        #endregion

        #region Response
        [Fact]
        public void ActiveOrganisations()
        {
            ActiveOrganisations model = new ActiveOrganisations();
            ActiveOrganisations resultGet = GetModelTestData(model);
            ActiveOrganisations resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void AlignmentMapsData()
        {
            AlignmentMapsData model = new AlignmentMapsData();
            AlignmentMapsData resultGet = GetModelTestData(model);
            AlignmentMapsData resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void AllOkrDashboardCardDataResponse()
        {
            AllOkrDashboardCardDataResponse model = new AllOkrDashboardCardDataResponse();
            AllOkrDashboardCardDataResponse resultGet = GetModelTestData(model);
            AllOkrDashboardCardDataResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void AllOkrDshboardProgressKeyResponse()
        {
            AllOkrDshboardProgressKeyResponse model = new AllOkrDshboardProgressKeyResponse();
            AllOkrDshboardProgressKeyResponse resultGet = GetModelTestData(model);
            AllOkrDshboardProgressKeyResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void AllOkrProgressOkrKRResponse()
        {
            AllOkrProgressOkrKRResponse model = new AllOkrProgressOkrKRResponse();
            AllOkrProgressOkrKRResponse resultGet = GetModelTestData(model);
            AllOkrProgressOkrKRResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ArchiveDashboardKeyResponse()
        {
            ArchiveDashboardKeyResponse model = new ArchiveDashboardKeyResponse();
            ArchiveDashboardKeyResponse resultGet = GetModelTestData(model);
            ArchiveDashboardKeyResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ArchiveDashboardOkrKRResponse()
        {
            ArchiveDashboardOkrKRResponse model = new ArchiveDashboardOkrKRResponse();
            ArchiveDashboardOkrKRResponse resultGet = GetModelTestData(model);
            ArchiveDashboardOkrKRResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ArchiveDashboardResponse()
        {
            ArchiveDashboardResponse model = new ArchiveDashboardResponse();
            ArchiveDashboardResponse resultGet = GetModelTestData(model);
            ArchiveDashboardResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void AuditReportResponse()
        {
            AuditReportResponse model = new AuditReportResponse();
            AuditReportResponse resultGet = GetModelTestData(model);
            AuditReportResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void BlobVaultResponse()
        {
            BlobVaultResponse model = new BlobVaultResponse();
            BlobVaultResponse resultGet = GetModelTestData(model);
            BlobVaultResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CardEmployeeProgressResponse()
        {
            CardEmployeeProgressResponse model = new CardEmployeeProgressResponse();
            CardEmployeeProgressResponse resultGet = GetModelTestData(model);
            CardEmployeeProgressResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CardGoalKeyResponse()
        {
            CardGoalKeyResponse model = new CardGoalKeyResponse();
            CardGoalKeyResponse resultGet = GetModelTestData(model);
            CardGoalKeyResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CardGoalObjectiveResponse()
        {
            CardGoalObjectiveResponse model = new CardGoalObjectiveResponse();
            CardGoalObjectiveResponse resultGet = GetModelTestData(model);
            CardGoalObjectiveResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CardTeamProgressResponse()
        {
            CardTeamProgressResponse model = new CardTeamProgressResponse();
            CardTeamProgressResponse resultGet = GetModelTestData(model);
            CardTeamProgressResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CommonDataBaseResponse()
        {
            CommonDataBaseResponse model = new CommonDataBaseResponse();
            CommonDataBaseResponse resultGet = GetModelTestData(model);
            CommonDataBaseResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ConfidenceAuditResponse()
        {
            ConfidenceAuditResponse model = new ConfidenceAuditResponse();
            ConfidenceAuditResponse resultGet = GetModelTestData(model);
            ConfidenceAuditResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ConstantResponse()
        {
            ConstantResponse model = new ConstantResponse();
            ConstantResponse resultGet = GetModelTestData(model);
            ConstantResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ContributorEmployeeResponse()
        {
            ContributorEmployeeResponse model = new ContributorEmployeeResponse();
            ContributorEmployeeResponse resultGet = GetModelTestData(model);
            ContributorEmployeeResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ContributorGoalKeyMapping()
        {
            ContributorGoalKeyMapping model = new ContributorGoalKeyMapping();
            ContributorGoalKeyMapping resultGet = GetModelTestData(model);
            ContributorGoalKeyMapping resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ContributorsKrResponse()
        {
            ContributorsKrResponse model = new ContributorsKrResponse();
            ContributorsKrResponse resultGet = GetModelTestData(model);
            ContributorsKrResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ConversationDashboardResponse()
        {
            ConversationDashboardResponse model = new ConversationDashboardResponse();
            ConversationDashboardResponse resultGet = GetModelTestData(model);
            ConversationDashboardResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CycleDashboardResponse()
        {
            CycleDashboardResponse model = new CycleDashboardResponse();
            CycleDashboardResponse resultGet = GetModelTestData(model);
            CycleDashboardResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DashboardContributorsResponse()
        {
            DashboardContributorsResponse model = new DashboardContributorsResponse();
            DashboardContributorsResponse resultGet = GetModelTestData(model);
            DashboardContributorsResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DashboardDatabaseResponse()
        {
            DashboardDatabaseResponse model = new DashboardDatabaseResponse();
            DashboardDatabaseResponse resultGet = GetModelTestData(model);
            DashboardDatabaseResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DashboardOkrResponse()
        {
            DashboardOkrResponse model = new DashboardOkrResponse();
            DashboardOkrResponse resultGet = GetModelTestData(model);
            DashboardOkrResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DatabaseVaultResponse()
        {
            DatabaseVaultResponse model = new DatabaseVaultResponse();
            DatabaseVaultResponse resultGet = GetModelTestData(model);
            DatabaseVaultResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DeleteAllLevelContributerResponse()
        {
            DeleteAllLevelContributerResponse model = new DeleteAllLevelContributerResponse();
            DeleteAllLevelContributerResponse resultGet = GetModelTestData(model);
            DeleteAllLevelContributerResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DeltaGoalKeyHistory()
        {
            DeltaGoalKeyHistory model = new DeltaGoalKeyHistory();
            DeltaGoalKeyHistory resultGet = GetModelTestData(model);
            DeltaGoalKeyHistory resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DeltaKeyResults()
        {
            DeltaKeyResults model = new DeltaKeyResults();
            DeltaKeyResults resultGet = GetModelTestData(model);
            DeltaKeyResults resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DeltaObjectives()
        {
            DeltaObjectives model = new DeltaObjectives();
            DeltaObjectives resultGet = GetModelTestData(model);
            DeltaObjectives resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DeltaScoreData()
        {
            DeltaScoreData model = new DeltaScoreData();
            DeltaScoreData resultGet = GetModelTestData(model);
            DeltaScoreData resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DirectReportData()
        {
            DirectReportData model = new DirectReportData();
            DirectReportData resultGet = GetModelTestData(model);
            DirectReportData resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DirectReportsContributorsResponse()
        {
            DirectReportsContributorsResponse model = new DirectReportsContributorsResponse();
            DirectReportsContributorsResponse resultGet = GetModelTestData(model);
            DirectReportsContributorsResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DirectReportsDetails()
        {
            DirectReportsDetails model = new DirectReportsDetails();
            DirectReportsDetails resultGet = GetModelTestData(model);
            DirectReportsDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DirectReportsKeyResult()
        {
            DirectReportsKeyResult model = new DirectReportsKeyResult();
            DirectReportsKeyResult resultGet = GetModelTestData(model);
            DirectReportsKeyResult resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DirectReportsObjectives()
        {
            DirectReportsObjectives model = new DirectReportsObjectives();
            DirectReportsObjectives resultGet = GetModelTestData(model);
            DirectReportsObjectives resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DirectReportsTeamResponse()
        {
            DirectReportsTeamResponse model = new DirectReportsTeamResponse();
            DirectReportsTeamResponse resultGet = GetModelTestData(model);
            DirectReportsTeamResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EmailTeamLeaderResponse()
        {
            EmailTeamLeaderResponse model = new EmailTeamLeaderResponse();
            EmailTeamLeaderResponse resultGet = GetModelTestData(model);
            EmailTeamLeaderResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EmployeeScoreResponse()
        {
            EmployeeScoreResponse model = new EmployeeScoreResponse();
            EmployeeScoreResponse resultGet = GetModelTestData(model);
            EmployeeScoreResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EmployeeViewDatabaseResponse()
        {
            EmployeeViewDatabaseResponse model = new EmployeeViewDatabaseResponse();
            EmployeeViewDatabaseResponse resultGet = GetModelTestData(model);
            EmployeeViewDatabaseResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EmployeeViewTeamDetail()
        {
            EmployeeViewTeamDetail model = new EmployeeViewTeamDetail();
            EmployeeViewTeamDetail resultGet = GetModelTestData(model);
            EmployeeViewTeamDetail resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GetAssignUsersResponse()
        {
            GetAssignUsersResponse model = new GetAssignUsersResponse();
            GetAssignUsersResponse resultGet = GetModelTestData(model);
            GetAssignUsersResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalKeyAuditDashboardResponse()
        {
            GoalKeyAuditDashboardResponse model = new GoalKeyAuditDashboardResponse();
            GoalKeyAuditDashboardResponse resultGet = GetModelTestData(model);
            GoalKeyAuditDashboardResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalKeyAuditMapResponse()
        {
            GoalKeyAuditMapResponse model = new GoalKeyAuditMapResponse();
            GoalKeyAuditMapResponse resultGet = GetModelTestData(model);
            GoalKeyAuditMapResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalKeyDirectReport()
        {
            GoalKeyDirectReport model = new GoalKeyDirectReport();
            GoalKeyDirectReport resultGet = GetModelTestData(model);
            GoalKeyDirectReport resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalKeyHistoryDashboardResponse()
        {
            GoalKeyHistoryDashboardResponse model = new GoalKeyHistoryDashboardResponse();
            GoalKeyHistoryDashboardResponse resultGet = GetModelTestData(model);
            GoalKeyHistoryDashboardResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalKeyHistoryMapResponse()
        {
            GoalKeyHistoryMapResponse model = new GoalKeyHistoryMapResponse();
            GoalKeyHistoryMapResponse resultGet = GetModelTestData(model);
            GoalKeyHistoryMapResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalObjectiveDirectReport()
        {
            GoalObjectiveDirectReport model = new GoalObjectiveDirectReport();
            GoalObjectiveDirectReport resultGet = GetModelTestData(model);
            GoalObjectiveDirectReport resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalObjectiveResponse()
        {
            GoalObjectiveResponse model = new GoalObjectiveResponse();
            GoalObjectiveResponse resultGet = GetModelTestData(model);
            GoalObjectiveResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalSequenceResponse()
        {
            GoalSequenceResponse model = new GoalSequenceResponse();
            GoalSequenceResponse resultGet = GetModelTestData(model);
            GoalSequenceResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalStatusResponse()
        {
            GoalStatusResponse model = new GoalStatusResponse();
            GoalStatusResponse resultGet = GetModelTestData(model);
            GoalStatusResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalTypeResponse()
        {
            GoalTypeResponse model = new GoalTypeResponse();
            GoalTypeResponse resultGet = GetModelTestData(model);
            GoalTypeResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GuidedTourResponse()
        {
            GuidedTourResponse model = new GuidedTourResponse();
            GuidedTourResponse resultGet = GetModelTestData(model);
            GuidedTourResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void KrCalculationAlignmentMapResponse()
        {
            KrCalculationAlignmentMapResponse model = new KrCalculationAlignmentMapResponse();
            KrCalculationAlignmentMapResponse resultGet = GetModelTestData(model);
            KrCalculationAlignmentMapResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void KrContributorResponse()
        {
            KrContributorResponse model = new KrContributorResponse();
            KrContributorResponse resultGet = GetModelTestData(model);
            KrContributorResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void KrStatusMessageResponse()
        {
            KrStatusMessageResponse model = new KrStatusMessageResponse();
            KrStatusMessageResponse resultGet = GetModelTestData(model);
            KrStatusMessageResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void KrStatusResponse()
        {
            KrStatusResponse model = new KrStatusResponse();
            KrStatusResponse resultGet = GetModelTestData(model);
            KrStatusResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void KrUniqueIdDetails()
        {
            KrUniqueIdDetails model = new KrUniqueIdDetails();
            KrUniqueIdDetails resultGet = GetModelTestData(model);
            KrUniqueIdDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void MessageMasterResponse()
        {
            MessageMasterResponse model = new MessageMasterResponse();
            MessageMasterResponse resultGet = GetModelTestData(model);
            MessageMasterResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void AllOkrMasterData()
        {
            AllOkrMasterData model = new AllOkrMasterData();
            AllOkrMasterData resultGet = GetModelTestData(model);
            AllOkrMasterData resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void AllOkrProgressResponse()
        {
            AllOkrProgressResponse model = new AllOkrProgressResponse();
            AllOkrProgressResponse resultGet = GetModelTestData(model);
            AllOkrProgressResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void AlignmentMapViewResponse()
        {
            AlignmentMapViewResponse model = new AlignmentMapViewResponse();
            AlignmentMapViewResponse resultGet = GetModelTestData(model);
            AlignmentMapViewResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DashboardOkrKRResponse()
        {
            DashboardOkrKRResponse model = new DashboardOkrKRResponse();
            DashboardOkrKRResponse resultGet = GetModelTestData(model);
            DashboardOkrKRResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DeleteAllLevelKrContributerResponse()
        {
            DeleteAllLevelKrContributerResponse model = new DeleteAllLevelKrContributerResponse();
            DeleteAllLevelKrContributerResponse resultGet = GetModelTestData(model);
            DeleteAllLevelKrContributerResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void AllLevelObjectiveResponse()
        {
            AllLevelObjectiveResponse model = new AllLevelObjectiveResponse();
            AllLevelObjectiveResponse resultGet = GetModelTestData(model);
            AllLevelObjectiveResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void AllLevelKrResponse()
        {
            AllLevelKrResponse model = new AllLevelKrResponse();
            AllLevelKrResponse resultGet = GetModelTestData(model);
            AllLevelKrResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CteResponse()
        {
            CteResponse model = new CteResponse();
            CteResponse resultGet = GetModelTestData(model);
            CteResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void GoalScore()
        {
            GoalScore model = new GoalScore();
            GoalScore resultGet = GetModelTestData(model);
            GoalScore resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void EmployeeOrganizationDetails()
        {
            EmployeeOrganizationDetails model = new EmployeeOrganizationDetails();
            EmployeeOrganizationDetails resultGet = GetModelTestData(model);
            EmployeeOrganizationDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CycleDirectReportResponse()
        {
            CycleDirectReportResponse model = new CycleDirectReportResponse();
            CycleDirectReportResponse resultGet = GetModelTestData(model);
            CycleDirectReportResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void NoteDashboardResponse()
        {
            NoteDashboardResponse model = new NoteDashboardResponse();
            NoteDashboardResponse resultGet = GetModelTestData(model);
            NoteDashboardResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void NotificationOkrResponse()
        {
            NotificationOkrResponse model = new NotificationOkrResponse();
            NotificationOkrResponse resultGet = GetModelTestData(model);
            NotificationOkrResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void NotificationsDetailsResponse()
        {
            NotificationsDetailsResponse model = new NotificationsDetailsResponse();
            NotificationsDetailsResponse resultGet = GetModelTestData(model);
            NotificationsDetailsResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ObjectiveDetailsResponse()
        {
            ObjectiveDetailsResponse model = new ObjectiveDetailsResponse();
            ObjectiveDetailsResponse resultGet = GetModelTestData(model);
            ObjectiveDetailsResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void KrDetailsResponse()
        {
            KrDetailsResponse model = new KrDetailsResponse();
            KrDetailsResponse resultGet = GetModelTestData(model);
            KrDetailsResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void OkrStatusDetails()
        {
            OkrStatusDetails model = new OkrStatusDetails();
            OkrStatusDetails resultGet = GetModelTestData(model);
            OkrStatusDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ObjectiveDetails()
        {
            ObjectiveDetails model = new ObjectiveDetails();
            ObjectiveDetails resultGet = GetModelTestData(model);
            ObjectiveDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void OkrStatusMasterDirectReport()
        {
            OkrStatusMasterDirectReport model = new OkrStatusMasterDirectReport();
            OkrStatusMasterDirectReport resultGet = GetModelTestData(model);
            OkrStatusMasterDirectReport resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void OnBoardingControlResponse()
        {
            OnBoardingControlResponse model = new OnBoardingControlResponse();
            OnBoardingControlResponse resultGet = GetModelTestData(model);
            OnBoardingControlResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void OrganizationDetailsResponse()
        {
            OrganizationDetailsResponse model = new OrganizationDetailsResponse();
            OrganizationDetailsResponse resultGet = GetModelTestData(model);
            OrganizationDetailsResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ParentObjectiveResponse()
        {
            ParentObjectiveResponse model = new ParentObjectiveResponse();
            ParentObjectiveResponse resultGet = GetModelTestData(model);
            ParentObjectiveResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ParentTeamDetails()
        {
            ParentTeamDetails model = new ParentTeamDetails();
            ParentTeamDetails resultGet = GetModelTestData(model);
            ParentTeamDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void PeopleViewData()
        {
            PeopleViewData model = new PeopleViewData();
            PeopleViewData resultGet = GetModelTestData(model);
            PeopleViewData resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void PeopleViewKeyResultData()
        {
            PeopleViewKeyResultData model = new PeopleViewKeyResultData();
            PeopleViewKeyResultData resultGet = GetModelTestData(model);
            PeopleViewKeyResultData resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void PeopleViewObjectiveData()
        {
            PeopleViewObjectiveData model = new PeopleViewObjectiveData();
            PeopleViewObjectiveData resultGet = GetModelTestData(model);
            PeopleViewObjectiveData resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void PeopleViewTeamData()
        {
            PeopleViewTeamData model = new PeopleViewTeamData();
            PeopleViewTeamData resultGet = GetModelTestData(model);
            PeopleViewTeamData resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void PeopleViewContributors()
        {
            PeopleViewContributors model = new PeopleViewContributors();
            PeopleViewContributors resultGet = GetModelTestData(model);
            PeopleViewContributors resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void PeopleViewKeyResults()
        {
            PeopleViewKeyResults model = new PeopleViewKeyResults();
            PeopleViewKeyResults resultGet = GetModelTestData(model);
            PeopleViewKeyResults resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void PeopleViewObjectives()
        {
            PeopleViewObjectives model = new PeopleViewObjectives();
            PeopleViewObjectives resultGet = GetModelTestData(model);
            PeopleViewObjectives resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ProgressReportData()
        {
            ProgressReportData model = new ProgressReportData();
            ProgressReportData resultGet = GetModelTestData(model);
            ProgressReportData resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ProgressRecordResponse()
        {
            ProgressRecordResponse model = new ProgressRecordResponse();
            ProgressRecordResponse resultGet = GetModelTestData(model);
            ProgressRecordResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ReadFeedbackResponse()
        {
            ReadFeedbackResponse model = new ReadFeedbackResponse();
            ReadFeedbackResponse resultGet = GetModelTestData(model);
            ReadFeedbackResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void ServiceSettingUrlResponse()
        {
            ServiceSettingUrlResponse model = new ServiceSettingUrlResponse();
            ServiceSettingUrlResponse resultGet = GetModelTestData(model);
            ServiceSettingUrlResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void RecentContributionResponse()
        {
            RecentContributionResponse model = new RecentContributionResponse();
            RecentContributionResponse resultGet = GetModelTestData(model);
            RecentContributionResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void SubTeamDetails()
        {
            SubTeamDetails model = new SubTeamDetails();
            SubTeamDetails resultGet = GetModelTestData(model);
            SubTeamDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TaskDashboardResponse()
        {
            TaskDashboardResponse model = new TaskDashboardResponse();
            TaskDashboardResponse resultGet = GetModelTestData(model);
            TaskDashboardResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamDashboardResponse()
        {
            TeamDashboardResponse model = new TeamDashboardResponse();
            TeamDashboardResponse resultGet = GetModelTestData(model);
            TeamDashboardResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamDetailsDashboard()
        {
            TeamDetailsDashboard model = new TeamDetailsDashboard();
            TeamDetailsDashboard resultGet = GetModelTestData(model);
            TeamDetailsDashboard resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamDetailsMap()
        {
            TeamDetailsMap model = new TeamDetailsMap();
            TeamDetailsMap resultGet = GetModelTestData(model);
            TeamDetailsMap resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamEmployeeDetails()
        {
            TeamEmployeeDetails model = new TeamEmployeeDetails();
            TeamEmployeeDetails resultGet = GetModelTestData(model);
            TeamEmployeeDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamDetailsWithAllUsersMap()
        {
            TeamDetailsWithAllUsersMap model = new TeamDetailsWithAllUsersMap();
            TeamDetailsWithAllUsersMap resultGet = GetModelTestData(model);
            TeamDetailsWithAllUsersMap resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamDirectReport()
        {
            TeamDirectReport model = new TeamDirectReport();
            TeamDirectReport resultGet = GetModelTestData(model);
            TeamDirectReport resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamMapResponse()
        {
            TeamMapResponse model = new TeamMapResponse();
            TeamMapResponse resultGet = GetModelTestData(model);
            TeamMapResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamOkrProgressCardDataResponse()
        {
            TeamOkrProgressCardDataResponse model = new TeamOkrProgressCardDataResponse();
            TeamOkrProgressCardDataResponse resultGet = GetModelTestData(model);
            TeamOkrProgressCardDataResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamResponse()
        {
            TeamResponse model = new TeamResponse();
            TeamResponse resultGet = GetModelTestData(model);
            TeamResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CommonTeam()
        {
            CommonTeam model = new CommonTeam();
            CommonTeam resultGet = GetModelTestData(model);
            CommonTeam resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamOkrProgressCardResponse()
        {
            TeamOkrProgressCardResponse model = new TeamOkrProgressCardResponse();
            TeamOkrProgressCardResponse resultGet = GetModelTestData(model);
            TeamOkrProgressCardResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamViewKeyResponse()
        {
            TeamViewKeyResponse model = new TeamViewKeyResponse();
            TeamViewKeyResponse resultGet = GetModelTestData(model);
            TeamViewKeyResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamViewOkrKRResponse()
        {
            TeamViewOkrKRResponse model = new TeamViewOkrKRResponse();
            TeamViewOkrKRResponse resultGet = GetModelTestData(model);
            TeamViewOkrKRResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamViewProgressDetail()
        {
            TeamViewProgressDetail model = new TeamViewProgressDetail();
            TeamViewProgressDetail resultGet = GetModelTestData(model);
            TeamViewProgressDetail resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamViewResponse()
        {
            TeamViewResponse model = new TeamViewResponse();
            TeamViewResponse resultGet = GetModelTestData(model);
            TeamViewResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamWithLeaderDetailsResponse()
        {
            TeamWithLeaderDetailsResponse model = new TeamWithLeaderDetailsResponse();
            TeamWithLeaderDetailsResponse resultGet = GetModelTestData(model);
            TeamWithLeaderDetailsResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TenantResponse()
        {
            TenantResponse model = new TenantResponse();
            TenantResponse resultGet = GetModelTestData(model);
            TenantResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void UnLockLogResponse()
        {
            UnLockLogResponse model = new UnLockLogResponse();
            UnLockLogResponse resultGet = GetModelTestData(model);
            UnLockLogResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void UnreadConversationResponse()
        {
            UnreadConversationResponse model = new UnreadConversationResponse();
            UnreadConversationResponse resultGet = GetModelTestData(model);
            UnreadConversationResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void UserCommonResponse()
        {
            UserCommonResponse model = new UserCommonResponse();
            UserCommonResponse resultGet = GetModelTestData(model);
            UserCommonResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void UserDashboardResponse()
        {
            UserDashboardResponse model = new UserDashboardResponse();
            UserDashboardResponse resultGet = GetModelTestData(model);
            UserDashboardResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void UserDirectReport()
        {
            UserDirectReport model = new UserDirectReport();
            UserDirectReport resultGet = GetModelTestData(model);
            UserDirectReport resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void UserMapResponse()
        {
            UserMapResponse model = new UserMapResponse();
            UserMapResponse resultGet = GetModelTestData(model);
            UserMapResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void UserPeopleView()
        {
            UserPeopleView model = new UserPeopleView();
            UserPeopleView resultGet = GetModelTestData(model);
            UserPeopleView resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void VirtualAlignmentResponse()
        {
            VirtualAlignmentResponse model = new VirtualAlignmentResponse();
            VirtualAlignmentResponse resultGet = GetModelTestData(model);
            VirtualAlignmentResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void WeeklyTrendConfidenceAuditResponse()
        {
            WeeklyTrendConfidenceAuditResponse model = new WeeklyTrendConfidenceAuditResponse();
            WeeklyTrendConfidenceAuditResponse resultGet = GetModelTestData(model);
            WeeklyTrendConfidenceAuditResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void WeeklyTrendContributorsResponse()
        {
            WeeklyTrendContributorsResponse model = new WeeklyTrendContributorsResponse();
            WeeklyTrendContributorsResponse resultGet = GetModelTestData(model);
            WeeklyTrendContributorsResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void WeeklyTrendDataFromDbResponse()
        {
            WeeklyTrendDataFromDbResponse model = new WeeklyTrendDataFromDbResponse();
            WeeklyTrendDataFromDbResponse resultGet = GetModelTestData(model);
            WeeklyTrendDataFromDbResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void WeeklyTrendDate()
        {
            WeeklyTrendDate model = new WeeklyTrendDate();
            WeeklyTrendDate resultGet = GetModelTestData(model);
            WeeklyTrendDate resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void WeeklyTrendProgressAuditResponse()
        {
            WeeklyTrendProgressAuditResponse model = new WeeklyTrendProgressAuditResponse();
            WeeklyTrendProgressAuditResponse resultGet = GetModelTestData(model);
            WeeklyTrendProgressAuditResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void WeeklyTrendResponse()
        {
            WeeklyTrendResponse model = new WeeklyTrendResponse();
            WeeklyTrendResponse resultGet = GetModelTestData(model);
            WeeklyTrendResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void TeamProgressGoalScore()
        {
            TeamProgressGoalScore model = new TeamProgressGoalScore();
            TeamProgressGoalScore resultGet = GetModelTestData(model);
            TeamProgressGoalScore resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void VirtualDetail()
        {
            VirtualDetail model = new VirtualDetail();
            VirtualDetail resultGet = GetModelTestData(model);
            VirtualDetail resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ImportKr()
        {
            ImportKrResponse model = new ImportKrResponse();
            ImportKrResponse resultGet = GetModelTestData(model);
            ImportKrResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ImportResponseDetail()
        {
            ImportResponse model = new ImportResponse();
            ImportResponse resultGet = GetModelTestData(model);
            ImportResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void ImportOkrResponseDetail()
        {
            ImportOkrResponse model = new ImportOkrResponse();
            ImportOkrResponse resultGet = GetModelTestData(model);
            ImportOkrResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void CheckInKeyResultResponseDetail()
        {
            CheckInKeyResultResponse model = new CheckInKeyResultResponse();
            CheckInKeyResultResponse resultGet = GetModelTestData(model);
            CheckInKeyResultResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void DefaultGoalKeyResponse()
        {
            DefaultGoalKeyResponse model = new DefaultGoalKeyResponse();
            DefaultGoalKeyResponse resultGet = GetModelTestData(model);
            DefaultGoalKeyResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        [Fact]
        public void DefaultGoalObjectiveAssignDetails()
        {
            DefaultGoalObjectiveAssignDetails model = new DefaultGoalObjectiveAssignDetails();
            DefaultGoalObjectiveAssignDetails resultGet = GetModelTestData(model);
            DefaultGoalObjectiveAssignDetails resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }


        [Fact]
        public void DefaultGoalObjectiveResponse()
        {
            DefaultGoalObjectiveResponse model = new DefaultGoalObjectiveResponse();
            DefaultGoalObjectiveResponse resultGet = GetModelTestData(model);
            DefaultGoalObjectiveResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }


        [Fact]
        public void DefaultOkrListResponse()
        {
            DefaultOkrListResponse model = new DefaultOkrListResponse();
            DefaultOkrListResponse resultGet = GetModelTestData(model);
            DefaultOkrListResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }


        [Fact]
        public void DefaultOKRMastersResponse()
        {
            DefaultOKRMastersResponse model = new DefaultOKRMastersResponse();
            DefaultOKRMastersResponse resultGet = GetModelTestData(model);
            DefaultOKRMastersResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }


        [Fact]
        public void GetDefaultOkrDetailsResponse()
        {
            GetDefaultOkrDetailsResponse model = new GetDefaultOkrDetailsResponse();
            GetDefaultOkrDetailsResponse resultGet = GetModelTestData(model);
            GetDefaultOkrDetailsResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DefaultGoalObjectiveData()
        {
            DefaultGoalObjectiveData model = new DefaultGoalObjectiveData();
            DefaultGoalObjectiveData resultGet = GetModelTestData(model);
            DefaultGoalObjectiveData resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DefaultCopyResponse()
        {
            DefaultCopyResponse model = new DefaultCopyResponse();
            DefaultCopyResponse resultGet = GetModelTestData(model);
            DefaultCopyResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DefaultCopyGoalObjectiveResponse()
        {
            DefaultCopyGoalObjectiveResponse model = new DefaultCopyGoalObjectiveResponse();
            DefaultCopyGoalObjectiveResponse resultGet = GetModelTestData(model);
            DefaultCopyGoalObjectiveResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }
        [Fact]
        public void DefaultCopyGoalKeyResponse()
        {
            DefaultCopyGoalKeyResponse model = new DefaultCopyGoalKeyResponse();
            DefaultCopyGoalKeyResponse resultGet = GetModelTestData(model);
            DefaultCopyGoalKeyResponse resultSet = SetModelTestData(model);
            Assert.NotNull(resultGet);
            Assert.NotNull(resultSet);
        }

        #endregion

        #region Private Methods

        private T GetModelTestData<T>(T newModel)
        {
            Type type = newModel.GetType();
            PropertyInfo[] properties = type.GetProperties();
            foreach (PropertyInfo prop in properties)
            {
                PropertyInfo propTypeInfo = type.GetProperty(prop.Name.Trim());
                if (propTypeInfo.CanRead)
                    prop.GetValue(newModel);
            }

            return newModel;
        }

        private T SetModelTestData<T>(T newModel)
        {
            Type type = newModel.GetType();
            PropertyInfo[] properties = type.GetProperties();
            foreach (PropertyInfo prop in properties)
            {
                PropertyInfo propTypeInfo = type.GetProperty(prop.Name.Trim());
                Type propType = prop.GetType();

                if (propTypeInfo.CanWrite)
                {
                    if (prop.PropertyType.Name == "String")
                    {
                        prop.SetValue(newModel, String.Empty);
                    }
                    else if (propType.IsValueType)
                    {
                        prop.SetValue(newModel, Activator.CreateInstance(propType));
                    }
                    else
                    {
                        prop.SetValue(newModel, null);
                    }
                }
            }

            return newModel;
        }

        #endregion
    }
}