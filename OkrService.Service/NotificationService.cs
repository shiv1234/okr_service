using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OKRService.Common;
using OKRService.EF;
using OKRService.Service.Contracts;
using OKRService.ViewModel.Request;
using OKRService.ViewModel.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OKRService.Service
{

    public class NotificationService : BaseService, INotificationService
    {
        private readonly IRepositoryAsync<GoalObjective> goalObjectiveRepo;
        private readonly IRepositoryAsync<GoalKey> goalKeyRepo;
        private readonly ICommonService commonService;
        private readonly IServicesAggregator _servicesAggregateService;
        private readonly IKeyVaultService keyVaultService;
        private readonly IRepositoryAsync<Employees> _employeeRepo;
        private readonly IRepositoryAsync<CycleSymbols> _cycleSymbolsRepo;
        private readonly IRepositoryAsync<TeamCycleDetails> _teamCycleDetailsRepo;
        private readonly IRepositoryAsync<NotificationsDetails> _notificationsDetailsRepo;
        private readonly IRepositoryAsync<DefaultGoalObjective> _defaultGoalObjectiveRepo;
        public ILogger<NotificationService> logger { get; set; }
        private readonly IRepositoryAsync<SoSettings> _soSettingsRepo;
        private readonly IRepositoryAsync<SoUserSettings> _soUserSettingsRepo;
        private readonly IRepositoryAsync<SoGoalMapping> _soGoalMapping;
        private readonly IDapper dapper;

        public NotificationService(IServicesAggregator servicesAggregateService, ILogger<NotificationService> _logger,
            ICommonService commonServices, IKeyVaultService keyVault, IDapper _dapper) : base(servicesAggregateService, _logger)
        {
            goalObjectiveRepo = UnitOfWorkAsync.RepositoryAsync<GoalObjective>();
            goalKeyRepo = UnitOfWorkAsync.RepositoryAsync<GoalKey>();
            commonService = commonServices;
            keyVaultService = keyVault;
            logger = _logger;
            _employeeRepo = UnitOfWorkAsync.RepositoryAsync<Employees>();
            _cycleSymbolsRepo = UnitOfWorkAsync.RepositoryAsync<CycleSymbols>();
            _teamCycleDetailsRepo = UnitOfWorkAsync.RepositoryAsync<TeamCycleDetails>();
            _notificationsDetailsRepo = UnitOfWorkAsync.RepositoryAsync<NotificationsDetails>();
            _servicesAggregateService = servicesAggregateService;
            _soSettingsRepo = UnitOfWorkAsync.RepositoryAsync<SoSettings>();
            _soUserSettingsRepo = UnitOfWorkAsync.RepositoryAsync<SoUserSettings>();
            _soGoalMapping = UnitOfWorkAsync.RepositoryAsync<SoGoalMapping>();
            _defaultGoalObjectiveRepo = UnitOfWorkAsync.RepositoryAsync<DefaultGoalObjective>();
            dapper = _dapper;
        }

        /// <summary>
        /// Obj Contributors
        /// </summary>
        /// <param name="jwtToken"></param>
        /// <param name="loginUser"></param>
        /// <param name="contriEmployeeId"></param>
        /// <param name="objId"></param>
        /// <returns></returns>
        public async Task ObjContributorsNotifications(string jwtToken, long loginUser,
            long contriEmployeeId, long objId, long contribObjId)
        {
            string objName = GetGoalObjective(objId).ObjectiveName;
            List<UserResponse> allEmployee = commonService.GetAllUserFromUsers(jwtToken).Results;

            string firstname = allEmployee.FirstOrDefault(x => x.EmployeeId == contriEmployeeId)?.FirstName;
            string firstnameLoginUser = allEmployee.FirstOrDefault(x => x.EmployeeId == loginUser)?.FirstName;
            string emailId = allEmployee.FirstOrDefault(x => x.EmployeeId == contriEmployeeId)?.EmailId;
            BlobVaultResponse keyVault = await keyVaultService.GetAzureBlobKeys();
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();

            string url = settings?.FrontEndUrl;
            string blobCdnUrl = keyVault.BlobCdnCommonUrl ?? "";
            string loginUrl = settings?.FrontEndUrl + _servicesAggregateService.Configuration
                .GetSection("OkrFrontendURL:SecretLogin").Value;
            MailerTemplateRequest template = await commonService.GetMailerTemplate(TemplateCodes.ASO.ToString(), jwtToken);
            string body = template.Body;

            if (!string.IsNullOrEmpty(loginUrl))
                loginUrl = loginUrl + "?redirectUrl=unlock-me&empId=" + contriEmployeeId;

            body = body.Replace("<user>", firstname).Replace("topBar", blobCdnUrl + Constants.TopBar)
                       .Replace("logo", blobCdnUrl + Constants.LogoImages).Replace("login", blobCdnUrl + Constants.LoginButtonImage).Replace("<supportEmailId>", Constants.SupportEmailId)
                       .Replace("tick", blobCdnUrl + Constants.TickImages).Replace("<URL>", url + "?redirectUrl=unlock-me" + "&empId=" + contriEmployeeId).Replace("<Frontend>", loginUrl + Constants.ModifiedLogin).Replace("<goToGoalsUrl>", loginUrl + "?redirectUrl=" + "Contributor/" + contribObjId + "&empId=" + contriEmployeeId)
                       .Replace("OKRfocus", objName).Replace("<manager>", firstnameLoginUser).Replace("<Requestor>", firstnameLoginUser).Replace("goToGoals", blobCdnUrl + Constants.GoToGoalImage)
                       .Replace("year", Convert.ToString(DateTime.Now.Year))
                       .Replace("srcInstagram", blobCdnUrl + Constants.Instagram).Replace("srcLinkedin", blobCdnUrl + Constants.Linkedin)
                       .Replace("srcTwitter", blobCdnUrl + Constants.Twitter).Replace("srcFacebook", blobCdnUrl + Constants.Facebook)
                       .Replace("fb", settings.FacebookUrl).Replace("terp", settings.TwitterUrl).Replace("lk", settings.LinkedInUrl).Replace("ijk", settings.InstagramUrl);

            if (emailId != null && template.Subject != "")
            {
                MailRequest mailRequest = new MailRequest
                {
                    MailTo = emailId,
                    Subject = template.Subject,
                    Body = body
                };
                commonService.SendEmail(mailRequest, settings);
            }

            NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
            {
                By = loginUser,
                To = contriEmployeeId,
                Url = "Contributors/" + contribObjId,
                NotificationText = Constants.ObjContributors.Replace("<OKR>", objName),
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.ObjContributors,
                MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                JwtToken = jwtToken
            };
            commonService.Notifications(notificationsCommonRequest, settings);
        }

        /// <summary>
        /// Align to objectives and import previous OKR
        /// </summary>
        /// <param name="jwtToken"></param>
        /// <param name="loginUser"></param>
        /// <param name="importedType"></param>
        /// <param name="importedId"></param>
        /// <returns></returns>
        public async Task AlignObjNotifications(string jwtToken, long loginUser, int importedType, long importedId)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            string EmployeeName = _employeeRepo.GetQueryable().FirstOrDefault(x => x.EmployeeId == loginUser).FirstName;
            GoalObjective align = GetImportedObjective(importedId);
            if (align != null)
            {
                long alignEmployee = align.EmployeeId;
                string alignEmployeeName = _employeeRepo.GetQueryable().FirstOrDefault(x => x.EmployeeId == alignEmployee).FirstName;
                string notification = Constants.ObjAlign;

                NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
                {
                    By = loginUser,
                    To = loginUser,
                    Url = "",
                    NotificationText = notification.Replace("<contributor>", align.ObjectiveName).Replace("<user receiving contribution>", alignEmployeeName),
                    AppId = Constants.AppID,
                    NotificationType = (int)EnumNotificationType.AlignObjectives,
                    MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                    JwtToken = jwtToken
                };
                commonService.Notifications(notificationsCommonRequest, settings);

                NotificationsCommonRequest notificationsCommonRequests = new NotificationsCommonRequest
                {
                    By = loginUser,
                    To = alignEmployee,
                    Url = "",
                    NotificationText = notification.Replace("<contributor>", align.ObjectiveName).Replace("<user receiving contribution>", EmployeeName),
                    AppId = Constants.AppID,
                    NotificationType = (int)EnumNotificationType.AlignObjectives,
                    MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                    JwtToken = jwtToken
                };
                commonService.Notifications(notificationsCommonRequests, settings);
            }
        }

        /// <summary>
        /// when clicking on Lock Goals
        /// </summary>
        /// <param name="empId"></param>
        /// <param name="jwtToken"></param>
        /// <returns></returns>
        public async Task LockGoalsNotifications(long empId, string jwtToken)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            List<UserResponse> allEmployee = commonService.GetAllUserFromUsers(jwtToken).Results;
            string reportingTo = allEmployee.FirstOrDefault(x => x.EmployeeId == empId).ReportingTo;
            string EmployeeName = allEmployee.FirstOrDefault(x => x.EmployeeId == empId).FirstName;
            string notification = Constants.LockGoalsForUser;

            NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
            {
                By = empId,
                To = empId,
                Url = "",
                NotificationText = notification.Replace("<user>", EmployeeName),
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.lockMyGoals,
                MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                JwtToken = jwtToken
            };
            commonService.Notifications(notificationsCommonRequest, settings);

            string notificationstomanager = Constants.LockGoalsForManager;
            NotificationsCommonRequest notificationsCommonRequests = new NotificationsCommonRequest
            {
                By = empId,
                To = Convert.ToInt64(reportingTo),
                Url = "",
                NotificationText = notificationstomanager.Replace("<user>", EmployeeName),
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.lockMyGoals,
                MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                JwtToken = jwtToken
            };
            commonService.Notifications(notificationsCommonRequests, settings);
        }

        public async Task BulkUnlockApproveNotificationsAndEmails(EmployeeResult users, UnLockRequest item, string jwtToken)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            UserResponse user = users.Results.FirstOrDefault(x => x.EmployeeId == item.EmployeeId);
            MailerTemplateRequest template = await commonService.GetMailerTemplate(TemplateCodes.RA.ToString(), jwtToken);
            string body = template.Body;
            body = body.Replace("<user>", user.FirstName);
            MailRequest mailRequest = new MailRequest();
            if (user.EmailId != null && template.Subject != "")
            {
                mailRequest.MailTo = user.EmailId;
                mailRequest.Subject = template.Subject;
                mailRequest.Body = body;
            }

            NotificationsCommonRequest notificationsCommonRequests = new NotificationsCommonRequest
            {
                To = item.EmployeeId,
                By = item.EmployeeId,
                Url = "",
                NotificationText = Constants.ResetOkrMessage.Replace("<user>", user.FirstName),
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.ResetOkr,
                MessageType = (int)MessageTypeForNotifications.AlertMessages,
                JwtToken = jwtToken
            };
            commonService.Notifications(notificationsCommonRequests, settings);

            if (!string.IsNullOrWhiteSpace(user.ReportingTo))
            {
                NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
                {
                    To = Convert.ToInt64(user.ReportingTo),
                    By = Convert.ToInt64(user.ReportingTo),
                    Url = "",
                    NotificationText = Constants.ResetOkrMessage.Replace("<user>", user.FirstName),
                    AppId = Constants.AppID,
                    NotificationType = (int)EnumNotificationType.ResetOkr,
                    MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                    JwtToken = jwtToken
                };
                commonService.Notifications(notificationsCommonRequest, settings);
            }
        }

        public async Task DeleteContributorsByChangingType(long loginempId, string jwtToken, string objective, long ContriEmp)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            NotificationsCommonRequest notificationsCommonRequests = new NotificationsCommonRequest
            {
                By = loginempId,
                To = ContriEmp,
                Url = "",
                NotificationText = Constants.DeleteOkrManager.Replace("<OKR>", objective),
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.DeleteOkr,
                MessageType = (int)MessageTypeForNotifications.AlertMessages,
                JwtToken = jwtToken
            };
            commonService.Notifications(notificationsCommonRequests, settings);
        }

        public GoalObjective GetGoalObjective(long GoalObjectiveId)
        {
            return goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == GoalObjectiveId && x.IsActive);
        }

        public GoalKey GetGoalKey(long goalKeyId)
        {
            return goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalKeyId == goalKeyId && (x.IsActive ?? true));
        }

        public GoalObjective GetImportedObjective(long importedId)
        {
            return goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == importedId);
        }

        public GoalObjective GetObjective(long goalId)
        {
            return goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == goalId);
        }

        public long GetObjectiveParent(long goalId)
        {
            GoalObjective result = new GoalObjective();
            long parentEmpId = 0;
            result = goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == goalId && x.ImportedId > 0);
            if (result != null)
            {
                GoalObjective parentObj = goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == result.ImportedId && x.ImportedId > 0);
                if (parentObj != null)
                {
                    parentEmpId = parentObj.EmployeeId;
                }
            }
            return parentEmpId;
        }

        public GoalKey GetDeletedKey(long GoalKeyId)
        {
            return goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalKeyId == GoalKeyId);
        }

        public long? GetKeyParent(long goalkeyId)
        {
            long? parentEmpId = 0;
            long? goalObjId = goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalKeyId == goalkeyId)?.GoalObjectiveId;
            if (goalObjId != null)
            {
                GoalObjective parentKey = goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == goalObjId);
                if (parentKey != null)
                {
                    parentEmpId = goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == parentKey.ImportedId)?.EmployeeId;
                }
            }

            return parentEmpId;
        }

        public async Task KeyContributorsNotifications(string jwtToken, long loginUser, long ContriEmployeeId,
            long keyId, long ContribKeyId, GoalKey goalKey)
        {
            GoalKey keyDetails = GetGoalKey(keyId);
            GoalObjective objectiveDetails = goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == keyDetails.GoalObjectiveId && x.IsActive);
            CycleDetailRequest cycleDetail = await GetCycleDetailGoalKey(goalKey);
            List<UserResponse> allEmployee = commonService.GetAllUserFromUsers(jwtToken).Results;
            string firstname = allEmployee.FirstOrDefault(x => x.EmployeeId == ContriEmployeeId).FirstName;
            string firstnameLoginUser = allEmployee.FirstOrDefault(x => x.EmployeeId == loginUser).FirstName;
            string emailId = allEmployee.FirstOrDefault(x => x.EmployeeId == ContriEmployeeId).EmailId;
            BlobVaultResponse keyVault = await keyVaultService.GetAzureBlobKeys();
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            string blobCdnUrl = keyVault.BlobCdnCommonUrl ?? "";

            string loginUrl = settings?.FrontEndUrl + _servicesAggregateService.Configuration.GetSection("OkrFrontendURL:SecretLogin").Value;
            string url = settings?.FrontEndUrl;
            MailerTemplateRequest template = await commonService.GetMailerTemplate(TemplateCodes.AK.ToString(), jwtToken);
            string msg;

            string metric = keyDetails.MetricId == (int)Metrics.Percentage ? Constants.Percentage : keyDetails.MetricId == (int)Metrics.Currency ? Constants.Currency : keyDetails.MetricId == (int)Metrics.Numbers ? Constants.Numbers : " ";

            string body = template.Body;
            if (!string.IsNullOrEmpty(loginUrl))
            {
                loginUrl = loginUrl + "?redirectUrl=unlock-me&empId=" + ContriEmployeeId;
            }

            string keyURL = goalKey.GoalObjectiveId == 0 ? url + "?redirectUrl=" + "KRAcceptDecline" + "/" + goalKey.AssignmentTypeId + "/" + goalKey.GoalKeyId + "/" + goalKey.GoalObjectiveId + "&empId=" + ContriEmployeeId : url + "?redirectUrl=" + "KRAcceptDecline" + "/" + goalKey.AssignmentTypeId + "/" + goalKey.GoalObjectiveId + "/" + goalKey.GoalKeyId + "&empId=" + ContriEmployeeId;

            body = body.Replace("Contri", firstname).Replace("topBar", blobCdnUrl + Constants.TopBar)
                       .Replace("logo", blobCdnUrl + Constants.LogoImages).Replace("login", blobCdnUrl + Constants.LoginButtonImage).Replace("supportEmailId", Constants.SupportEmailId)
                       .Replace("tick", blobCdnUrl + Constants.TickImages).Replace("<URL>", url + "?redirectUrl=unlock-me" + "&empId=" + ContriEmployeeId).Replace("<Frontend>", loginUrl + Constants.ModifiedLogin).Replace("<goToGoalsUrl>", loginUrl + "?redirectUrl=" + "Contributor/" + ContribKeyId + "&empId=" + ContriEmployeeId)
                       .Replace("OKRfocus", keyDetails.KeyDescription).Replace("user", firstnameLoginUser).Replace("KeyDescription", goalKey.KeyDescription).Replace("goToGoals", blobCdnUrl + Constants.GoToGoalImage)
                       .Replace("year", Convert.ToString(DateTime.Now.Year)).Replace("assignment", blobCdnUrl + Constants.OkrAssignment).Replace("srcInstagram", blobCdnUrl + Constants.Instagram).Replace("srcLinkedin", blobCdnUrl + Constants.Linkedin)
                       .Replace("srcTwitter", blobCdnUrl + Constants.Twitter).Replace("srcFacebook", blobCdnUrl + Constants.Facebook).Replace("dot", blobCdnUrl + Constants.dotImage)
                       .Replace("fb", settings.FacebookUrl).Replace("terp", settings.TwitterUrl).Replace("lk", settings.LinkedInUrl).Replace("ijk", settings.InstagramUrl).Replace("handshake", blobCdnUrl + Constants.Hand)
                       .Replace("year", Convert.ToString(DateTime.Now.Year)).Replace("cant", Constants.cantkeyword).Replace("privacy", url + Constants.Privacy).Replace("terming", url + Constants.Terms).Replace("footer", blobCdnUrl + Constants.FooterLogo)
                       .Replace("tinggg", keyURL)
                       .Replace("ghrid", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + cycleDetail.Year).Replace("<GoTo>", url + "?redirectUrl=" + "KrAssignment" + "/" + goalKey.AssignmentTypeId + "/" + ContribKeyId + "/" + goalKey.GoalObjectiveId + "/1" + "&empId=" + ContriEmployeeId + "&cycleId=" + keyDetails.CycleId + "&year=" + objectiveDetails.Year)
                       .Replace("<abcd>", url + "?redirectUrl=" + "KrAssignment" + "/" + goalKey.AssignmentTypeId + "/" + ContribKeyId + "/" + goalKey.GoalObjectiveId + "/2" + "&empId=" + ContriEmployeeId + "&cycleId=" + keyDetails.CycleId + "&year=" + objectiveDetails.Year).Replace("<bdbdbdb>", url + "?redirectUrl=unlock-me&empId=" + ContriEmployeeId);

            if (keyDetails.MetricId == (int)Metrics.Boolean || keyDetails.MetricId == (int)Metrics.NoUnits)
            {
                msg = Constants.NoUnitAlignmentofKr.Replace("<contributorname>", firstname).Replace("<KR>", goalKey.KeyDescription).Replace("<assignername>", firstnameLoginUser).Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + cycleDetail.Year); ;
            }
            else
            {
                msg = Constants.AlignmentofKr.Replace("<contributorname>", firstname).Replace("<KR>", goalKey.KeyDescription).Replace("<MV>", Convert.ToString(goalKey.TargetValue)).Replace("<assignername>", firstnameLoginUser).Replace("<MN>", metric).Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + cycleDetail.Year); ;
            }

            string notificationUrl = "KrAssignment/" + goalKey.AssignmentTypeId + "/" + ContribKeyId + "/" + goalKey.GoalObjectiveId + "/" + goalKey.KrStatusId;

            NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
            {
                By = loginUser,
                To = ContriEmployeeId,
                Url = notificationUrl,
                NotificationText = msg,
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.ObjContributors,
                MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                JwtToken = jwtToken
            };
            commonService.Notifications(notificationsCommonRequest, settings);

            if (emailId != null && template.Subject != "")
            {
                MailRequest mailRequest = new MailRequest
                {
                    MailTo = emailId,
                    Subject = template.Subject,
                    Body = body
                };
                commonService.SendEmail(mailRequest, settings);
            }
        }

        public async Task AligningParentObjective(string jwtToken, long loginUser,
            AddContributorRequest addContributorRequest, GoalKey goalKey)
        {
            List<long> lstEmpIds = new List<long>();
            lstEmpIds.Add(loginUser);
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            GoalKey goal = GetGoalKey(addContributorRequest.GoalKeyId);
            lstEmpIds.Add(Convert.ToInt32(goal.EmployeeId));
            List<Employees> allEmployee = _employeeRepo.GetQueryable().Where(x => lstEmpIds.Contains(x.EmployeeId)).ToList();
            string firstname = allEmployee.FirstOrDefault(x => x.EmployeeId == loginUser)?.FirstName;
            string sourceName = allEmployee.FirstOrDefault(x => x.EmployeeId == goal.EmployeeId)?.FirstName;
            string msg;
            string emailId = allEmployee.FirstOrDefault(x => x.EmployeeId == goal.EmployeeId)?.EmailId;
            string url = settings?.FrontEndUrl;
            BlobVaultResponse keyVault = await keyVaultService.GetAzureBlobKeys();
            string metric = goalKey.MetricId == (int)Metrics.Percentage ? Constants.Percentage : goalKey.MetricId == (int)Metrics.Currency ? Constants.Currency : goalKey.MetricId == (int)Metrics.Numbers ? Constants.Numbers : " ";
            string blobCdnUrl = keyVault.BlobCdnCommonUrl ?? "";
            string loginUrl = url + _servicesAggregateService.Configuration.GetSection("OkrFrontendURL:SecretLogin").Value;
            MailerTemplateRequest template = await commonService.GetMailerTemplate(TemplateCodes.AKR.ToString(), jwtToken);
            string body = template.Body;
            if (!string.IsNullOrEmpty(loginUrl))
            {
                loginUrl = loginUrl + "?redirectUrl=unlock-me&empId=" + goal.EmployeeId;
            }
            GoalObjective krObjective = GetGoalObjective(addContributorRequest.GoalObjectiveId);

            CycleDetailRequest cycleDetail = await GetCycleDetailGoalObject(krObjective);

            body = body.Replace("user", firstname).Replace("topBar", blobCdnUrl + Constants.TopBar)
              .Replace("logo", blobCdnUrl + Constants.LogoImages).Replace("login", blobCdnUrl + Constants.LoginButtonImage).Replace("supportEmailId", Constants.SupportEmailId)
              .Replace("tick", blobCdnUrl + Constants.TickImages).Replace("<URL>", url + "?redirectUrl=unlock-me" + "&empId=" + goal.EmployeeId).Replace("footer", blobCdnUrl + Constants.FooterLogo)
              .Replace("srcInstagram", blobCdnUrl + Constants.Instagram).Replace("srcLinkedin", blobCdnUrl + Constants.Linkedin)
              .Replace("srcTwitter", blobCdnUrl + Constants.Twitter).Replace("srcFacebook", blobCdnUrl + Constants.Facebook).Replace("fb", settings.FacebookUrl).Replace("terp", settings.TwitterUrl).Replace("lk", settings.LinkedInUrl).Replace("ijk", settings.InstagramUrl).Replace("dot", blobCdnUrl + Constants.dotImage)
              .Replace("year", Convert.ToString(DateTime.Now.Year)).Replace("Source", sourceName).Replace("KeyDescription", addContributorRequest.KeyDescription).Replace("klop", addContributorRequest.ObjectiveName)
              .Replace("privacy", url + Constants.Privacy).Replace("terming", url + Constants.Terms).Replace("<abcdefg>", url + "?redirectUrl=unlock-me&empId=" + goal.EmployeeId);
            if (goalKey.MetricId == (int)Metrics.Boolean || goalKey.MetricId == (int)Metrics.NoUnits)
            {
                msg = Constants.NoUnitBoolMsg.Replace("<Contributorname>", firstname).Replace("<KR>", addContributorRequest.KeyDescription).Replace("<Sourcename>", sourceName).Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + krObjective.Year);
                body = body.Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + krObjective.Year).Replace("with MV", "");
            }
            else
            {
                msg = Constants.ParentObjectiveMsg.Replace("<Contributorname>", firstname).Replace("<KR>", addContributorRequest.KeyDescription).Replace("<MV>", Convert.ToString(addContributorRequest.TargetValue)).Replace("<Sourcename>", sourceName).Replace("<M>", metric).Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + krObjective.Year).Replace("title", addContributorRequest.ObjectiveName);
                body = body.Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + krObjective.Year).Replace("MV", Convert.ToString(addContributorRequest.TargetValue));
            }
            body = body.Replace("tinggg", url + "?redirectUrl=" + "Feedback" + "/3/" + goalKey.GoalObjectiveId + "/" + goalKey.AssignmentTypeId + "/" + loginUser + "&empId=" + goal.EmployeeId + "&cycleId=" + goalKey.CycleId);
            NotificationsCommonRequest notificationsCommonRequests = new NotificationsCommonRequest
            {
                To = krObjective.EmployeeId,
                By = loginUser,
                Url = "Feedback" + "/3/" + goalKey.GoalObjectiveId + "/" + goalKey.AssignmentTypeId + "/" + loginUser + "/" + goalKey.CycleId,
                NotificationText = msg,
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.AlignObjectives,
                MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                JwtToken = jwtToken
            };
            commonService.Notifications(notificationsCommonRequests, settings);
            if (emailId != null && template.Subject != "")
            {
                MailRequest mailRequest = new MailRequest
                {
                    MailTo = emailId,
                    Subject = template.Subject,
                    Body = body
                };
                commonService.SendEmail(mailRequest, settings);
            }

        }


        public async Task AligningGroupTargetParentObjective(string jwtToken, long loginUser,
          AddContributorRequest addContributorRequest, GoalKey goalKey)
        {
            List<long> lstEmpIds = new List<long>();
            lstEmpIds.Add(loginUser);
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            GoalKey goal = GetGoalKey(addContributorRequest.GoalKeyId);
            lstEmpIds.Add(Convert.ToInt32(goal.EmployeeId));
            List<Employees> allEmployee = _employeeRepo.GetQueryable().Where(x => lstEmpIds.Contains(x.EmployeeId)).ToList();
            string firstname = allEmployee.FirstOrDefault(x => x.EmployeeId == loginUser)?.FirstName;
            string sourceName = allEmployee.FirstOrDefault(x => x.EmployeeId == goal.EmployeeId)?.FirstName;
            GoalObjective krObjective = GetGoalObjective(addContributorRequest.GoalObjectiveId);
            CycleDetailRequest cycleDetail = await GetCycleDetailGoalObject(krObjective);
            string metric = goalKey.MetricId == (int)Metrics.Percentage ? Constants.Percentage : goalKey.MetricId == (int)Metrics.Currency ? Constants.Currency : goalKey.MetricId == (int)Metrics.Numbers ? Constants.Numbers : " ";
            string msg = Constants.ParentGroupTargetObjectiveMsg.Replace("<Contributorname>", firstname).Replace("<KR>", addContributorRequest.KeyDescription).Replace("<MV>", Convert.ToString(addContributorRequest.TargetValue)).Replace("<Sourcename>", sourceName).Replace("<M>", metric).Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + krObjective.Year).Replace("title", addContributorRequest.ObjectiveName);
            NotificationsCommonRequest notificationsCommonRequests = new NotificationsCommonRequest
            {
                To = krObjective.EmployeeId,
                By = loginUser,
                Url = "Feedback" + "/3/" + goalKey.GoalObjectiveId + "/" + goalKey.AssignmentTypeId + "/" + loginUser + "/" + goalKey.CycleId,
                NotificationText = msg,
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.AlignObjectives,
                MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                JwtToken = jwtToken
            };
            commonService.Notifications(notificationsCommonRequests, settings);
        }

        public async Task DraftOkrNotifications(string jwtToken, UserIdentity loginUser, GoalObjective goalObjective)
        {
            BlobVaultResponse keyVault = await keyVaultService.GetAzureBlobKeys();
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            string blobCdnUrl = keyVault.BlobCdnCommonUrl ?? "";
            string loginUrl = settings?.FrontEndUrl + _servicesAggregateService.Configuration.GetSection("OkrFrontendURL:SecretLogin").Value;
            string cycle = (goalObjective.StartDate.Date <= DateTime.UtcNow.Date && goalObjective.EndDate.Date >= DateTime.UtcNow.Date) ? Constants.CurrentCycle : Constants.FutureCycle;
            TeamCycleDetails cycleDetails = await _teamCycleDetailsRepo.FirstOrDefaultAsync(x =>
                    x.TeamCycleDetailId == goalObjective.ObjectiveCycleId);
            CycleSymbols cycleSymbols = await _cycleSymbolsRepo.FirstOrDefaultAsync(x => x.CycleId == cycleDetails.CycleId && x.CycleSymbolId == cycleDetails.CycleSymbolId);

            MailerTemplateRequest template = await commonService.GetMailerTemplate(TemplateCodes.DO.ToString(), jwtToken);
            string url = settings?.FrontEndUrl;
            string body = template.Body;
            string subject = template.Subject;

            if (!string.IsNullOrEmpty(loginUrl))
            {
                loginUrl = loginUrl + "?redirectUrl=unlock-me&empId=" + loginUser.EmployeeId;
            }

            body = body.Replace("topBar", blobCdnUrl + Constants.TopBar).Replace("<URL>", url + "?redirectUrl=unlock-me" + "&empId=" + loginUser.EmployeeId)
                .Replace("logo", blobCdnUrl + Constants.LogoImages).Replace("loggedInButton", blobCdnUrl + Constants.LoginButtonImage)
                .Replace("name", loginUser.FirstName).Replace("draftImage", blobCdnUrl + Constants.DraftImage)
                .Replace("KeyDescription", goalObjective.ObjectiveName).Replace("<Button>", url + "?redirectUrl=unlock-me&empId=" + loginUser.EmployeeId).Replace("supportEmailId", Constants.SupportEmailId)
                .Replace("footer", blobCdnUrl + Constants.FooterLogo).Replace("privacy", loginUrl + "/" + Constants.Privacy)
                .Replace("dot", blobCdnUrl + Constants.dotImage).Replace("terming", url + Constants.Terms).Replace("contact", url + Constants.Terms)
                .Replace("technicalSupport", loginUrl + "/" + Constants.Terms).Replace("year", Convert.ToString(DateTime.Now.Year))
                .Replace("<GoalUrl>", url + "?redirectUrl=KRAcceptDecline/1/" + goalObjective.GoalObjectiveId + "&empId=" + loginUser.EmployeeId + "&cycleId=" + goalObjective.ObjectiveCycleId)
                .Replace("srcInstagram", blobCdnUrl + Constants.Instagram).Replace("srcLinkedin", blobCdnUrl + Constants.Linkedin)
                .Replace("<cycle>", cycle + " " + "cycle" + " " + cycleSymbols.SymbolName + " " + goalObjective.Year)
                .Replace("srcTwitter", blobCdnUrl + Constants.Twitter).Replace("srcFacebook", blobCdnUrl + Constants.Facebook).Replace("fb", settings.FacebookUrl).Replace("terp", settings.TwitterUrl).Replace("lk", settings.LinkedInUrl).Replace("ijk", settings.InstagramUrl);

            subject = subject.Replace("<username>", loginUser.FirstName);


            if (loginUser.EmailId != null && template.Subject != "")
            {
                MailRequest mailRequest = new MailRequest
                {
                    MailTo = loginUser.EmailId,
                    Subject = subject,
                    Body = body
                };
                commonService.SendEmail(mailRequest, settings);
            }

            NotificationsCommonRequest notificationsCommonRequests = new NotificationsCommonRequest
            {
                To = loginUser.EmployeeId,
                By = loginUser.EmployeeId,
                Url = "",
                NotificationText = Constants.DraftOkrAlert.Replace("<OKR name>", goalObjective.ObjectiveName).Replace("<cycle>", cycle + " " + "cycle" + " " + cycleSymbols.SymbolName + " " + goalObjective.Year),
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.DraftOkr,
                MessageType = (int)MessageTypeForNotifications.AlertMessages,
                JwtToken = jwtToken
            };
            commonService.Notifications(notificationsCommonRequests, settings);
        }


        public async Task TeamKeyContributorsNotifications(string jwtToken, long loginUser,
            long contribEmployeeId, long keyId, long contribKeyId, GoalKey goalKey)
        {
            GoalKey keyDetails = GetGoalKey(keyId);
            GoalObjective objectiveDetails = goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == keyDetails.GoalObjectiveId && x.IsActive);
            BlobVaultResponse keyVault = await keyVaultService.GetAzureBlobKeys();
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            string blobCdnUrl = keyVault.BlobCdnCommonUrl ?? "";
            CycleDetailRequest cycleDetail = await GetCycleDetailGoalObject(objectiveDetails);
            string loginUrl = settings?.FrontEndUrl + _servicesAggregateService.Configuration.GetSection("OkrFrontendURL:SecretLogin").Value;
            List<UserResponse> allEmployee = commonService.GetAllUserFromUsers(jwtToken).Results;
            string firstname = allEmployee.FirstOrDefault(x => x.EmployeeId == contribEmployeeId).FirstName;
            string firstNameLoginUser = allEmployee.FirstOrDefault(x => x.EmployeeId == loginUser).FirstName;
            string msg = string.Empty;
            string metric = keyDetails.MetricId == (int)Metrics.Percentage ? Constants.Percentage : keyDetails.MetricId == (int)Metrics.Currency ? Constants.Currency : keyDetails.MetricId == (int)Metrics.Numbers ? Constants.Numbers : " ";
            string EmailId = allEmployee.FirstOrDefault(x => x.EmployeeId == contribEmployeeId).EmailId;

            MailerTemplateRequest template = await commonService.GetMailerTemplate(TemplateCodes.AK.ToString(), jwtToken);

            string body = template.Body;
            if (!string.IsNullOrEmpty(loginUrl))
            {
                loginUrl = loginUrl + "?redirectUrl=unlock-me&empId=" + contribEmployeeId;
            }

            string url = settings?.FrontEndUrl;


            if (keyDetails.MetricId == (int)Metrics.Boolean || keyDetails.MetricId == (int)Metrics.NoUnits)
            {
                msg = Constants.NoUnitAlignmentofKr.Replace("<contributorname>", firstname).Replace("<KR>", goalKey.KeyDescription).Replace("<assignername>", firstNameLoginUser).Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + cycleDetail.Year);
            }
            else
            {
                msg = Constants.AlignmentofKr.Replace("<contributorname>", firstname).Replace("<KR>", goalKey.KeyDescription).Replace("<MV>", Convert.ToString(goalKey.TargetValue)).Replace("<assignername>", firstNameLoginUser).Replace("<MN>", metric).Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + cycleDetail.Year); ;
            }

            NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
            {
                By = loginUser,
                To = contribEmployeeId,
                Url = "KrAssignment/" + goalKey.AssignmentTypeId + "/" + contribKeyId + "/" + goalKey.GoalObjectiveId + "/" + goalKey.KrStatusId,
                NotificationText = msg,
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.ObjContributors,
                MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                JwtToken = jwtToken
            };
            commonService.Notifications(notificationsCommonRequest, settings);

            string keyURL = goalKey.GoalObjectiveId == 0 ? url + "?redirectUrl=" + "KRAcceptDecline" + "/" + goalKey.AssignmentTypeId + "/" + goalKey.GoalKeyId + "/" + goalKey.GoalObjectiveId + "&empId=" + contribEmployeeId + "&cycleId=" + goalKey.CycleId : url + "?redirectUrl=" + "KRAcceptDecline" + "/" + goalKey.AssignmentTypeId + "/" + goalKey.GoalObjectiveId + "/" + goalKey.GoalKeyId + "&empId=" + contribEmployeeId + "&cycleId=" + goalKey.CycleId;

            body = body.Replace("Contri", firstname).Replace("topBar", blobCdnUrl + Constants.TopBar)
                       .Replace("logo", blobCdnUrl + Constants.LogoImages).Replace("login", blobCdnUrl + Constants.LoginButtonImage).Replace("supportEmailId", Constants.SupportEmailId)
                       .Replace("tick", blobCdnUrl + Constants.TickImages).Replace("<URL>", url + "?redirectUrl=unlock-me" + "&empId=" + contribEmployeeId).Replace("<Frontend>", loginUrl + Constants.ModifiedLogin).Replace("<goToGoalsUrl>", blobCdnUrl + "?redirectUrl=" + "Contributor/" + contribKeyId + "&empId=" + contribEmployeeId)
                       .Replace("OKRfocus", keyDetails.KeyDescription).Replace("user", firstNameLoginUser).Replace("KeyDescription", goalKey.KeyDescription).Replace("goToGoals", blobCdnUrl + Constants.GoToGoalImage)
                       .Replace("year", Convert.ToString(DateTime.Now.Year)).Replace("assignment", blobCdnUrl + Constants.OkrAssignment).Replace("dot", blobCdnUrl + Constants.dotImage)
                       .Replace("year", Convert.ToString(DateTime.Now.Year)).Replace("cant", Constants.cantkeyword).Replace("privacy", url + Constants.Privacy).Replace("terming", url + Constants.Terms).Replace("footer", blobCdnUrl + Constants.FooterLogo)
                       .Replace("tinggg", keyURL).Replace("<GoTo>", url + "?redirectUrl=" + "KrAssignment" + "/" + goalKey.AssignmentTypeId + "/" + contribKeyId + "/" + goalKey.GoalObjectiveId + "/1" + "&empId=" + contribEmployeeId + "&cycleId=" + keyDetails.CycleId + "&year=" + objectiveDetails.Year)
                       .Replace("<abcd>", url + "?redirectUrl=" + "KrAssignment" + "/" + goalKey.AssignmentTypeId + "/" + contribKeyId + "/" + goalKey.GoalObjectiveId + "/2" + "&empId=" + contribEmployeeId + "&cycleId=" + keyDetails.CycleId + "&year=" + objectiveDetails.Year).Replace("<bdbdbdb>", url + "?redirectUrl=unlock-me&empId=" + contribEmployeeId)
                       .Replace("srcInstagram", blobCdnUrl + Constants.Instagram).Replace("srcLinkedin", blobCdnUrl + Constants.Linkedin).Replace("handshake", blobCdnUrl + Constants.Hand)
                       .Replace("ghrid", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + cycleDetail.Year)
                       .Replace("srcTwitter", blobCdnUrl + Constants.Twitter).Replace("srcFacebook", blobCdnUrl + Constants.Facebook).Replace("fb", settings.FacebookUrl).Replace("terp", settings.TwitterUrl).Replace("lk", settings.LinkedInUrl).Replace("ijk", settings.InstagramUrl);

            if (EmailId != null && template.Subject != "")
            {
                MailRequest mailRequest = new MailRequest
                {
                    MailTo = EmailId,
                    Subject = template.Subject,
                    Body = body
                };
                commonService.SendEmail(mailRequest, settings);
            }
        }

        public async Task UpdateContributorsOkrNotifications(GoalObjective goalObjective,
            UserIdentity userIdentity, string jwtToken)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            CycleDetailRequest cycleDetail = await GetCycleDetailGoalObject(goalObjective);
            NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
            {
                By = userIdentity.EmployeeId,
                To = goalObjective.EmployeeId,
                Url = "",
                NotificationText = Constants.UpdateContributorOkrMsg.Replace("<ownername>", userIdentity.FirstName).Replace("<OKR>", goalObjective.ObjectiveName).Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + cycleDetail.Year),
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.ObjContributors,
                MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                JwtToken = jwtToken
            };
            commonService.Notifications(notificationsCommonRequest, settings);
        }

        public async Task UpdateContributorsKeyNotifications(GoalKey goalKey, UserIdentity userIdentity, string jwtToken)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            CycleDetailRequest cycleDetail = await GetCycleDetailGoalKey(goalKey);
            NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
            {
                By = userIdentity.EmployeeId,
                To = Convert.ToInt64(goalKey.EmployeeId),
                Url = "",
                NotificationText = Constants.UpdateContributorOkrMsg.Replace("<ownername>", userIdentity.FirstName).Replace("<OKR>", goalKey.KeyDescription)
                .Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + cycleDetail.Year),
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.ObjContributors,
                MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                JwtToken = jwtToken
            };
            commonService.Notifications(notificationsCommonRequest, settings);
        }
        public async Task UpdateContributorsKeyNotifications2(List<GoalKey> goalKey, UserIdentity userIdentity, string jwtToken)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            foreach (GoalKey item in goalKey)
            {
                CycleDetailRequest cycleDetail = await GetCycleDetailGoalKey(item);
                NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
                {
                    By = userIdentity.EmployeeId,
                    To = Convert.ToInt64(item.EmployeeId),
                    Url = "",
                    NotificationText = Constants.UpdateContributorOkrMsg.Replace("<ownername>", userIdentity.FirstName).Replace("<OKR>", item.KeyDescription)
                    .Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + cycleDetail.Year),
                    AppId = Constants.AppID,
                    NotificationType = (int)EnumNotificationType.ObjContributors,
                    MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                    JwtToken = jwtToken
                };
                commonService.Notifications(notificationsCommonRequest, settings);
            }

        }
        public async Task UpdateProgress(long? senderEmpid, GoalKey contributors,
            string jwtToken, long goalKeyId, decimal currentValue, int year)

        {
            if (contributors.EmployeeId != 0)
            {
                ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
                BlobVaultResponse keyVault = await keyVaultService.GetAzureBlobKeys();
                string blobCdnUrl = keyVault.BlobCdnCommonUrl ?? "";
                string loginUrl = settings?.FrontEndUrl + _servicesAggregateService.Configuration.GetSection("OkrFrontendURL:SecretLogin").Value;
                List<UserResponse> allEmployee = commonService.GetAllUserFromUsers(jwtToken).Results;
                UserResponse contriDetails = allEmployee.FirstOrDefault(x => x.EmployeeId == contributors.EmployeeId);
                if (contriDetails != null)
                {
                    string url = settings?.FrontEndUrl;
                    string firstNameLoginUser = string.Empty;
                    if (!string.IsNullOrEmpty(loginUrl))
                    {
                        loginUrl = loginUrl + "?redirectUrl=unlock-me&empId=" + contributors.EmployeeId;


                    }
                    GoalKey keyDetails = goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalKeyId == goalKeyId && (x.IsActive ?? true));
                    GoalObjective objectiveDetails = goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == keyDetails.GoalObjectiveId);
                    firstNameLoginUser = allEmployee.FirstOrDefault(x => x.EmployeeId == senderEmpid).FirstName;
                    string firstname = contriDetails.FirstName;
                    string emailId = contriDetails.EmailId;
                    string finalCurrentvalue = "";
                    MailerTemplateRequest template = new MailerTemplateRequest();
                    string cycleDetail = await GetCycleDetails(keyDetails);
                    if ((contributors.MetricId == (int)MetricType.NoUnits) || (contributors.MetricId == (int)MetricType.Boolean))
                    {
                        template = await commonService.GetMailerTemplate(TemplateCodes.KP.ToString(), jwtToken);
                    }
                    else
                    {
                        template = await commonService.GetMailerTemplate(TemplateCodes.KP2.ToString(), jwtToken);
                        if (contributors.MetricId == (int)MetricType.Currency)
                        {
                            finalCurrentvalue = currentValue.ToString() + Constants.DollarSymbol;
                        }
                        if (contributors.MetricId == (int)MetricType.Numbers)
                        {
                            finalCurrentvalue = currentValue.ToString() + Constants.numberText;
                        }
                        if (contributors.MetricId == (int)MetricType.Percentage)
                        {
                            finalCurrentvalue = currentValue.ToString() + Constants.percentageText;
                        }
                    }

                    string body = template.Body;
                    string subject = template.Subject.Replace("<Contributor name>", firstNameLoginUser);

                    string keyUrl = contributors.GoalObjectiveId != 0 ? url + "?redirectUrl=" + "KRAcceptDecline" + "/" + contributors.AssignmentTypeId + "/" + contributors.GoalObjectiveId + "/" + contributors.GoalKeyId + "&empId=" + contributors.EmployeeId + "&cycleId=" + contributors.CycleId + "&year=" + year : url + "?redirectUrl=" + "KRAcceptDecline" + "/" + contributors.AssignmentTypeId + "/" + contributors.GoalKeyId + "/" + contributors.GoalObjectiveId + "&empId=" + contributors.EmployeeId + "&cycleId=" + contributors.CycleId + "&year=" + year;
                    string notificationsURL = contributors.GoalObjectiveId != 0 ? "KRAcceptDecline" + "/" + contributors.AssignmentTypeId + "/" + contributors.GoalObjectiveId + "/" + contributors.GoalKeyId : "KRAcceptDecline" + "/" + contributors.AssignmentTypeId + "/" + contributors.GoalKeyId + "/" + contributors.GoalObjectiveId;

                    if (keyDetails.Score > 100)
                    {
                        keyDetails.Score = 100;
                    }
                    if (keyDetails.Score < 0)
                    {
                        keyDetails.Score = 0;
                    }

                    body = body.Replace("topBar", blobCdnUrl + Constants.TopBar)
                       .Replace("logo", blobCdnUrl + Constants.LogoImages)
                       .Replace("tick", blobCdnUrl + Constants.TickImages).Replace("<URL>", url + "?redirectUrl=unlock-me" + "&empId=" + contributors.EmployeeId).Replace("footer", blobCdnUrl + Constants.FooterLogo)
                       .Replace("dot", blobCdnUrl + Constants.dotImage)
                           .Replace("year", Convert.ToString(DateTime.Now.Year)).Replace("keyDescription", contributors.KeyDescription).
                       Replace("privacy", url + Constants.Privacy).Replace("terming", url + Constants.Terms).Replace("hand-shake", blobCdnUrl + Constants.Hand)
                        .Replace("tinggg", keyUrl)
                       .Replace("<abcdefg>", keyUrl)
                        .Replace("srcInstagram", blobCdnUrl + Constants.Instagram).Replace("srcLinkedin", blobCdnUrl + Constants.Linkedin)
                         .Replace("srcTwitter", blobCdnUrl + Constants.Twitter).Replace("srcFacebook", blobCdnUrl + Constants.Facebook)
                        .Replace("fb", settings.FacebookUrl).Replace("terp", settings.TwitterUrl).Replace("lk", settings.LinkedInUrl).Replace("changesinokr", blobCdnUrl + Constants.ChangesinOkr)
                         .Replace("ijk", settings.InstagramUrl).Replace("source", firstNameLoginUser).Replace("name", firstname).Replace("ProgressPercentage", Decimal.Truncate(keyDetails.Score).ToString() + "%")
                         .Replace("ProgressValue", finalCurrentvalue)
                         .Replace("<cycle>", cycleDetail);

                    if (contributors.AssignmentTypeId == 2)
                    {
                        string objName = GetGoalObjective(contributors.GoalObjectiveId).ObjectiveName;
                        string finalobjName = "linked to " + objName.Trim();
                        body = body.Replace("KRtitle", contributors.KeyDescription.Trim()).Replace("ParentObjective", finalobjName.Trim());
                    }
                    else
                    {
                        body = body.Replace("KRtitle", contributors.KeyDescription.Trim()).Replace("ParentObjective", "");
                    }



                    if (emailId != null && template.Subject != "")
                    {
                        MailRequest mailRequest = new MailRequest
                        {
                            MailTo = emailId,
                            Subject = subject,
                            Body = body
                        };
                        commonService.SendEmail(mailRequest, settings);
                    }

                    NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
                    {
                        By = (long)senderEmpid,
                        To = Convert.ToInt64(contributors.EmployeeId),
                        Url = notificationsURL,
                        NotificationText = Constants.ProgressUpdate.Replace("<contributor>", firstNameLoginUser)
                        .Replace("<KR>", contributors.KeyDescription).Replace("<cycle>", cycleDetail),
                        AppId = Constants.AppID,
                        NotificationType = (int)EnumNotificationType.ObjContributors,
                        MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                        JwtToken = jwtToken
                    };
                    commonService.Notifications(notificationsCommonRequest, settings);
                }
            }
        }
        public async Task VirtualLinkingNotifications(long empId, UserIdentity userIdentity, string jwtToken)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            List<UserResponse> allEmployee = commonService.GetAllUserFromUsers(jwtToken).Results;
            UserResponse leaderDetails = allEmployee.FirstOrDefault(x => x.EmployeeId == empId);
            string leaderFirstName = leaderDetails == null ? "N" : leaderDetails.FirstName;
            NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
            {
                By = userIdentity.EmployeeId,
                To = empId,
                Url = "",
                NotificationText = Constants.VirtualLinkingMsg.Replace("<LeaderName>", leaderFirstName)
                    .Replace("<UserName>", userIdentity.FirstName),
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.ObjContributors,
                MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                JwtToken = jwtToken
            };
            commonService.Notifications(notificationsCommonRequest, settings);
        }
        public async Task UpdateDueDateNotifications(List<DueDateResponse> dueDateResponse,
            int goaltype, string jwtToken, long loginEmpId)
        {
            ServiceSettingUrlResponse settings = keyVaultService.GetSettingsAndUrls().Result;
            List<UserResponse> allEmployee = commonService.GetAllUserFromUsers(jwtToken).Results;
            UserResponse leaderDetails = allEmployee.FirstOrDefault(x => x.EmployeeId == loginEmpId);

            if (dueDateResponse.Count > 0)
            {
                foreach (DueDateResponse item in dueDateResponse)
                {
                    string notificationsText = string.Empty;
                    string url = string.Empty;
                    if (item.EmployeeId != loginEmpId)
                    {
                        if (item.OkrId > 0)
                        {
                            GoalObjective objName = goalObjectiveRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == item.OkrId && x.IsActive);
                            if (objName != null)
                            {
                                CycleDetailRequest cycleDetail = await GetCycleDetailGoalObject(objName);

                                GoalKey keyName = goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalObjectiveId == objName.GoalObjectiveId && (x.IsActive ?? true));
                                notificationsText = Constants.UpdateGoalObjective.Replace("<OKR>", objName.ObjectiveName).Replace("<Owner>", leaderDetails.FirstName)
                                     .Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + objName.Year);
                                if (keyName != null)
                                {
                                    url = "hightlightOKR/" + item.OkrId + "/" + keyName.GoalKeyId + "/1";
                                }
                            }
                        }
                        else
                        {
                            GoalKey keyName = goalKeyRepo.GetQueryable().FirstOrDefault(x => x.GoalKeyId == item.KrId.FirstOrDefault() && (x.IsActive ?? true));
                            CycleDetailRequest cycleDetail = await GetCycleDetailGoalKey(keyName);
                            if (keyName.GoalObjectiveId > 0)
                            {
                                url = "hightlightOKR/" + keyName.GoalObjectiveId + "/" + keyName.GoalKeyId + "/1";
                            }
                            else
                            {
                                url = "hightlightOKR/" + item.KrId.FirstOrDefault() + "/2";
                            }
                            notificationsText = Constants.UpdateGoalObjective.Replace("<OKR>", keyName.KeyDescription).Replace("<Owner>", leaderDetails.FirstName)
                                     .Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + cycleDetail.Year); ;

                        }
                        if (url != "")
                        {
                            NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
                            {
                                By = loginEmpId,
                                To = item.EmployeeId,
                                Url = url,
                                NotificationText = notificationsText,
                                AppId = Constants.AppID,
                                NotificationType = (int)EnumNotificationType.ObjContributors,
                                MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                                JwtToken = jwtToken
                            };
                            commonService.Notifications(notificationsCommonRequest, settings);
                        }
                    }
                }
            }
        }
        public async Task CoachPublicOkrNotificationsForTeamLeader(string jwtToken,
            UserIdentity loginUser, GoalObjective goalObjective)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            CycleDetailRequest cycleDetail = await GetCycleDetailGoalObject(goalObjective);
            NotificationsCommonRequest notificationsCommonRequests = new NotificationsCommonRequest
            {
                To = goalObjective.Owner,
                By = loginUser.EmployeeId,
                Url = "teamOkr/" + goalObjective.TeamId + "/" + goalObjective.GoalObjectiveId + "/" + goalObjective.ObjectiveCycleId + "/" + goalObjective.Year,
                NotificationText = Constants.CoachPublicOkrNotificationsForTeamLeader.Replace("<Coach Name>", loginUser.FirstName).Replace("<OKR name>", goalObjective.ObjectiveName).Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + cycleDetail.Year),
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.KrUpdate,
                MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                JwtToken = jwtToken
            };
            commonService.Notifications(notificationsCommonRequests, settings);
        }
        public async Task TeamKeyContributorsNotifications2(string jwtToken, long loginUser,
            List<ContributorGoalKeyMapping> contribEmployeeId, List<GoalKey> contributorGoalKeyDetails,
            List<GoalKey> keyAllDetails, List<GoalObjective> objectives)
        {
            BlobVaultResponse keyVault = await keyVaultService.GetAzureBlobKeys();
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            string blobCdnUrl = keyVault.BlobCdnCommonUrl ?? "";
            string loginUrl = settings?.FrontEndUrl + _servicesAggregateService.Configuration.GetSection("OkrFrontendURL:SecretLogin").Value;
            List<long> allContrEmpids = contribEmployeeId.Select(x => x.ContributorEmployeeId).ToList();
            List<Employees> allEmployee = _employeeRepo.GetQueryable().Where(x => allContrEmpids.Contains(x.EmployeeId)).ToList();
            Employees loginUserDetails = _employeeRepo.GetQueryable().FirstOrDefault(x => x.EmployeeId == loginUser);
            MailerTemplateRequest template = await commonService.GetMailerTemplate(TemplateCodes.AK.ToString(), jwtToken);
            string url = settings?.FrontEndUrl;
            foreach (ContributorGoalKeyMapping item in contribEmployeeId)
            {
                GoalKey keyDetails = keyAllDetails.FirstOrDefault(x => x.GoalKeyId == item.GoalKeyId && (x.IsActive ?? true));
                GoalObjective objectiveDetails = objectives.FirstOrDefault(x => x.GoalObjectiveId == keyDetails.GoalObjectiveId && x.IsActive);
                GoalKey goalKey = contributorGoalKeyDetails.FirstOrDefault(x => x.GoalKeyId == item.ContributorGoalKeyId);
                Task<string> cycleDetails = GetCycleDetails1(objectiveDetails);
                string EmailId = allEmployee.FirstOrDefault(x => x.EmployeeId == item.ContributorEmployeeId).EmailId;
                string firstname = allEmployee.FirstOrDefault(x => x.EmployeeId == item.ContributorEmployeeId).FirstName;
                string body = template.Body;
                if (!string.IsNullOrEmpty(loginUrl))
                {
                    loginUrl = loginUrl + "?redirectUrl=unlock-me&empId=" + item.ContributorEmployeeId;
                }
                NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
                {
                    By = loginUser,
                    To = item.ContributorEmployeeId,
                    Url = "KrAssignment/" + goalKey.AssignmentTypeId + "/" + item.ContributorGoalKeyId + "/" + goalKey.GoalObjectiveId + "/" + goalKey.KrStatusId + "/" + goalKey.CycleId,
                    NotificationText = Constants.KrAssignment.Replace("<Owner>", loginUserDetails.FirstName + " " + loginUserDetails.LastName).Replace("<cycle>", Convert.ToString(cycleDetails.Result)).Replace("<target>", Convert.ToString(goalKey.TargetValue)).Replace("<KR>", goalKey.KeyDescription).Replace("<title>", objectiveDetails.ObjectiveName),
                    AppId = Constants.AppID,
                    NotificationType = (int)EnumNotificationType.KrAssignmentRequest1to1,
                    MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                    JwtToken = jwtToken,
                    Actionable = true,
                    NotificationOnId = item.ContributorGoalKeyId,
                    NotificationOnTypeId = 2,
                };
                commonService.Notifications(notificationsCommonRequest, settings);
                string keyURL = goalKey.GoalObjectiveId == 0 ? url + "?redirectUrl=" + "KRAcceptDecline" + "/" + goalKey.AssignmentTypeId + "/" + goalKey.GoalKeyId + "/" + goalKey.GoalObjectiveId + "&empId=" + item.ContributorEmployeeId + "&cycleId=" + goalKey.CycleId : url + "?redirectUrl=" + "KRAcceptDecline" + "/" + goalKey.AssignmentTypeId + "/" + goalKey.GoalObjectiveId + "/" + goalKey.GoalKeyId + "&empId=" + item.ContributorEmployeeId + "&cycleId=" + goalKey.CycleId;

                body = body.Replace("Contri", firstname).Replace("topBar", blobCdnUrl + Constants.TopBar)
                           .Replace("logo", blobCdnUrl + Constants.LogoImages).Replace("login", blobCdnUrl + Constants.LoginButtonImage).Replace("supportEmailId", Constants.SupportEmailId)
                           .Replace("tick", blobCdnUrl + Constants.TickImages).Replace("<URL>", url + "?redirectUrl=unlock-me" + "&empId=" + item.ContributorEmployeeId).Replace("<Frontend>", loginUrl + Constants.ModifiedLogin).Replace("<goToGoalsUrl>", blobCdnUrl + "?redirectUrl=" + "Contributor/" + item.ContributorGoalKeyId + "&empId=" + item.ContributorEmployeeId)
                           .Replace("OKRfocus", keyDetails.KeyDescription).Replace("user", loginUserDetails.FirstName).Replace("KDescription", goalKey.KeyDescription).Replace("goToGoals", blobCdnUrl + Constants.GoToGoalImage)
                           .Replace("year", Convert.ToString(DateTime.Now.Year)).Replace("assignment", blobCdnUrl + Constants.OkrAssignment).Replace("dot", blobCdnUrl + Constants.dotImage)
                           .Replace("year", Convert.ToString(DateTime.Now.Year)).Replace("cant", Constants.cantkeyword).Replace("privacy", url + Constants.Privacy).Replace("terming", url + Constants.Terms).Replace("footer", blobCdnUrl + Constants.FooterLogo)
                           .Replace("tinggg", keyURL)
                           .Replace("<bdbdbdb>", url + "?redirectUrl=unlock-me&empId=" + item.ContributorEmployeeId)
                           .Replace("srcInstagram", blobCdnUrl + Constants.Instagram).Replace("srcLinkedin", blobCdnUrl + Constants.Linkedin).Replace("handshake", blobCdnUrl + Constants.Hand)
                           .Replace("srcTwitter", blobCdnUrl + Constants.Twitter).Replace("srcFacebook", blobCdnUrl + Constants.Facebook).Replace("fb", settings.FacebookUrl).Replace("terp", settings.TwitterUrl).Replace("lk", settings.LinkedInUrl).Replace("ijk", settings.InstagramUrl)
                           .Replace("OTitle", objectiveDetails.ObjectiveName).Replace("value", Convert.ToString(goalKey.TargetValue))
                           .Replace("ghrid", Convert.ToString(cycleDetails.Result)).Replace("bcccscc", "assignment")
                            .Replace("<abcdefg>", url + "?redirectUrl=" + "KRAcceptDecline" + "/" + goalKey.AssignmentTypeId + "/" + goalKey.GoalObjectiveId + "/" + goalKey.GoalKeyId + "&empId=" + goalKey.EmployeeId + "&cycleId=" + goalKey.CycleId + "&year=" + objectiveDetails.Year);

                if (EmailId != null && template.Subject != "")
                {
                    MailRequest mailRequest = new MailRequest
                    {
                        MailTo = EmailId,
                        Subject = template.Subject,
                        Body = body
                    };
                    commonService.SendEmail(mailRequest, settings);
                }
            }

        }
        public async Task KeyContributorsNotifications2(string jwtToken, long loginUser,
            List<ContributorGoalKeyMapping> contribEmployeeId, List<GoalKey> contributorGoalKeyDetails,
            List<GoalKey> keyAllDetails, List<GoalObjective> objectives)
        {

            BlobVaultResponse keyVault = await keyVaultService.GetAzureBlobKeys();
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            string blobCdnUrl = keyVault.BlobCdnCommonUrl ?? "";
            string loginUrl = settings?.FrontEndUrl + _servicesAggregateService.Configuration.GetSection("OkrFrontendURL:SecretLogin").Value;
            List<long> allContrEmpids = contribEmployeeId.Select(x => x.ContributorEmployeeId).ToList();
            List<Employees> allEmployee = _employeeRepo.GetQueryable().Where(x => allContrEmpids.Contains(x.EmployeeId)).ToList();
            Employees loginUserDetails = _employeeRepo.GetQueryable().FirstOrDefault(x => x.EmployeeId == loginUser);
            MailerTemplateRequest template = await commonService.GetMailerTemplate(TemplateCodes.AK.ToString(), jwtToken);
            string url = settings?.FrontEndUrl;
            foreach (ContributorGoalKeyMapping item in contribEmployeeId)
            {
                GoalKey keyDetails = keyAllDetails.FirstOrDefault(x => x.GoalKeyId == item.GoalKeyId && (x.IsActive ?? true));
                GoalObjective objectiveDetails = objectives.FirstOrDefault(x => x.GoalObjectiveId == keyDetails.GoalObjectiveId && x.IsActive);
                GoalKey goalKey = contributorGoalKeyDetails.FirstOrDefault(x => x.GoalKeyId == item.ContributorGoalKeyId);
                Task<string> cycleDetails = GetCycleDetails(goalKey);
                string EmailId = allEmployee.FirstOrDefault(x => x.EmployeeId == item.ContributorEmployeeId).EmailId;
                string firstname = allEmployee.FirstOrDefault(x => x.EmployeeId == item.ContributorEmployeeId).FirstName;
                string body = template.Body;
                if (!string.IsNullOrEmpty(loginUrl))
                {
                    loginUrl = loginUrl + "?redirectUrl=unlock-me&empId=" + item.ContributorEmployeeId;
                }
                NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
                {
                    By = loginUser,
                    To = item.ContributorEmployeeId,
                    Url = "KrAssignment/" + goalKey.AssignmentTypeId + "/" + item.ContributorGoalKeyId + "/" + goalKey.GoalObjectiveId + "/" + goalKey.KrStatusId + "/" + goalKey.CycleId,
                    NotificationText = Constants.KrAssignment.Replace("<Owner>", loginUserDetails.FirstName + " " + loginUserDetails.LastName).Replace("<cycle>", Convert.ToString(cycleDetails.Result)).Replace("<target>", Convert.ToString(goalKey.TargetValue)).Replace("<KR>", goalKey.KeyDescription).Replace("<title>", objectiveDetails.ObjectiveName),
                    AppId = Constants.AppID,
                    NotificationType = (int)EnumNotificationType.KrAssignmentRequest1to1,
                    MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                    JwtToken = jwtToken,
                    Actionable = true,
                    NotificationOnId = item.ContributorGoalKeyId,
                    NotificationOnTypeId = 2,
                };
                commonService.Notifications(notificationsCommonRequest, settings);

                string keyURL = goalKey.GoalObjectiveId == 0 ? url + "?redirectUrl=" + "KRAcceptDecline" + "/" + goalKey.AssignmentTypeId + "/" + goalKey.GoalKeyId + "/" + goalKey.GoalObjectiveId + "&empId=" + item.ContributorEmployeeId + "&cycleId=" + keyDetails.CycleId : url + "?redirectUrl=" + "KRAcceptDecline" + "/" + goalKey.AssignmentTypeId + "/" + goalKey.GoalObjectiveId + "/" + goalKey.GoalKeyId + "&empId=" + item.ContributorEmployeeId + "&cycleId=" + keyDetails.CycleId;

                body = body.Replace("Contri", firstname).Replace("topBar", blobCdnUrl + Constants.TopBar)
                           .Replace("logo", blobCdnUrl + Constants.LogoImages).Replace("login", blobCdnUrl + Constants.LoginButtonImage).Replace("supportEmailId", Constants.SupportEmailId)
                           .Replace("tick", blobCdnUrl + Constants.TickImages).Replace("<URL>", url + "?redirectUrl=unlock-me" + "&empId=" + item.ContributorEmployeeId).Replace("<Frontend>", loginUrl + Constants.ModifiedLogin).Replace("<goToGoalsUrl>", blobCdnUrl + "?redirectUrl=" + "Contributor/" + item.ContributorGoalKeyId + "&empId=" + item.ContributorEmployeeId)
                           .Replace("OKRfocus", keyDetails.KeyDescription).Replace("user", loginUserDetails.FirstName).Replace("KDescription", goalKey.KeyDescription).Replace("goToGoals", blobCdnUrl + Constants.GoToGoalImage)
                           .Replace("year", Convert.ToString(DateTime.Now.Year)).Replace("assignment", blobCdnUrl + Constants.OkrAssignment).Replace("dot", blobCdnUrl + Constants.dotImage)
                           .Replace("year", Convert.ToString(DateTime.Now.Year)).Replace("cant", Constants.cantkeyword).Replace("privacy", url + Constants.Privacy).Replace("terming", url + Constants.Terms).Replace("footer", blobCdnUrl + Constants.FooterLogo)
                           .Replace("tinggg", keyURL).
                           Replace("<bdbdbdb>", url + "?redirectUrl=unlock-me&empId=" + item.ContributorEmployeeId)
                           .Replace("srcInstagram", blobCdnUrl + Constants.Instagram).Replace("srcLinkedin", blobCdnUrl + Constants.Linkedin).Replace("handshake", blobCdnUrl + Constants.Hand)
                           .Replace("srcTwitter", blobCdnUrl + Constants.Twitter).Replace("srcFacebook", blobCdnUrl + Constants.Facebook).Replace("fb", settings.FacebookUrl).Replace("terp", settings.TwitterUrl).Replace("lk", settings.LinkedInUrl).Replace("ijk", settings.InstagramUrl)
                           .Replace("OTitle", objectiveDetails.ObjectiveName).Replace("value", Convert.ToString(goalKey.TargetValue))
                          .Replace("ghrid", Convert.ToString(cycleDetails.Result)).Replace("bcccscc", "assignment")
                           .Replace("<abcdefg>", url + "?redirectUrl=" + "KRAcceptDecline" + "/" + goalKey.AssignmentTypeId + "/" + goalKey.GoalObjectiveId + "/" + goalKey.GoalKeyId + "&empId=" + goalKey.EmployeeId + "&cycleId=" + goalKey.CycleId + "&year=" + objectiveDetails.Year);

                if (EmailId != null && template.Subject != "")
                {
                    MailRequest mailRequest = new MailRequest
                    {
                        MailTo = EmailId,
                        Subject = template.Subject,
                        Body = body
                    };
                    commonService.SendEmail(mailRequest, settings);
                }
            }
        }

        public async Task GroupTargetNotifications(string jwtToken, long loginUser,
            List<ContributorGoalKeyMapping> contribEmployeeId, List<GoalKey> contributorGoalKeyDetails,
            List<GoalKey> keyAllDetails, List<GoalObjective> objectives)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            Employees loginUserDetails = _employeeRepo.GetQueryable().FirstOrDefault(x => x.EmployeeId == loginUser);
            foreach (ContributorGoalKeyMapping item in contribEmployeeId)
            {
                GoalKey keyDetails = keyAllDetails.FirstOrDefault(x => x.GoalKeyId == item.GoalKeyId && (x.IsActive ?? true));
                GoalObjective objectiveDetails = objectives.FirstOrDefault(x => x.GoalObjectiveId == keyDetails.GoalObjectiveId && x.IsActive);
                GoalKey goalKey = contributorGoalKeyDetails.FirstOrDefault(x => x.GoalKeyId == item.ContributorGoalKeyId);
                Task<string> cycleDetails = GetCycleDetails(goalKey);
                NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
                {
                    By = loginUser,
                    To = item.ContributorEmployeeId,
                    Url = "KrAssignment/" + goalKey.AssignmentTypeId + "/" + item.ContributorGoalKeyId + "/" + goalKey.GoalObjectiveId + "/" + goalKey.KrStatusId + "/" + goalKey.CycleId,
                    NotificationText = Constants.KrAssignmentGroupTarget.Replace("<Owner>", loginUserDetails.FirstName + " " + loginUserDetails.LastName).Replace("<cycle>", Convert.ToString(cycleDetails.Result)).Replace("<target>", Convert.ToString(goalKey.TargetValue)).Replace("<KR>", goalKey.KeyDescription).Replace("<title>", objectiveDetails.ObjectiveName),
                    AppId = Constants.AppID,
                    NotificationType = (int)EnumNotificationType.KrAssignmentRequest1to1,
                    MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                    JwtToken = jwtToken,
                    Actionable = true,
                    NotificationOnId = item.ContributorGoalKeyId,
                    NotificationOnTypeId = 2,
                };
                commonService.Notifications(notificationsCommonRequest, settings);
            }

        }
        public async Task MetricValueChange(GoalKey goalKey, string jwtToken,
            long loginUser, string keyResult, long contriId)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            BlobVaultResponse keyVault = await keyVaultService.GetAzureBlobKeys();
            string blobCdnUrl = keyVault.BlobCdnCommonUrl ?? "";
            string loginUrl = settings?.FrontEndUrl + _servicesAggregateService.Configuration.GetSection("OkrFrontendURL:SecretLogin").Value;
            Employees allEmployee = _employeeRepo.GetQueryable().FirstOrDefault(x => x.EmployeeId == contriId);
            string emailId = allEmployee.EmailId;
            MailerTemplateRequest template = await commonService.GetMailerTemplate(TemplateCodes.MV.ToString(), jwtToken);
            string url = settings?.FrontEndUrl;
            string body = template.Body;
            CycleDetailRequest cycleDetail = await GetCycleDetailGoalKey(goalKey);
            NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
            {
                By = loginUser,
                To = contriId,
                Url = "",
                NotificationText = Constants.MetricValueChange.Replace("<KR>", keyResult)
                .Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + cycleDetail.Year),
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.ObjContributors,
                MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                JwtToken = jwtToken
            };
            commonService.Notifications(notificationsCommonRequest, settings);

            body = body.Replace("Source", allEmployee.FirstName).Replace("topBar", blobCdnUrl + Constants.TopBar)
                      .Replace("logo", blobCdnUrl + Constants.LogoImages).Replace("login", blobCdnUrl + Constants.LoginButtonImage).Replace("supportEmailId", Constants.SupportEmailId)
                      .Replace("tick", blobCdnUrl + Constants.TickImages).Replace("<URL>", url + "?redirectUrl=unlock-me" + "&empId=" + contriId).Replace("<Frontend>", loginUrl + Constants.ModifiedLogin)
                      .Replace("dhdhws", keyResult).Replace("goToGoals", blobCdnUrl + Constants.GoToGoalImage)
                     .Replace("assignment", blobCdnUrl + Constants.OkrAssignment).Replace("dot", blobCdnUrl + Constants.dotImage)
                      .Replace("year", Convert.ToString(DateTime.Now.Year)).Replace("privacy", url + Constants.Privacy).Replace("terming", url + Constants.Terms).Replace("footer", blobCdnUrl + Constants.FooterLogo)
                      .Replace("srcInstagram", blobCdnUrl + Constants.Instagram).Replace("srcLinkedin", blobCdnUrl + Constants.Linkedin).Replace("handshake", blobCdnUrl + Constants.Hand)
                        .Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + cycleDetail.Year)
                      .Replace("srcTwitter", blobCdnUrl + Constants.Twitter).Replace("srcFacebook", blobCdnUrl + Constants.Facebook).Replace("fb", settings.FacebookUrl).Replace("terp", settings.TwitterUrl).Replace("lk", settings.LinkedInUrl).Replace("ijk", settings.InstagramUrl);


            if (emailId != null && template.Subject != "")
            {
                MailRequest mailRequest = new MailRequest
                {
                    MailTo = emailId,
                    Subject = template.Subject,
                    Body = body
                };
                commonService.SendEmail(mailRequest, settings);
            }
        }
        public async Task MetricTypeChange(GoalKey goalKey, string jwtToken,
            UserIdentity identity, List<KrContributors> getAllLevelContributorsList)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            CycleDetailRequest cycleDetail = await GetCycleDetailGoalKey(goalKey);
            BlobVaultResponse keyVault = await keyVaultService.GetAzureBlobKeys();
            string blobCdnUrl = keyVault.BlobCdnCommonUrl ?? "";
            string loginUrl = settings?.FrontEndUrl + _servicesAggregateService.Configuration.GetSection("OkrFrontendURL:SecretLogin").Value;

            MailerTemplateRequest template = await commonService.GetMailerTemplate(TemplateCodes.MT.ToString(), jwtToken);
            string url = settings?.FrontEndUrl;

            List<long> contriEmpId = getAllLevelContributorsList.Select(x => x.EmployeeId).Distinct().ToList();
            List<Employees> allContributorDetails = _employeeRepo.GetQueryable().Where(x => contriEmpId.Contains(x.EmployeeId)).ToList();
            foreach (KrContributors item in getAllLevelContributorsList)
            {
                string body = template.Body;
                Employees contributorDetail = allContributorDetails.FirstOrDefault(x => x.EmployeeId == item.EmployeeId);
                string emailId = contributorDetail.EmailId;
                NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
                {
                    By = identity.EmployeeId,
                    To = item.EmployeeId,
                    Url = "",
                    NotificationText = Constants.MetricTypeChange.Replace("<KR>", item.KeyDescription)
                    .Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + cycleDetail.Year),
                    AppId = Constants.AppID,
                    NotificationType = (int)EnumNotificationType.ObjContributors,
                    MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                    JwtToken = jwtToken
                };
                commonService.Notifications(notificationsCommonRequest, settings);

                body = body.Replace("Source", contributorDetail.FirstName).Replace("topBar", blobCdnUrl + Constants.TopBar)
                             .Replace("logo", blobCdnUrl + Constants.LogoImages).Replace("login", blobCdnUrl + Constants.LoginButtonImage).Replace("supportEmailId", Constants.SupportEmailId)
                             .Replace("tick", blobCdnUrl + Constants.TickImages).Replace("<URL>", url + "?redirectUrl=unlock-me" + "&empId=" + contributorDetail.EmployeeId).Replace("<Frontend>", loginUrl + Constants.ModifiedLogin)
                             .Replace("dhdhws", item.KeyDescription).Replace("<Owners>s", identity.FirstName + "'s").Replace("goToGoals", blobCdnUrl + Constants.GoToGoalImage)
                                .Replace("dot", blobCdnUrl + Constants.dotImage)
                                  .Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + cycleDetail.Year)
                             .Replace("year", Convert.ToString(DateTime.Now.Year)).Replace("privacy", url + Constants.Privacy).Replace("terming", url + Constants.Terms).Replace("footer", blobCdnUrl + Constants.FooterLogo)
                             .Replace("srcInstagram", blobCdnUrl + Constants.Instagram).Replace("srcLinkedin", blobCdnUrl + Constants.Linkedin).Replace("handshake", blobCdnUrl + Constants.Hand)
                             .Replace("srcTwitter", blobCdnUrl + Constants.Twitter).Replace("srcFacebook", blobCdnUrl + Constants.Facebook).Replace("fb", settings.FacebookUrl).Replace("terp", settings.TwitterUrl).Replace("lk", settings.LinkedInUrl).Replace("ijk", settings.InstagramUrl);


                if (emailId != null && template.Subject != "")
                {
                    MailRequest mailRequest = new MailRequest
                    {
                        MailTo = emailId,
                        Subject = template.Subject,
                        Body = body
                    };
                    commonService.SendEmail(mailRequest, settings);
                }
            }
        }

        public async Task GroupTargetChange(UserIdentity userIdentity, List<KrContributors> getAllLevelContributorsList, string jwtToken, GoalKey goalKey, MyGoalsDetails request)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            CycleDetailRequest cycleDetail = await GetCycleDetailGoalKey(goalKey);
            List<long> removedEmployeeId = request.Contributors.Select(x => x.EmployeeId).ToList();
            List<KrContributors> newList = getAllLevelContributorsList.Where(x => !(removedEmployeeId.Contains(x.EmployeeId))).ToList();
            List<long> objectiveId = newList.Select(x => x.GoalObjectiveId).ToList();
            IEnumerable<long> parentImportedId = newList.Select(x => x.ImportedId);
            List<GoalKey> parentDetails = goalKeyRepo.GetQueryable().Where(x => parentImportedId.Contains(x.GoalKeyId)).ToList();
            List<long?> parentEmployeeId = parentDetails.Select(x => x.EmployeeId).ToList();
            List<Employees> parentNameDetails = _employeeRepo.GetQueryable().Where(x => parentEmployeeId.Contains(x.EmployeeId)).ToList();
            List<GoalObjective> objectiveDetails = goalObjectiveRepo.GetQueryable().Where(x => objectiveId.Contains(x.GoalObjectiveId)).ToList();
            foreach (KrContributors item in newList)
            {
                GoalKey parent = parentDetails.FirstOrDefault(x => x.GoalKeyId == item.ImportedId);
                Employees employeeDetails = parentNameDetails.FirstOrDefault(x => x.EmployeeId == parent.EmployeeId);
                GoalObjective objective = objectiveDetails.FirstOrDefault(x => x.GoalObjectiveId == item.GoalObjectiveId);
                NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
                {
                    By = userIdentity.EmployeeId,
                    To = item.EmployeeId,
                    Url = "",
                    NotificationText = Constants.GroupTargetChanged.Replace("<KR>", item.KeyDescription.Trim()).Replace("title", objective.ObjectiveName.Trim())
                    .Replace("<cycle>", cycleDetail.Cycle + " " + "cycle" + " " + cycleDetail.SymbolName + " " + cycleDetail.Year).Replace("name", employeeDetails.FirstName + " " + employeeDetails.LastName),
                    AppId = Constants.AppID,
                    NotificationType = (int)EnumNotificationType.GroupTargetChanged,
                    MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                    JwtToken = jwtToken
                };
                commonService.Notifications(notificationsCommonRequest, settings);

            }

        }

        public async Task WeightChange(List<GoalKey> goalKeys, UserIdentity loginUser, List<GoalObjective> objective, string jwtToken)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            List<TeamCycleDetails> TeamCycleDetails = await _teamCycleDetailsRepo.GetQueryable().Where(x => goalKeys.Select(y => (long)y.CycleId).Contains(x.TeamCycleDetailId)).ToListAsync();
            List<CycleSymbols> cycleSymbols = await _cycleSymbolsRepo.GetQueryable().Where(x => TeamCycleDetails.Select(x => x.CycleSymbolId).Contains(x.CycleSymbolId)).ToListAsync();
            List<GoalKey> keyDetails = goalKeys.Where(x => x.KrStatusId == (int)KrStatus.Accepted && x.EmployeeId != loginUser.EmployeeId).ToList();
            foreach (GoalKey item in keyDetails)
            {
                GoalObjective goalObjective = objective.FirstOrDefault(x => x.GoalObjectiveId == item.GoalObjectiveId);
                string cycleDetails = await GetDueCycle(TeamCycleDetails, cycleSymbols, goalObjective);
                NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
                {
                    By = loginUser.EmployeeId,
                    To = (long)item.EmployeeId,
                    Url = "WeightChange/" + goalObjective.GoalObjectiveId + "/" + item.GoalKeyId + "/" + item.CycleId,
                    NotificationText = Constants.WeightChange.Replace("Owner", loginUser.FirstName + " " + loginUser.LastName)
                    .Replace("KR", item.KeyDescription).Replace("abc", goalObjective.ObjectiveName).Replace("year", cycleDetails),
                    AppId = Constants.AppID,
                    NotificationType = (int)EnumNotificationType.ObjContributors,
                    MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                    JwtToken = jwtToken
                };
                commonService.Notifications(notificationsCommonRequest, settings);
            }
        }

        private async Task<string> GetDueCycle(List<TeamCycleDetails> cycleDetails, List<CycleSymbols> cycleSymbols, GoalObjective obj)
        {
            TeamCycleDetails details = cycleDetails.FirstOrDefault(x => x.TeamCycleDetailId == obj.ObjectiveCycleId);
            string symbols = cycleSymbols.FirstOrDefault(x => x.CycleSymbolId == details.CycleSymbolId).SymbolName;
            return symbols + ", " + obj.Year;
        }
        public async Task<CycleDetailRequest> GetCycleDetailGoalObject(GoalObjective goalObject)
        {
            CycleDetailRequest cycleDetailRequest = new CycleDetailRequest();
            if (goalObject != null)
            {
                string cycle = (goalObject.StartDate.Date <= DateTime.UtcNow.Date && goalObject.EndDate.Date >= DateTime.UtcNow.Date) ? Constants.CurrentCycle : Constants.FutureCycle;
                TeamCycleDetails cycleDetails = await _teamCycleDetailsRepo.FirstOrDefaultAsync(x =>
                        x.TeamCycleDetailId == goalObject.ObjectiveCycleId);
                CycleSymbols cycleSymbols = await _cycleSymbolsRepo.FirstOrDefaultAsync(x => x.CycleId == cycleDetails.CycleId && x.CycleSymbolId == cycleDetails.CycleSymbolId);
                cycleDetailRequest.SymbolName = cycleSymbols.SymbolName;
                cycleDetailRequest.Year = cycleDetails.CycleYear.HasValue ? cycleDetails.CycleYear.Value : 0;
                cycleDetailRequest.Cycle = cycle;

            }

            return cycleDetailRequest;
        }
        public async Task<CycleDetailRequest> GetCycleDetailGoalKey(GoalKey goalKey)
        {
            CycleDetailRequest cycleDetailRequest = new CycleDetailRequest();
            if (goalKey != null)
            {
                string cycle = (goalKey.StartDate.HasValue && goalKey.StartDate.Value <= DateTime.UtcNow.Date && goalKey.DueDate.Date >= DateTime.UtcNow.Date) ? Constants.CurrentCycle : Constants.FutureCycle;
                TeamCycleDetails cycleDetails = await _teamCycleDetailsRepo.FirstOrDefaultAsync(x =>
                        x.TeamCycleDetailId == goalKey.CycleId);
                CycleSymbols cycleSymbols = await _cycleSymbolsRepo.FirstOrDefaultAsync(x => x.CycleId == cycleDetails.CycleId && x.CycleSymbolId == cycleDetails.CycleSymbolId);
                cycleDetailRequest.SymbolName = cycleSymbols.SymbolName;
                cycleDetailRequest.Year = cycleDetails.CycleYear.HasValue ? cycleDetails.CycleYear.Value : 0;
                cycleDetailRequest.Cycle = cycle;
            }
            return cycleDetailRequest;
        }

        public async Task RecognitionNotification(long employeeId, long goalKeyId, UserIdentity identity, string jwtToken, long sourceId)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            long keySourceId = sourceId != 0 ? sourceId : goalKeyId;
            GoalKey goalKey = goalKeyRepo.GetQueryable().FirstOrDefault(x => x.IsActive == true && x.EmployeeId == employeeId && (x.GoalKeyId == keySourceId || x.Source == keySourceId));

            if (goalKey != null)
            {
                string notificationsURL = "KRAcceptDecline/" + goalKey.AssignmentTypeId + "/" + goalKey.GoalObjectiveId + "/" + goalKey.GoalKeyId + "/" + goalKey.CycleId;
                NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
                {
                    By = identity.EmployeeId,
                    To = Convert.ToInt64(employeeId),
                    Url = notificationsURL,
                    NotificationText = Constants.RecognitionNotification.Replace("<Username>", identity.FirstName).Replace("<title>", goalKey.KeyDescription),
                    AppId = Constants.AppID,
                    NotificationType = (int)EnumNotificationType.Recognition,
                    MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                    JwtToken = jwtToken,
                    NotificationOnTypeId = 2,
                    NotificationOnId = goalKey.GoalKeyId
                };
                commonService.Notifications(notificationsCommonRequest, settings);
            }
        }

        public async Task ContributorReducedTarget(GoalKey goalKey, GoalObjective goalObjective, UserIdentity userIdentity, GoalKey parentGoalkey, string jwtToken)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
            {
                By = userIdentity.EmployeeId,
                To = Convert.ToInt64(parentGoalkey.EmployeeId),
                Url = "KRAcceptDecline/" + parentGoalkey.AssignmentTypeId + "/" + parentGoalkey.GoalObjectiveId + "/" + parentGoalkey.GoalKeyId + "/" + parentGoalkey.CycleId,
                NotificationText = Constants.ContributorReducedTarget.Replace("<name>", userIdentity.FirstName + " " + userIdentity.LastName).Replace("KR", goalKey.KeyDescription).Replace("abc", goalObjective.ObjectiveName),
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.ContributorReduceTarget,
                MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                JwtToken = jwtToken,
                NotificationOnTypeId = 2,
                NotificationOnId = goalKey.GoalKeyId
            };
            commonService.Notifications(notificationsCommonRequest, settings);
        }

        public async Task ContributorAssignedDeleted(GoalKey goalKey, GoalObjective goalObjective, UserIdentity userIdentity, GoalKey parentGoalkey, string jwtToken)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            string msg = goalKey.IsGroupTarget ? Constants.ContributorAssignedGroupTargetDeleted : Constants.ContributorAssignedDeleted;
            if (parentGoalkey.EmployeeId != userIdentity.EmployeeId)
            {
                NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
                {
                    By = userIdentity.EmployeeId,
                    To = Convert.ToInt64(parentGoalkey.EmployeeId),
                    Url = "KRAcceptDecline/" + parentGoalkey.AssignmentTypeId + "/" + parentGoalkey.GoalObjectiveId + "/" + parentGoalkey.GoalKeyId + "/" + parentGoalkey.CycleId,
                    NotificationText = msg.Replace("<name>", userIdentity.FirstName + " " + userIdentity.LastName).Replace("KR", goalKey.KeyDescription).Replace("abc", goalObjective.ObjectiveName),
                    AppId = Constants.AppID,
                    NotificationType = (int)EnumNotificationType.ContributorAssignedDeleted,
                    MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                    JwtToken = jwtToken,
                    NotificationOnTypeId = 2,
                    NotificationOnId = goalKey.GoalKeyId
                };
                commonService.Notifications(notificationsCommonRequest, settings);
            }

        }

        public async Task DeleteContributorsOnDeletingKr(List<long> empIds, UserIdentity userIdentity, GoalKey goalKey, GoalObjective goalObjective, string jwtToken)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
            {
                By = userIdentity.EmployeeId,
                NotificationToList = empIds,
                Url = "",
                NotificationText = Constants.DeleteContributorsOnKrDelete.Replace("Owner", userIdentity.FirstName + " " + userIdentity.LastName).Replace("<KR>", goalKey.KeyDescription).Replace("title", goalObjective.ObjectiveName),
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.ContributorAssignedDeleted,
                MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                JwtToken = jwtToken,
            };
            commonService.Notifications(notificationsCommonRequest, settings);
        }

        public async Task SoNotificationsToOwner(long soDetailsId, string soName, long timeFrameId, long loginUserId, string jwtToken, SoSettings soSettings, List<SoGoalMappingRequest> soGoalMappingRequest)
        {
            List<long> employeeIds = soGoalMappingRequest.Where(x => x.EmployeeId != loginUserId && x.IsNewlyAdded).Select(x => x.EmployeeId).Distinct().ToList();
            List<long> soUserSettings = await _soUserSettingsRepo.GetQueryable().Where(x => x.IsActive && x.SettingType == (int)SoUserSettingType.SoVisibilityType).Select(x => x.EmployeeId).ToListAsync();
            if (soSettings.SoVisibilityTypeId == (int)EnumSoVisibilityType.SpecificUsers && soUserSettings.Count > 0)
            {
                List<long> userTosend = employeeIds.Intersect(soUserSettings).ToList();
                await SendSoNotifications(soDetailsId, soName, timeFrameId, loginUserId, userTosend, jwtToken).ConfigureAwait(false);
            }
            else if (soSettings.SoVisibilityTypeId == (int)EnumSoVisibilityType.AllUsers)
            {
                await SendSoNotifications(soDetailsId, soName, timeFrameId, loginUserId, employeeIds, jwtToken).ConfigureAwait(false);
            }

        }
        private async Task SendSoNotifications(long soDetailsId, string soName, long timeFrameId, long loginUserId, List<long> empIds, string jwtToken)
        {
            ServiceSettingUrlResponse settings = await keyVaultService.GetSettingsAndUrls();
            NotificationsCommonRequest notificationsCommonRequest = new NotificationsCommonRequest
            {
                By = loginUserId,
                Url = "StrategicObjective/" + soDetailsId + "/" + timeFrameId,
                NotificationText = Constants.SoOwnerNotifications.Replace("title", soName),
                AppId = Constants.AppID,
                NotificationType = (int)EnumNotificationType.ContributorAssignedDeleted,
                MessageType = (int)MessageTypeForNotifications.NotificationsMessages,
                JwtToken = jwtToken,
                NotificationOnTypeId = 1,
                NotificationOnId = soDetailsId,
                NotificationToList = empIds
            };
            commonService.Notifications(notificationsCommonRequest, settings);

        }

        private async Task<string> GetCycleDetails(GoalKey goalKey)
        {
            string cycle = string.Empty;
            TeamCycleDetails cycleDetails = await _teamCycleDetailsRepo.FirstOrDefaultAsync(x =>
                    x.TeamCycleDetailId == goalKey.CycleId);
            CycleSymbols cycleSymbols = await _cycleSymbolsRepo.FirstOrDefaultAsync(x => x.CycleId == cycleDetails.CycleId && x.CycleSymbolId == cycleDetails.CycleSymbolId);
            if (cycleDetails.CycleStartDate.Date <= DateTime.UtcNow.Date && cycleDetails.CycleEndDate.Date >= DateTime.UtcNow.Date)
            {
                cycle = Constants.CurrentCycle;
            }
            else if (cycleDetails.CycleEndDate.Date > DateTime.UtcNow.Date)
            {
                cycle = Constants.FutureCycle;
            }
            return cycle + " " + "cycle" + " " + cycleSymbols.SymbolName + " " + cycleDetails.CycleYear;
        }

        private async Task<string> GetCycleDetails1(GoalObjective goalKey)
        {
            string cycle = string.Empty;
            TeamCycleDetails cycleDetails = await _teamCycleDetailsRepo.FirstOrDefaultAsync(x =>
                    x.TeamCycleDetailId == goalKey.ObjectiveCycleId);
            CycleSymbols cycleSymbols = await _cycleSymbolsRepo.FirstOrDefaultAsync(x => x.CycleId == cycleDetails.CycleId && x.CycleSymbolId == cycleDetails.CycleSymbolId);
            if (cycleDetails.CycleStartDate.Date <= DateTime.UtcNow.Date && cycleDetails.CycleEndDate.Date >= DateTime.UtcNow.Date)
            {
                cycle = Constants.CurrentCycle;
            }
            else if (cycleDetails.CycleEndDate.Date > DateTime.UtcNow.Date)
            {
                cycle = Constants.FutureCycle;
            }
            return cycle + " " + "cycle" + " " + cycleSymbols.SymbolName + " " + cycleDetails.CycleYear;
        }
    }
}
