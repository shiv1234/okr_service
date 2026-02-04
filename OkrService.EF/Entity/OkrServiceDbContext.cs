using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OKRService.Common;

namespace OKRService.EF
{
    public partial class OkrServiceDbContext : DbContext
    {
        private readonly HttpContext _httpContext;
        public IConfiguration Configuration;
        private readonly ILogger<OkrServiceDbContext> _logger;
        public OkrServiceDbContext()
        {
        }

        public OkrServiceDbContext(DbContextOptions<OkrServiceDbContext> options, IConfiguration configuration, ILoggerFactory loggerFactory, IHttpContextAccessor httpContextAccessor = null)
            : base(options)
        {
            _httpContext = httpContextAccessor?.HttpContext;
            Configuration = configuration;
            _logger = loggerFactory.CreateLogger<OkrServiceDbContext>();
        }

        public virtual DbSet<ApplicationMaster> ApplicationMaster { get; set; }
        public virtual DbSet<AssignmentTypeMaster> AssignmentTypeMaster { get; set; }
        public virtual DbSet<BlockedDomain> BlockedDomain { get; set; }
        public virtual DbSet<CheckInDetails> CheckInDetails { get; set; }
        public virtual DbSet<CheckInPoints> CheckInPoints { get; set; }
        public virtual DbSet<ColorCodes> ColorCodes { get; set; }
        public virtual DbSet<Comment> Comment { get; set; }
        public virtual DbSet<ConfidenceAudit> ConfidenceAudit { get; set; }
        public virtual DbSet<ConfidenceMaster> ConfidenceMaster { get; set; }
        public virtual DbSet<Constant> Constant { get; set; }
        public virtual DbSet<ConversationEmployeeTags> ConversationEmployeeTags { get; set; }
        public virtual DbSet<ConversationFiles> ConversationFiles { get; set; }
        public virtual DbSet<ConversationLogs> ConversationLogs { get; set; }
        public virtual DbSet<ConversationReaction> ConversationReaction { get; set; }
        public virtual DbSet<Conversations> Conversations { get; set; }
        public virtual DbSet<CriteriaFeedbackMapping> CriteriaFeedbackMapping { get; set; }
        public virtual DbSet<CriteriaMaster> CriteriaMaster { get; set; }
        public virtual DbSet<CriteriaTypeMaster> CriteriaTypeMaster { get; set; }
        public virtual DbSet<CycleSymbols> CycleSymbols { get; set; }
        public virtual DbSet<Cycles> Cycles { get; set; }
        public virtual DbSet<DirectReporteesFilter> DirectReporteesFilter { get; set; }
        public virtual DbSet<Emails> Emails { get; set; }
        public virtual DbSet<EmployeeContactDetail> EmployeeContactDetail { get; set; }
        public virtual DbSet<EmployeeEngagement> EmployeeEngagement { get; set; }
        public virtual DbSet<EmployeeOkrProgress> EmployeeOkrProgress { get; set; }
        public virtual DbSet<EmployeePermissionMappings> EmployeePermissionMappings { get; set; }
        public virtual DbSet<EmployeeProgressNature> EmployeeProgressNature { get; set; }
        public virtual DbSet<EmployeeRoleMappings> EmployeeRoleMappings { get; set; }
        public virtual DbSet<EmployeeTeamMappings> EmployeeTeamMappings { get; set; }
        public virtual DbSet<Employees> Employees { get; set; }
        public virtual DbSet<EngagementType> EngagementType { get; set; }
        public virtual DbSet<ErrorLog> ErrorLog { get; set; }
        public virtual DbSet<FeedbackDetail> FeedbackDetail { get; set; }
        public virtual DbSet<FeedbackOnTypeMaster> FeedbackOnTypeMaster { get; set; }
        public virtual DbSet<FeedbackRequest> FeedbackRequest { get; set; }
        public virtual DbSet<GoalKey> GoalKey { get; set; }
        public virtual DbSet<GoalKeyAudit> GoalKeyAudit { get; set; }
        public virtual DbSet<GoalKeyHistory> GoalKeyHistory { get; set; }
        public virtual DbSet<GoalObjective> GoalObjective { get; set; }
        public virtual DbSet<GoalSequence> GoalSequence { get; set; }
        public virtual DbSet<GoalStatusMaster> GoalStatusMaster { get; set; }
        public virtual DbSet<GoalTypeMaster> GoalTypeMaster { get; set; }
        public virtual DbSet<GuidedTour> GuidedTour { get; set; }
        public virtual DbSet<GuidedTourControl> GuidedTourControl { get; set; }
        public virtual DbSet<ImpersonationActivities> ImpersonationActivities { get; set; }
        public virtual DbSet<ImpersonationLog> ImpersonationLog { get; set; }
        public virtual DbSet<JobsAudit> JobsAudit { get; set; }
        public virtual DbSet<KrStatusMaster> KrStatusMaster { get; set; }
        public virtual DbSet<Mail> Mail { get; set; }
        public virtual DbSet<MailAddressType> MailAddressType { get; set; }
        public virtual DbSet<MailSentLog> MailSentLog { get; set; }
        public virtual DbSet<MailSetupConfig> MailSetupConfig { get; set; }
        public virtual DbSet<MailerTemplate> MailerTemplate { get; set; }
        public virtual DbSet<MessageMaster> MessageMaster { get; set; }
        public virtual DbSet<MessageType> MessageType { get; set; }
        public virtual DbSet<MetricDataMaster> MetricDataMaster { get; set; }
        public virtual DbSet<MetricMaster> MetricMaster { get; set; }
        public virtual DbSet<Modules> Modules { get; set; }
        public virtual DbSet<NoteEmployeeTags> NoteEmployeeTags { get; set; }
        public virtual DbSet<NoteFiles> NoteFiles { get; set; }
        public virtual DbSet<Notes> Notes { get; set; }
        public virtual DbSet<NotificationType> NotificationType { get; set; }
        public virtual DbSet<NotificationsDetails> NotificationsDetails { get; set; }
        public virtual DbSet<OkrAutoSubmitLog> OkrAutoSubmitLog { get; set; }
        public virtual DbSet<OkrNatureMaster> OkrNatureMaster { get; set; }
        public virtual DbSet<OkrTypeFilter> OkrTypeFilter { get; set; }
        public virtual DbSet<OkrstatusMaster> OkrstatusMaster { get; set; }
        public virtual DbSet<OnBoardingControl> OnBoardingControl { get; set; }
        public virtual DbSet<OnBoardingScreen> OnBoardingScreen { get; set; }
        public virtual DbSet<OneToOneDetail> OneToOneDetail { get; set; }
        public virtual DbSet<Permissions> Permissions { get; set; }
        public virtual DbSet<ProgressAudit> ProgressAudit { get; set; }
        public virtual DbSet<RaisedTypeMaster> RaisedTypeMaster { get; set; }
        public virtual DbSet<RequestMaster> RequestMaster { get; set; }
        public virtual DbSet<RolePermissionMappings> RolePermissionMappings { get; set; }
        public virtual DbSet<Roles> Roles { get; set; }
        public virtual DbSet<StatusMaster> StatusMaster { get; set; }
        public virtual DbSet<TaskDetail> TaskDetail { get; set; }
        public virtual DbSet<TeamCycleDetails> TeamCycleDetails { get; set; }
        public virtual DbSet<TeamCycles> TeamCycles { get; set; }
        public virtual DbSet<TeamProgress> TeamProgress { get; set; }
        public virtual DbSet<TeamProgressNature> TeamProgressNature { get; set; }
        public virtual DbSet<TeamSequence> TeamSequence { get; set; }
        public virtual DbSet<TeamSettings> TeamSettings { get; set; }
        public virtual DbSet<Teams> Teams { get; set; }
        public virtual DbSet<TypeOfGoalCreation> TypeOfGoalCreation { get; set; }
        public virtual DbSet<UnLockLog> UnLockLog { get; set; }
        public virtual DbSet<UnlockSupportTeam> UnlockSupportTeam { get; set; }
        public virtual DbSet<UserToken> UserToken { get; set; }
        public virtual DbSet<WeightMaster> WeightMaster { get; set; }
        public virtual DbSet<ImportLibraryKr> ImportLibraryKr { get; set; }
        public virtual DbSet<ImportLibraryOkr> ImportLibraryOkr { get; set; }
        public virtual DbSet<ImportLibraryCategory> ImportLibraryCategory { get; set; }
        public virtual DbSet<ImportLibrarySubCategory> ImportLibrarySubCategory { get; set; }
        public virtual DbSet<RecognitionAudit> RecognitionAudit { get; set; }
        public virtual DbSet<SoSettings> SoSettings { get; set; }
        public virtual DbSet<SoDetails> SoDetails { get; set; }
        public virtual DbSet<SoGoalMapping> SoGoalMapping { get; set; }
        public virtual DbSet<SoPerspectiveMapping> SoPerspectiveMapping { get; set; }
        public virtual DbSet<RecentSearchDetails> RecentSearchDetails { get; set; }
        public virtual DbSet<PerspectiveTag> PerspectiveTag { get; set; }
        public virtual DbSet<SoUserSettings> SoUserSettings { get; set; }
        public virtual DbSet<SoTimeframe> SoTimeframe { get; set; }
        public virtual DbSet<RecommendationObjectives> RecommendationObjectives { get; set; }
        public virtual DbSet<GptSearchAudit> GptSearchAudit { get; set; }
        public virtual DbSet<GptLibrary> GptLibrary { get; set; }
        public virtual DbSet<RecommendationKeyResult> RecommendationKeyResult { get; set; }
        public virtual DbSet<GptSearchKRAudit> GptSearchKRAudit { get; set; }
        public virtual DbSet<PrefixLibrary> PrefixLibrary { get; set; }
        public virtual DbSet<DefaultGoalObjective> DefaultGoalObjective { get; set; }
        public virtual DbSet<DefaultGoalObjectiveAssignMapping> DefaultGoalObjectiveAssignMapping { get; set; }
        public virtual DbSet<DefaultGoalKey> DefaultGoalKey { get; set; }
        public virtual DbSet<DefaultGoalKeyAssignMapping> DefaultGoalKeyAssignMapping { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                _logger.LogError("IsConfigured False");
                bool hasTenant = _httpContext.Request.Headers.TryGetValue("TenantId", out Microsoft.Extensions.Primitives.StringValues tenantId);
                if (!hasTenant && _httpContext.Request.Host.Value.Contains("localhost"))
                    tenantId = Configuration.GetValue<string>("TenantId");

                if (hasTenant)
                    tenantId = Encryption.DecryptRijndael(tenantId, Constants.EncryptionPrivateKey);

                string defaultDbName = Configuration.GetValue<string>("ConnectionStrings:DBName");
                string connectionString = Configuration.GetValue<string>("ConnectionStrings:ConnectionString");
                foreach (string splitItem in connectionString.Split(";"))
                {
                    if (splitItem.Contains(defaultDbName))
                    {
                        int startIndex = splitItem.IndexOf(defaultDbName);
                        string replaceddefaultDbName = splitItem.Substring(startIndex);
                        string dbName = defaultDbName + "_" + tenantId;
                        connectionString = connectionString.Replace(replaceddefaultDbName, dbName);

                        break;
                    }
                }
                _logger.LogError("Connection String - " + connectionString);
                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GoalKey>().ToTable(x => x.HasTrigger("trg_GoalKeyAudit"));
            modelBuilder.Entity<AssignmentTypeMaster>(entity =>
            {
                entity.HasKey(e => e.AssignmentTypeId)
                    .HasName("PK__Assignme__F6D4789997CBD66B");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<BlockedDomain>(entity =>
            {
                entity.Property(e => e.DomainName).IsUnicode(false);
            });

            modelBuilder.Entity<CheckInDetails>(entity =>
            {
                entity.Property(e => e.CheckInDate).HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<ColorCodes>(entity =>
            {
                entity.HasKey(e => e.ColorCodeId)
                    .HasName("PK__ColorCod__5427FB29DC2BC1F4");

                entity.Property(e => e.BackGroundColorCode).IsUnicode(false);

                entity.Property(e => e.ColorCode).IsUnicode(false);
            });

            modelBuilder.Entity<Comment>(entity =>
            {
                entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.HasOne(d => d.FeedbackDetail)
                    .WithMany(p => p.Comment)
                    .HasForeignKey(d => d.FeedbackDetailId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__Comment__Feedbac__13F1F5EB");
            });

            modelBuilder.Entity<ConfidenceAudit>(entity =>
            {
                entity.Property(e => e.UpdatedOn).HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<ConfidenceMaster>(entity =>
            {
                entity.HasKey(e => e.ConfidenceId)
                    .HasName("PK__Confiden__7E5E8BFA3BB16A31");
            });

            modelBuilder.Entity<Constant>(entity =>
            {
                entity.Property(e => e.CreatedBy).HasDefaultValueSql("((1))");

                entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<ConversationEmployeeTags>(entity =>
            {
                entity.HasKey(e => e.ConversationEmployeeTagId)
                    .HasName("PK__Conversa__6A8DC7F1F093C7D6");
            });

            modelBuilder.Entity<ConversationFiles>(entity =>
            {
                entity.HasKey(e => e.ConversationFileId)
                    .HasName("PK__Conversa__54797A7519344A6D");

                entity.Property(e => e.FileName).IsUnicode(false);
            });

            modelBuilder.Entity<ConversationLogs>(entity =>
            {
                entity.HasKey(e => e.ConversationLogId)
                    .HasName("PK__Conversa__3E5E32D449F3A654");
            });

            modelBuilder.Entity<Conversations>(entity =>
            {
                entity.HasKey(e => e.ConversationId)
                    .HasName("PK__Conversa__C050D87771C6B983");
            });

            modelBuilder.Entity<CriteriaFeedbackMapping>(entity =>
            {
                entity.HasOne(d => d.CriteriaMaster)
                    .WithMany(p => p.CriteriaFeedbackMapping)
                    .HasForeignKey(d => d.CriteriaMasterId)
                    .HasConstraintName("FK__CriteriaF__Crite__14E61A24");

                entity.HasOne(d => d.FeedbackDetail)
                    .WithMany(p => p.CriteriaFeedbackMapping)
                    .HasForeignKey(d => d.FeedbackDetailId)
                    .HasConstraintName("FK__CriteriaF__Feedb__15DA3E5D");
            });

            modelBuilder.Entity<CriteriaMaster>(entity =>
            {
                entity.HasOne(d => d.CriteriaType)
                    .WithMany(p => p.CriteriaMaster)
                    .HasForeignKey(d => d.CriteriaTypeId)
                    .HasConstraintName("FK__CriteriaM__Crite__16CE6296");
            });

            modelBuilder.Entity<CriteriaTypeMaster>(entity =>
            {
                entity.HasKey(e => e.CriteriaTypeId)
                    .HasName("PK__Criteria__824897A0AF113C51");
            });

            modelBuilder.Entity<CycleSymbols>(entity =>
            {
                entity.HasKey(e => e.CycleSymbolId)
                    .HasName("PK__CycleSym__4B7AFF93D2F7B9AC");

                entity.Property(e => e.Description).IsUnicode(false);

                entity.Property(e => e.SymbolName).IsUnicode(false);
            });

            modelBuilder.Entity<Cycles>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.CycleName).IsUnicode(false);
            });

            modelBuilder.Entity<DirectReporteesFilter>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.Code).IsUnicode(false);

                entity.Property(e => e.Color).IsUnicode(false);

                entity.Property(e => e.Id).ValueGeneratedOnAdd();

                entity.Property(e => e.StatusName).IsUnicode(false);
            });

            modelBuilder.Entity<Emails>(entity =>
            {
                entity.Property(e => e.EmailAddress).IsUnicode(false);
            });

            modelBuilder.Entity<EmployeeContactDetail>(entity =>
            {
                entity.HasOne(d => d.Employee)
                    .WithMany(p => p.EmployeeContactDetail)
                    .HasForeignKey(d => d.EmployeeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EmployeeContactDetail_Employees");
            });

            modelBuilder.Entity<EmployeePermissionMappings>(entity =>
            {
                entity.HasKey(e => e.EmployeePermissionMappingId)
                    .HasName("PK__Employee__C65FE14BB5425F5B");
            });

            modelBuilder.Entity<EmployeeRoleMappings>(entity =>
            {
                entity.HasKey(e => e.EmployeeRoleMappingId)
                    .HasName("PK__Employee__0716F5F2EADBA239");
            });

            modelBuilder.Entity<EmployeeTeamMappings>(entity =>
            {
                entity.HasKey(e => e.EmployeeTeamMappingId)
                    .HasName("PK__Employee__A4052D585508CBAA");
            });

            modelBuilder.Entity<Employees>(entity =>
            {
                entity.HasKey(e => e.EmployeeId)
                    .HasName("PK__Employee__7AD04F11A574EEC6");

                entity.HasIndex(e => e.EmailId)
                    .HasName("myindex")
                    .IsUnique();

                entity.HasIndex(e => new { e.IsActive, e.ReportingTo })
                    .HasName("NCI_Employees_IsActive_ReportingTo");

                entity.Property(e => e.EmailId).IsUnicode(false);

                entity.Property(e => e.EmployeeCode).IsUnicode(false);

                entity.Property(e => e.FirstName).IsUnicode(false);

                entity.Property(e => e.LastName).IsUnicode(false);
            });

            modelBuilder.Entity<ErrorLog>(entity =>
            {
                entity.HasKey(e => e.LogId)
                    .HasName("PK__ErrorLog__5E5486484DEF0F6D");
            });
            modelBuilder.Entity<FeedbackDetail>(entity =>
            {
                entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CriteriaTypeId).HasDefaultValueSql("((0))");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.IsOneToOneRequested).HasDefaultValueSql("((1))");

                entity.HasOne(d => d.FeedbackOnType)
                    .WithMany(p => p.FeedbackDetail)
                    .HasForeignKey(d => d.FeedbackOnTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__FeedbackD__Feedb__18B6AB08");

                entity.HasOne(d => d.FeedbackRequest)
                    .WithMany(p => p.FeedbackDetail)
                    .HasForeignKey(d => d.FeedbackRequestId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__FeedbackD__Feedb__17C286CF");
            });

            modelBuilder.Entity<FeedbackOnTypeMaster>(entity =>
            {
                entity.HasKey(e => e.FeedbackOnTypeId)
                    .HasName("PK__Feedback__84E6FCBA32627A76");

                entity.Property(e => e.FeedbackOnTypeId).ValueGeneratedNever();

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.Name).IsUnicode(false);
            });

            modelBuilder.Entity<FeedbackRequest>(entity =>
            {
                entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.HasOne(d => d.FeedbackOnType)
                    .WithMany(p => p.FeedbackRequest)
                    .HasForeignKey(d => d.FeedbackOnTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__FeedbackR__Feedb__19AACF41");

                entity.HasOne(d => d.RaisedType)
                    .WithMany(p => p.FeedbackRequest)
                    .HasForeignKey(d => d.RaisedTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__FeedbackR__Raise__1A9EF37A");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.FeedbackRequest)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__FeedbackR__Statu__1B9317B3");
            });

            modelBuilder.Entity<GoalKey>(entity =>
            {
                entity.HasIndex(e => new { e.EmployeeId, e.CycleId })
                    .HasName("NCI_GoalKey_EmployeeId_CycleId");

                entity.HasIndex(e => new { e.KrStatusId, e.GoalObjectiveId, e.IsActive })
                    .HasName("NCI_GoalKey_KrStatusId_GoalObjectiveId_IsActive");

                entity.HasIndex(e => new { e.GoalObjectiveId, e.Score, e.CycleId, e.IsActive, e.EmployeeId, e.GoalStatusId, e.KrStatusId, e.ImportedId, e.ImportedType, e.TeamId })
                    .HasName("NCI_GoalKey_CycleId_IsActive_EmployeeId_GoalStatusId_KrStatusId_ImportedId_ImportedType_TeamId");

                entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.CurrencyCode).IsUnicode(false);

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.Owner).HasDefaultValueSql("((0))");

                entity.Property(e => e.TeamId).HasDefaultValueSql("((0))");

                entity.Property(e => e.WeightId).HasDefaultValueSql("((1))");


            });

            modelBuilder.Entity<GoalKeyAudit>(entity =>
            {
                entity.HasIndex(e => new { e.UpdatedGoalKeyId, e.UpdatedColumn })
                    .HasName("NCI_GoalKeyAudit_UpdatedGoalKeyId_UpdatedColumn");
            });

            modelBuilder.Entity<GoalKeyHistory>(entity =>
            {
                entity.HasIndex(e => new { e.Score, e.GoalKeyId, e.CreatedBy, e.CreatedOn })
                    .HasName("NCI_GoalKeyHistory_GoalKeyId_CreatedBy_CreatedOn");

                entity.Property(e => e.Progress).HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<GoalObjective>(entity =>
            {
                entity.HasIndex(e => new { e.EmployeeId, e.ObjectiveCycleId })
                    .HasName("NCI_GoalObjective_EmployeeId_ObjectiveCycleId");

                entity.HasIndex(e => new { e.ImportedId, e.IsActive, e.LinkedObjectiveId, e.GoalStatusId, e.GoalTypeId, e.EmployeeId, e.Owner, e.TeamId })
                    .HasName("NCI_GoalObjective_ImportedId_IsActive_LinkedObjectiveId_GoalStatusId_GoalTypeId_EmployeeId_Owner_TeamId");

                entity.HasIndex(e => new { e.CreatedOn, e.EmployeeId, e.EndDate, e.GoalNatureId, e.GoalTypeId, e.ImportedId, e.ImportedType, e.IsCoachCreation, e.LinkedObjectiveId, e.Owner, e.Progress, e.Score, e.Source, e.StartDate, e.TeamId, e.UpdatedOn, e.Year, e.GoalStatusId, e.IsActive, e.ObjectiveCycleId })
                    .HasName("NCI_GoalObjective_GoalStatusId_IsActive_ObjectiveCycleId");

                entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.LinkedObjectiveId).HasDefaultValueSql("((0))");

                entity.Property(e => e.Owner).HasDefaultValueSql("((0))");

                entity.Property(e => e.Sequence).HasDefaultValueSql("((0))");

                entity.Property(e => e.TeamId).HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<GoalSequence>(entity =>
            {
                entity.HasKey(e => e.SequenceId)
                    .HasName("PK__GoalSequ__BAD61491B83D22A7");
            });

            modelBuilder.Entity<GoalStatusMaster>(entity =>
            {
                entity.HasKey(e => e.GoalStatusId)
                    .HasName("PK__GoalStat__2CDC179FEBAEE3AA");
            });

            modelBuilder.Entity<GoalTypeMaster>(entity =>
            {
                entity.HasKey(e => e.GoalTypeId)
                    .HasName("PK__GoalType__20722C92915E7D8D");
            });

            modelBuilder.Entity<GuidedTour>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.Id).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<GuidedTourControl>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.Id).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<JobsAudit>(entity =>
            {
                entity.HasKey(e => e.AuditId)
                    .HasName("PK__JobsAudi__A17F2398A1FA40AD");
            });

            modelBuilder.Entity<KrStatusMaster>(entity =>
            {
                entity.HasKey(e => e.KrStatusId)
                    .HasName("PK__KrStatus__CC69686A47A2A4E8");
            });

            modelBuilder.Entity<Mail>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.MailId).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<MailAddressType>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.Id).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<MailSentLog>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.MailSentLogId).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<MailerTemplate>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.MailerTemplateId).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<MetricDataMaster>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.DataId).ValueGeneratedOnAdd();

