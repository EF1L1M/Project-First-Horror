namespace HorrorFramework.Core
{
    /// <summary>
    /// Single source of truth for game versioning following Semantic Versioning 2.0.0
    /// (MAJOR.MINOR.PATCH[-prerelease]) and Game Production Milestones.
    /// </summary>
    public static class GameVersion
    {
        public const int Major = 1;
        public const int Minor = 0;
        public const int Patch = 1;
        public const string PreRelease = "";

        /// <summary>
        /// Increment when GameSaveData fields break backwards compatibility.
        /// </summary>
        public const int SaveSchemaVersion = 2;

        public const string StageLabel = "Gold - Full Public Release";

        public static string SemanticVersion =>
            string.IsNullOrEmpty(PreRelease)
                ? $"{Major}.{Minor}.{Patch}"
                : $"{Major}.{Minor}.{Patch}-{PreRelease}";

        public static string DisplayVersion => $"v{SemanticVersion}";
    }
}
