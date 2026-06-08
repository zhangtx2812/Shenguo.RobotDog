namespace RobotDog.Permissions;

public static class RobotDogPermissions
{
    public const string GroupName = "RobotDog";

    public static class Devices
    {
        public const string Default = GroupName + ".Devices";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class StreamPush
    {
        public const string Default = GroupName + ".StreamPush";
        public const string Start = Default + ".Start";
        public const string Stop = Default + ".Stop";
    }
}
