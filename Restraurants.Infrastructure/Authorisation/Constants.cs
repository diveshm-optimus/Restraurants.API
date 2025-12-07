namespace Restraurants.Infrastructure.Authorisation
{
    public static class PolicyNames
    {
        public const string HasNationality = "Nationality";
        public const string MinimumAge = "MinimumAge";
        public const string MultipleRestaurants = "MultipleRestaurants";
    }

    public static class AppClaimTypes
    {
        public const string Nationality = "Nationality";
        public const string DateOfBirth = "DateOfBirth";
    }
}
