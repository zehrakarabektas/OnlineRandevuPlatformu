namespace RandevuPlatformuAPI.Entities
{
        public enum DayOfWeek : byte
        {
                Sunday = 0,
                Monday = 1,
                Tuesday = 2,
                Wednesday = 3,
                Thursday = 4,
                Friday = 5,
                Saturday = 6
        };
        public enum appointmentStatus : byte
        {
                approved = 1,
                cancelled = 2,
                completed = 3,
                notComing = 4
        };
        public enum SourceType : byte
        {
                customerPage = 1,
                manuelPanel = 2
        };
        public enum EmailLogType : byte
        {
                approved = 1,
                reminding = 2,
                cancelled = 3
        };
        public enum EmailLogStatus : byte
        {
                pending = 1,
                sent = 2,
                failed = 3,
                cancelled = 4
        };
        public enum UserRole : byte
        {
                manager = 1,
                staff = 2
        };
}