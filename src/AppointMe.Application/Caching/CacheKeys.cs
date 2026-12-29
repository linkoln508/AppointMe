namespace AppointMe.Application.Caching;

public static class CacheKeys
{
    public const string Categories = "categories:all";

    public const string Cities = "cities:all";

    public static string BusinessDetails(Guid businessId) => $"business:{businessId}:details";
}