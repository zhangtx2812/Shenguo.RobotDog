using RobotDog.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace RobotDog.Permissions;

public class RobotDogPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(RobotDogPermissions.GroupName);

        var devices = myGroup.AddPermission(RobotDogPermissions.Devices.Default, L("Permission:Devices"));
        devices.AddChild(RobotDogPermissions.Devices.Create, L("Permission:Devices.Create"));
        devices.AddChild(RobotDogPermissions.Devices.Edit, L("Permission:Devices.Edit"));
        devices.AddChild(RobotDogPermissions.Devices.Delete, L("Permission:Devices.Delete"));

        var streamPush = myGroup.AddPermission(RobotDogPermissions.StreamPush.Default, L("Permission:StreamPush"));
        streamPush.AddChild(RobotDogPermissions.StreamPush.Start, L("Permission:StreamPush.Start"));
        streamPush.AddChild(RobotDogPermissions.StreamPush.Stop, L("Permission:StreamPush.Stop"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<RobotDogResource>(name);
    }
}
