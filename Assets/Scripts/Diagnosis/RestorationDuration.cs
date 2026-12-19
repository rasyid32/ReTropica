namespace ReTropica.Diagnosis
{
    public enum DamageSeverity
    {
        Healthy,
        Light,
        Medium,
        Severe
    }

    public static class RestorationDuration
    {
        public static int? SecondsFor(DamageSeverity severity) => severity switch
        {
            DamageSeverity.Healthy => 0,
            DamageSeverity.Light => 10,
            DamageSeverity.Medium => 20,
            DamageSeverity.Severe => 30,
            _ => null
        };
    }
}