                entity.Property(e => e.Symbol).IsFixedLength();
            });

            modelBuilder.Entity<MetricMaster>(entity =>
            {
                entity.HasKey(e => e.MetricId)
                    .HasName("PK__MetricMa__561056A5320E2242");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<Modules>(entity =>
            {
                entity.HasKey(e => e.ModuleId)
                    .HasName("PK__Modules__2B7477A72F907E60");

                entity.Property(e => e.ModuleName).IsUnicode(false);
            });

            modelBuilder.Entity<NoteEmployeeTags>(entity =>
            {
                entity.HasKey(e => e.NoteEmployeeTagId)
                    .HasName("PK__NoteEmpl__1DB41207A02FD7FB");
            });

            modelBuilder.Entity<NoteFiles>(entity =>
            {
                entity.HasKey(e => e.NoteFileId)
                    .HasName("PK__NoteFile__674BE74479283D70");

                entity.Property(e => e.FileName).IsUnicode(false);
            });

            modelBuilder.Entity<Notes>(entity =>
            {
                entity.HasKey(e => e.NoteId)
                    .HasName("PK__Notes__EACE355F8E26F879");
            });

            modelBuilder.Entity<NotificationsDetails>(entity =>
            {
                entity.HasIndex(e => new { e.IsRead, e.ApplicationMasterId, e.MessageTypeId, e.NotificationsTo, e.IsDeleted })
                   .HasName("NCI_NotificationsDetails_ApplicationMasterId_MessageTypeId_NotificationsTo_IsDeleted");

                entity.Property(e => e.NotificationOnId).HasDefaultValueSql("((0))");

                entity.Property(e => e.NotificationOnTypeId).HasDefaultValueSql("((0))");

                entity.Property(e => e.NotificationsDetailsId).ValueGeneratedOnAdd();
                entity.Property(e => e.Actionable).HasDefaultValueSql("((0))");
            });

            modelBuilder.Entity<OkrAutoSubmitLog>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.Id).ValueGeneratedOnAdd();
            });

            modelBuilder.Entity<OkrNatureMaster>(entity =>
            {
                entity.HasKey(e => e.OkrNatureId)
                    .HasName("PK__OkrNatur__0098FA50D3E3103A");
            });

            modelBuilder.Entity<OkrTypeFilter>(entity =>
            {
                entity.HasNoKey();

                entity.Property(e => e.Code).IsUnicode(false);

                entity.Property(e => e.Color).IsUnicode(false);

                entity.Property(e => e.Id).ValueGeneratedOnAdd();

                entity.Property(e => e.StatusName).IsUnicode(false);
            });

            modelBuilder.Entity<OkrstatusMaster>(entity =>
            {
                entity.Property(e => e.Code).IsUnicode(false);

                entity.Property(e => e.Color).IsUnicode(false);

                entity.Property(e => e.StatusName).IsUnicode(false);
            });

            modelBuilder.Entity<OnBoardingScreen>(entity =>
            {
                entity.HasKey(e => e.ScreenId)
                    .HasName("PK__OnBoardi__0AB60FA5599E6D7E");

                entity.Property(e => e.ControlType).IsUnicode(false);

                entity.Property(e => e.PageName).IsUnicode(false);
            });

            modelBuilder.Entity<OneToOneDetail>(entity =>
            {
                entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.Status).HasDefaultValueSql("((2))");
            });

            modelBuilder.Entity<Permissions>(entity =>
            {
                entity.HasKey(e => e.PermissionId)
                    .HasName("PK__Permissi__EFA6FB2FC79BC3A3");

                entity.Property(e => e.PermissionId).ValueGeneratedNever();

                entity.Property(e => e.IsEditable).HasDefaultValueSql("((1))");

                entity.Property(e => e.PermissionName).IsUnicode(false);
            });

            modelBuilder.Entity<ProgressAudit>(entity =>
            {
                entity.Property(e => e.UpdatedOn).HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<RaisedTypeMaster>(entity =>
            {
                entity.HasKey(e => e.RaisedTypeId)
                    .HasName("PK__RaisedTy__75AB84036AAA85B9");

                entity.Property(e => e.RaisedTypeId).ValueGeneratedNever();

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.Name).IsUnicode(false);
            });

            modelBuilder.Entity<RequestMaster>(entity =>
            {
                entity.HasKey(e => e.RequestId)
                    .HasName("requestMaster_pk");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<RolePermissionMappings>(entity =>
            {
                entity.HasKey(e => e.RolePermissionMappingId)
                    .HasName("PK__RolePerm__F47B9A53CE5DD1DC");
            });

            modelBuilder.Entity<Roles>(entity =>
            {
                entity.HasKey(e => e.RoleId)
                    .HasName("PK__Roles__8AFACE1A08413DA1");

                entity.Property(e => e.RoleName).IsUnicode(false);
            });

            modelBuilder.Entity<StatusMaster>(entity =>
            {
                entity.HasKey(e => e.StatusId)
                    .HasName("PK__StatusMa__C8EE2063630ACAF0");

                entity.Property(e => e.StatusId).ValueGeneratedNever();

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");

                entity.Property(e => e.Name).IsUnicode(false);
            });

            modelBuilder.Entity<TaskDetail>(entity =>
            {
                entity.HasKey(e => e.TaskId)
                    .HasName("PK__TaskDeta__7C6949B11FCC1766");
            });

            modelBuilder.Entity<TeamCycleDetails>(entity =>
            {
                entity.HasKey(e => e.TeamCycleDetailId)
                    .HasName("PK__TeamCycl__219441EBE4477BE6");
            });

            modelBuilder.Entity<TeamCycles>(entity =>
            {
                entity.HasKey(e => e.TeamCycleId)
                    .HasName("PK__TeamCycl__DEA049BF8B4E5EF6");
            });

            modelBuilder.Entity<TeamProgress>(entity =>
            {
                entity.Property(e => e.TeamName).IsUnicode(false);
            });

            modelBuilder.Entity<TeamSettings>(entity =>
            {
                entity.HasKey(e => e.TeamSettingId)
                    .HasName("PK__TeamSett__84AA950AE2BF4211");
            });

            modelBuilder.Entity<Teams>(entity =>
            {
                entity.HasKey(e => e.TeamId)
                    .HasName("PK__Teams__123AE799CF3CDB65");

                entity.Property(e => e.BackGroundColorCode).IsUnicode(false);

                entity.Property(e => e.Colorcode).IsUnicode(false);

                entity.Property(e => e.Description).IsUnicode(false);

                entity.Property(e => e.LogoName).IsUnicode(false);

                entity.Property(e => e.ParentId).HasDefaultValueSql("((0))");

                entity.Property(e => e.TeamHead).HasDefaultValueSql("((0))");

                entity.Property(e => e.TeamName).IsUnicode(false);
            });

            modelBuilder.Entity<TypeOfGoalCreation>(entity =>
            {
                entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<UnLockLog>(entity =>
            {
                entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IsActive).HasDefaultValueSql("((1))");
            });

            modelBuilder.Entity<WeightMaster>(entity =>
            {
                entity.HasKey(e => e.WeightId)
                    .HasName("PK__WeightMa__02A0F31BB0DEC531");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
