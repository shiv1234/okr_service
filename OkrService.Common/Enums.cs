
namespace OKRService.Common
{
    public enum EnumMessageType
    {
        /// <summary>
        /// The information
        /// </summary>
        Info,

        /// <summary>
        /// The success
        /// </summary>
        Success,

        /// <summary>
        /// The alert
        /// </summary>
        Alert,

        /// <summary>
        /// The warning
        /// </summary>
        Warning,

        /// <summary>
        /// The error
        /// </summary>
        Error,
    }

    public enum EnumNotificationType
    {
        lockMyGoals = 16,
        KrUpdate = 15,
        ObjContributors = 25,
        KeyContributors = 26,
        DeleteOkr = 21,
        ImportPreviousOkr = 17,
        AlignObjectives = 18,
        AlignKey = 19,
        DeleteOkrAtReset = 22,
        ResetOkr = 25,
        AmberMessage = 23,
        RedMessage = 24,
        DeleteKr = 25,
        DraftOkr = 26,
        KrAssignmentRequest1to1 = 28,
        Recognition = 30,
        ContributorReduceTarget = 41,
        ContributorAssignedDeleted = 42,
        GroupTargetChanged = 54,
        DeleteDefaultOkrs = 57
    }

    public enum MessageTypeForNotifications
    {
        NotificationsMessages = 1,
        AlertMessages = 2
    }

    public enum ProgressMaster
    {
        NotStarted = 1,
        AtRisk = 2,
        Lagging = 3,
        OnTrack = 4
    }

    public enum TemplateCodes
    {
        RA = 10,
        ASO = 11,
        KA = 12,
        KD = 13,
        AK = 14,
        DO = 15,
        AKR = 16,
        KP = 17,
        KP2 = 18,
        MV = 19,
        MT = 20
    }

    public enum Metrics
    {
        Percentage = 1,
        Currency = 2,
        Numbers = 3,
        Boolean = 4,
        NoUnits = 5
    }

    public enum GoalRequest
    {
        Sequence = 0,
        ImportedType = 1,
        KeyImportedType = 2,
        GoalStatusId = 2,
        GoalTypeId = 2
    }

    public enum GoalStatus
    {
        Draft = 1,
        Public = 2,
        Archived = 3
    }

    public enum AssignmentType
    {
        StandAlone = 1,
        WithParentObjective = 2,
    }

    public enum KrStatus
    {
        Pending = 1,
        Accepted = 2,
        Declined = 3
    }

    public enum GoalType
    {
        GoalObjective = 1,
        GoalKey = 2
    }

    public enum MetricType
    {
        Percentage = 1,
        Currency,
        Numbers,
        Boolean,
        NoUnits

    }

    public enum UserType
    {
        Parent = 1,
        Owner
    }

    public enum GoalTypeId
    {
        Team = 1,
        Individual = 2
    }

    public enum Filters
    {
        Assigned = 1,
        Aligned,
        Standalone,
        Individual
    }
    public enum CurrencyValues
    {
        Dollar = 1,
        Euro = 2,
        Rupee = 3,
        Yen = 4,
        Pound = 5
    }
    public enum GoalNature
    {
        Aspiration = 1,
        Committed = 2
    }
    public enum UnlockLogStatus
    {
        Pending = 1,
        Approved = 2
    }

    public enum AzureBusServiceName
    {
        Email = 1,
        Report,
        Team,
        Role,
        User,
        Notification,
        AuditLog
    }

    public enum ConfidenceName
    {
        NotSet = 0,
        Low = 1,
        Medium = 2,
        High = 3,
    }
    public enum NotifictionTypeDetails
    {
        Accepted = 6,
        Declined = 7,
        Deleted = 8
    }
    public enum RecentSearchModule
    {
        Alignment = 1,
        TaskDelegate
    }

    public enum RecentSearchType
    {
        Users = 1,
        Teams = 2
    }
    /// <summary>
    /// 1=Visible to only creator - Only creator will see the roll up score on this card
    /// 2=Visible to All - All will see the roll up score on this card
    /// 3=Visible to Specific Users & creator - Here allow to select who all apart from the 
    /// creator can see this page. 
    /// </summary>

    public enum CalculationRollUp
    {
        None = 0,
        AutoRollUp = 1,
        Manual = 2
    }

    public enum SoStatus
    {
        Draft = 1,
        Submit = 2
    }

    public enum EnumSoProgressVisibility
    {
        None = 1,
        AllUsers = 2,
        SpecificUsers = 3
    }

    public enum EnumSoVisibilityType
    {
        None = 1,
        AllUsers = 2,
        SpecificUsers = 3
    }

    public enum SoUserSettingType
    {
        SoVisibilityType = 1,
        ProgressVisibilityType = 2
    }
    public enum TimeFrameStatus
    {
        Past = 1,
        Current = 2,
        Future = 3
    }

    public enum PrefixType
    {
        Objective = 1,
        KR = 2
    }

    public enum EnumDefaultOkrAssignType
    {
        All = 0,
        Designation,
        JobLevel,
        Users,
        AllEmployees
    }

    public enum EnumDefaultOkrStatus
    {
        Draft = 1,
        Published,
        Unpublished,
        UpdatedNotPublish
    }
    public enum EnumDefaultOkrAction
    {
        NoAction = 0,
        Reset,
        ReCalculate,

    }
    public enum MetricsCurrency
    {
        Dollar = '$',
        Euro = '€',
        Rupee = '₹',
        Yen = '¥',
        Pound = '£'
    }
}
