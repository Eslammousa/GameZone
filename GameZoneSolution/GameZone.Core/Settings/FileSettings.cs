namespace GameZone.Settings
{
    public static class FileSettings
    {
        public const string ImagesPath = "/assets/images/games";
        public const string AllowedExtensions = ".jpg,.jpeg,.png";
        public const int MaxFileSizeInMB = 1; // 1 MB
        public const int MaxFileSizeInBytes = MaxFileSizeInMB * 1024 * 1024; // 1 KB
    }
}
