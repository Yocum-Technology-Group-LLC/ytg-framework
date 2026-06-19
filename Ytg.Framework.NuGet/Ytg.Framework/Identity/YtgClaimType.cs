namespace Ytg.Framework.Identity;

public static class YtgClaimType
{
    public static string Admin = "http://www.ytg.io/ws/2016/08/identity/claims/Admin";
    public static string SecurityStamp = "http://www.ytg.io/ws/2016/08/identity/claims/SecurityStamp";
    public static string HashedPassword = "http://www.ytg.io/ws/2016/08/identity/claims/HashedPassword";
    public static string UserId = "http://www.ytg.io/ws/2016/08/identity/claims/UserId";
    public static string EmailAddress = "http://www.ytg.io/ws/2016/08/identity/claims/EmailAddress";
	public static string EmailConfirmed = "http://www.ytg.io/ws/2016/08/identity/claims/EmailConfirmed";
    public static string PhoneNumber = "http://www.ytg.io/ws/2016/08/identity/claims/PhoneNumber";
    public static string IsPhoneNumberConfirmed = "http://www.ytg.io/ws/2016/08/identity/claims/IsPhoneNumberConfirmed";
    public static string IsTemporaryUser = "http://www.ytg.io/ws/2016/08/identity/claims/IsTemporaryUser";
    public static string AccessFailedCount = "http://www.ytg.io/ws/2016/08/identity/claims/AccessFailedCount";
    public static string LockOutEndDateUtc = "http://www.ytg.io/ws/2016/08/identity/claims/LockOutEndDateUtc";
    public static string FullName = "http://www.ytg.io/ws/2016/08/identity/claims/FullName";
    public static string UserName = "http://www.ytg.io/ws/2016/08/identity/claims/UserName";
}