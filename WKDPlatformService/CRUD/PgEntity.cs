
using Microsoft.EntityFrameworkCore;
using WKDPlatformService.Models;


namespace WKDPlatformService.CRUD
{
    public class PgEntity: DbContext
    {
        public PgEntity(DbContextOptions<PgEntity> options) : base(options)
        {
        }

        public DbSet<AccountEmailaddress> AccountEmailaddress { get; set;}
        public DbSet<AccountEmailconfirmation> AccountEmailconfirmation { get; set;}
        public DbSet<AuthGroup> AuthGroup { get; set;}
        public DbSet<AuthGroupPermission> AuthGroupPermission { get; set;}
        public DbSet<AuthPermission> AuthPermission { get; set;}
        public DbSet<AuthUser> AuthUser { get; set;}
        public DbSet<AuthUserGroup> AuthUserGroup { get; set;}
        public DbSet<AuthUserUserPermission> AuthUserUserPermission { get; set;}
        public DbSet<DjangoAdminLog> DjangoAdminLog { get; set;}
        public DbSet<DjangoContentType> DjangoContentType { get; set;}
        public DbSet<DjangoMigration> DjangoMigration { get; set;}
        public DbSet<DjangoSession> DjangoSession { get; set;}
        public DbSet<DjangoSite> DjangoSite { get; set;}
        public DbSet<LearningApiMetaDatum> LearningApiMetaDatum { get; set;}
        public DbSet<LearningCatagory> LearningCatagory { get; set;}
        public DbSet<LearningCatagoryFilter> LearningCatagoryFilter { get; set;}
        public DbSet<LearningCommonCore> LearningCommonCore { get; set;}
        public DbSet<LearningContentMapping> LearningContentMapping { get; set;}
        public DbSet<LearningCountryProfile> LearningCountryProfile { get; set;}
        public DbSet<LearningCstoreLiveDatum> LearningCstoreLiveDatum { get; set;}
        public DbSet<LearningProductTreandTracker> LearningProductTreandTracker { get; set;}
        public DbSet<LearningServiceAuth> LearningServiceAuth { get; set;}
        public DbSet<LearningStatichelp> LearningStatichelp { get; set;}
        public DbSet<LearningSystemGenericResponse> LearningSystemGenericResponse { get; set;}
        public DbSet<LearningSystemGenNameDesc> LearningSystemGenNameDesc { get; set;}
        public DbSet<LearningSystemLimit> LearningSystemLimit { get; set;}
        public DbSet<LearningUrisdispenser> LearningUrisdispenser { get; set;}
        public DbSet<Maker> Maker { get; set;}
        public DbSet<MergableCstoreV> MergableCstoreV { get; set;}
        public DbSet<SocialaccountSocialaccount> SocialaccountSocialaccount { get; set;}
        public DbSet<SocialaccountSocialapp> SocialaccountSocialapp { get; set;}
        public DbSet<SocialaccountSocialappSite> SocialaccountSocialappSite { get; set;}
        public DbSet<SocialaccountSocialtoken> SocialaccountSocialtoken { get; set;}
        public DbSet<UnisonMachine> UnisonMachine { get; set;}
        public DbSet<UnisonWkdperformance> UnisonWkdperformance { get; set;}
        public DbSet<UserManagmentBeter> UserManagmentBeter { get; set;}
        public DbSet<UserManagmentCartManager> UserManagmentCartManager { get; set;}
        public DbSet<UserManagmentCrew> UserManagmentCrew { get; set;}
        public DbSet<UserManagmentCrewAllExcursion> UserManagmentCrewAllExcursion { get; set;}
        public DbSet<UserManagmentCrewConnect> UserManagmentCrewConnect { get; set;}
        public DbSet<UserManagmentCrewConnectGroupMailboxOwner> UserManagmentCrewConnectGroupMailboxOwner { get; set;}
        public DbSet<UserManagmentCrewCrewMember> UserManagmentCrewCrewMember { get; set;}
        public DbSet<UserManagmentCrewExcursionProgress> UserManagmentCrewExcursionProgress { get; set;}
        public DbSet<UserManagmentCrewRoleApportunitiesTargetExcursion> UserManagmentCrewRoleApportunitiesTargetExcursion { get; set;}
        public DbSet<UserManagmentCrewRoleApportunity> UserManagmentCrewRoleApportunity { get; set;}
        public DbSet<UserManagmentCStore> UserManagmentCStore { get; set;}
        public DbSet<UserManagmentCStoreAnnouncement> UserManagmentCStoreAnnouncement { get; set;}
        public DbSet<UserManagmentCStoreAnnouncementAudience> UserManagmentCStoreAnnouncementAudience { get; set;}
        public DbSet<UserManagmentCStoreCollab> UserManagmentCStoreCollab { get; set;}
        public DbSet<UserManagmentCStoreCollabMember> UserManagmentCStoreCollabMember { get; set;}
        public DbSet<UserManagmentCStoreCoowner> UserManagmentCStoreCoowner { get; set;}
        public DbSet<UserManagmentCStoreDeal> UserManagmentCStoreDeal { get; set;}
        public DbSet<UserManagmentCStoreMessageCenter> UserManagmentCStoreMessageCenter { get; set;}
        public DbSet<UserManagmentCStoreReward> UserManagmentCStoreReward { get; set;}
        public DbSet<UserManagmentCStoreSubscription> UserManagmentCStoreSubscription { get; set;}
        public DbSet<UserManagmentDealsCentroid> UserManagmentDealsCentroid { get; set;}
        public DbSet<UserManagmentDealsCentroidPatron> UserManagmentDealsCentroidPatron { get; set;}
        public DbSet<UserManagmentExcursion> UserManagmentExcursion { get; set;}
        public DbSet<UserManagmentExcursionOwner> UserManagmentExcursionOwner { get; set;}
        public DbSet<UserManagmentHobby> UserManagmentHobby { get; set;}
        public DbSet<UserManagmentHobbyFellowHobbist> UserManagmentHobbyFellowHobbist { get; set;}
        public DbSet<UserManagmentLayawayCentroid> UserManagmentLayawayCentroid { get; set;}
        public DbSet<UserManagmentLayawayCentroidPatron> UserManagmentLayawayCentroidPatron { get; set;}
        public DbSet<UserManagmentMainPost> UserManagmentMainPost { get; set;}
        public DbSet<UserManagmentMainpostComment> UserManagmentMainpostComment { get; set;}
        public DbSet<UserManagmentMainpostCommentCommentDecendedBy> UserManagmentMainpostCommentCommentDecendedBy { get; set;}
        public DbSet<UserManagmentMainpostCommentCommentValidatedBy> UserManagmentMainpostCommentCommentValidatedBy { get; set;}
        public DbSet<UserManagmentMainpostCommentReply> UserManagmentMainpostCommentReply { get; set;}
        public DbSet<UserManagmentMainpostCommentReplyReplyDecendedBy> UserManagmentMainpostCommentReplyReplyDecendedBy { get; set;}
        public DbSet<UserManagmentMainpostCommentReplyReplyValidatedBy> UserManagmentMainpostCommentReplyReplyValidatedBy { get; set;}
        public DbSet<UserManagmentMainpostCommentSubreply> UserManagmentMainpostCommentSubreply { get; set;}
        public DbSet<UserManagmentMainPostDecendedBy> UserManagmentMainPostDecendedBy { get; set;}
        public DbSet<UserManagmentMainPostSharedBy> UserManagmentMainPostSharedBy { get; set;}
        public DbSet<UserManagmentMainPostValidatedBy> UserManagmentMainPostValidatedBy { get; set;}
        public DbSet<UserManagmentMentorship> UserManagmentMentorship { get; set;}
        public DbSet<UserManagmentMentorshipParticipant> UserManagmentMentorshipParticipant { get; set;}
        public DbSet<UserManagmentPostTake> UserManagmentPostTake { get; set;}
        public DbSet<UserManagmentProduct> UserManagmentProduct { get; set;}
        public DbSet<UserManagmentProductCluster> UserManagmentProductCluster { get; set;}
        public DbSet<UserManagmentProductWatch> UserManagmentProductWatch { get; set;}
        public DbSet<UserManagmentProfileCrewActivity> UserManagmentProfileCrewActivity { get; set;}
        public DbSet<UserManagmentProfileCrewActivityCrewActiveMemberOf> UserManagmentProfileCrewActivityCrewActiveMemberOf { get; set;}
        public DbSet<UserManagmentProfileCrewActivityCrewBuiltBy> UserManagmentProfileCrewActivityCrewBuiltBy { get; set;}
        public DbSet<UserManagmentProfileCrewActivityCrewDecoupledFrom> UserManagmentProfileCrewActivityCrewDecoupledFrom { get; set;}
        public DbSet<UserManagmentProfileCrewActivityCrewNolongerMemberOf> UserManagmentProfileCrewActivityCrewNolongerMemberOf { get; set;}
        public DbSet<UserManagmentProject> UserManagmentProject { get; set;}
        public DbSet<UserManagmentProjectissue> UserManagmentProjectissue { get; set;}
        public DbSet<UserManagmentProjectsCollaborator> UserManagmentProjectsCollaborator { get; set;}
        public DbSet<UserManagmentReview> UserManagmentReview { get; set;}
        public DbSet<UserManagmentRewardCentroid> UserManagmentRewardCentroid { get; set;}
        public DbSet<UserManagmentRewardCentroidPatron> UserManagmentRewardCentroidPatron { get; set;}
        public DbSet<UserManagmentSell> UserManagmentSell { get; set;}
        public DbSet<UserManagmentStash> UserManagmentStash { get; set;}
        public DbSet<UserManagmentStashCatagory> UserManagmentStashCatagory { get; set;}
        public DbSet<UserManagmentStashInventory> UserManagmentStashInventory { get; set;}
        public DbSet<UserManagmentStashReport> UserManagmentStashReport { get; set;}
        public DbSet<UserManagmentStashRequest> UserManagmentStashRequest { get; set;}
        public DbSet<UserManagmentStashSession> UserManagmentStashSession { get; set;}
        public DbSet<UserManagmentStashStashConceal> UserManagmentStashStashConceal { get; set;}
        public DbSet<UserManagmentStashStashPreApproved> UserManagmentStashStashPreApproved { get; set;}
        public DbSet<UserManagmentStoreAvalableMerger> UserManagmentStoreAvalableMerger { get; set;}
        public DbSet<UserManagmentSubscriptionCentroid> UserManagmentSubscriptionCentroid { get; set;}
        public DbSet<UserManagmentSubscriptionCentroidPatron> UserManagmentSubscriptionCentroidPatron { get; set;}
        public DbSet<UserManagmentTransaction> UserManagmentTransaction { get; set;}
        public DbSet<UserManagmentUserpagemetric> UserManagmentUserpagemetric { get; set;}
        public DbSet<UserManagmentWaysandmean> UserManagmentWaysandmean { get; set;}
        public DbSet<UserManagmentYourcircle> UserManagmentYourcircle { get; set;}
        public DbSet<UserManagmentYourcircleAscension> UserManagmentYourcircleAscension { get; set;}
        public DbSet<UserManagmentYourcircleBlocked> UserManagmentYourcircleBlocked { get; set;}
        public DbSet<UserManagmentYourcircleDescension> UserManagmentYourcircleDescension { get; set;}
        public DbSet<UserManagmentYourcircleInnerCircle> UserManagmentYourcircleInnerCircle { get; set;}
        public DbSet<UserManagmentYourcircleInnerMostCircle> UserManagmentYourcircleInnerMostCircle { get; set;}
        public DbSet<UserManagmentYourcircleOuterCircle> UserManagmentYourcircleOuterCircle { get; set;}
        public DbSet<UserManagmentYourcircleTrace> UserManagmentYourcircleTrace { get; set;}
        public DbSet<UserManagmentYourcircleTracer> UserManagmentYourcircleTracer { get; set;}
        public DbSet<WeeklydoseAccount> WeeklydoseAccount { get; set;}
        public DbSet<WeeklydoseChatdatum> WeeklydoseChatdatum { get; set;}
        public DbSet<WeeklydoseChatname> WeeklydoseChatname { get; set;}
        public DbSet<WeeklydoseChatnameChatParticipant> WeeklydoseChatnameChatParticipant { get; set;}
        public DbSet<WeeklydoseComment> WeeklydoseComment { get; set;}
        public DbSet<WeeklydoseDailyentry> WeeklydoseDailyentry { get; set;}
        public DbSet<WeeklydoseNewsite> WeeklydoseNewsite { get; set;}
        public DbSet<WeeklydoseProfileactivity> WeeklydoseProfileactivity { get; set;}
        public DbSet<WeeklydoseProfileactivityTwo> WeeklydoseProfileactivityTwo { get; set;}
        public DbSet<WeeklydoseRecommnded> WeeklydoseRecommnded { get; set;}
        public DbSet<WeeklydoseSockethandlerChatcontent> WeeklydoseSockethandlerChatcontent { get; set;}
        public DbSet<WeeklydoseSockethandlerChatcore> WeeklydoseSockethandlerChatcore { get; set;}
        public DbSet<WeeklydoseSockethandlerChatcoreAllother> WeeklydoseSockethandlerChatcoreAllother { get; set;}
        public DbSet<WeeklydoseSockethandlerSocketmod> WeeklydoseSockethandlerSocketmod { get; set;}
        public DbSet<WeeklydoseUserlocation> WeeklydoseUserlocation { get; set;}
        public DbSet<WeeklydoseUsermiscellaneoussafe> WeeklydoseUsermiscellaneoussafe { get; set;}
        public DbSet<WeeklydoseUsernoncachedactionhistory> WeeklydoseUsernoncachedactionhistory { get; set;}
        public DbSet<WeeklydoseWdmail> WeeklydoseWdmail { get; set;}
        public DbSet<WkdlocalContext> WkdlocalContext  { get; set; }
    }
}
