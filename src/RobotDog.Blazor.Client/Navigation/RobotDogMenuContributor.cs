using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using RobotDog.Localization;
using RobotDog.Permissions;
using RobotDog.MultiTenancy;
using Volo.Abp.Account.Localization;
using Volo.Abp.UI.Navigation;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.SettingManagement.Blazor.Menus;
using Volo.Abp.Users;
using Volo.Abp.TenantManagement.Blazor.Navigation;
using Volo.Abp.Identity.Blazor;

namespace RobotDog.Blazor.Client.Navigation;

public class RobotDogMenuContributor : IMenuContributor
{
    private readonly IConfiguration _configuration;

    public RobotDogMenuContributor(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }
        else if (context.Menu.Name == StandardMenus.User)
        {
            await ConfigureUserMenuAsync(context);
        }
    }

    private static async Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        var l = context.GetLocalizer<RobotDogResource>();
        
        //Administration
        var administration = context.Menu.GetAdministration();
        administration.Order = 6;

        context.Menu.AddItem(new ApplicationMenuItem(
            RobotDogMenus.Home,
            l["Menu:Home"],
            "/",
            icon: "fas fa-home",
            order: 1
        ));

        context.Menu.AddItem(new ApplicationMenuItem(
            RobotDogMenus.Monitoring,
            l["Menu:Monitoring"],
            "/monitoring",
            icon: "fas fa-video",
            order: 2
        ).RequirePermissions(RobotDogPermissions.Devices.Default));

        context.Menu.AddItem(new ApplicationMenuItem(
            RobotDogMenus.Devices,
            l["Menu:Devices"],
            "/devices",
            icon: "fas fa-robot",
            order: 3
        ).RequirePermissions(RobotDogPermissions.Devices.Default));

        context.Menu.AddItem(new ApplicationMenuItem(
            RobotDogMenus.StreamPush,
            l["Menu:StreamPush"],
            "/stream-push",
            icon: "fas fa-satellite-dish",
            order: 4
        ).RequirePermissions(RobotDogPermissions.StreamPush.Default));
        if (MultiTenancyConsts.IsEnabled)
        {
            administration.SetSubItemOrder(TenantManagementMenuNames.GroupName, 1);
        }
        else
        {
            administration.TryRemoveMenuItem(TenantManagementMenuNames.GroupName);
        }

        administration.SetSubItemOrder(IdentityMenuNames.GroupName, 2);
        administration.SetSubItemOrder(SettingManagementMenus.GroupName, 3);
    }

    private async Task ConfigureUserMenuAsync(MenuConfigurationContext context)
    {
        var accountStringLocalizer = context.GetLocalizer<AccountResource>();
        var authServerUrl = _configuration["AuthServer:Authority"] ?? "";

        context.Menu.AddItem(new ApplicationMenuItem(
            "Account.Manage",
            accountStringLocalizer["MyAccount"],
            $"{authServerUrl.EnsureEndsWith('/')}Account/Manage",
            icon: "fa fa-cog",
            order: 1000,
            target: "_blank").RequireAuthenticated());

        await Task.CompletedTask;
    }
}
