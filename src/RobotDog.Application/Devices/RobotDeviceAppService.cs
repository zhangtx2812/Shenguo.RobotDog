using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using RobotDog.Permissions;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace RobotDog.Devices;

[Authorize(RobotDogPermissions.Devices.Default)]
public class RobotDeviceAppService :
    CrudAppService<RobotDevice, RobotDeviceDto, Guid, GetRobotDeviceListInput, CreateUpdateRobotDeviceDto>,
    IRobotDeviceAppService
{
    public RobotDeviceAppService(IRepository<RobotDevice, Guid> repository)
        : base(repository)
    {
        GetPolicyName = RobotDogPermissions.Devices.Default;
        GetListPolicyName = RobotDogPermissions.Devices.Default;
        CreatePolicyName = RobotDogPermissions.Devices.Create;
        UpdatePolicyName = RobotDogPermissions.Devices.Edit;
        DeletePolicyName = RobotDogPermissions.Devices.Delete;
    }

    protected override async Task<IQueryable<RobotDevice>> CreateFilteredQueryAsync(GetRobotDeviceListInput input)
    {
        var query = await base.CreateFilteredQueryAsync(input);

        if (!string.IsNullOrWhiteSpace(input.Filter))
        {
            query = query.Where(d =>
                d.Name.Contains(input.Filter!) ||
                d.Brand.Contains(input.Filter!) ||
                d.RtspUrl.Contains(input.Filter!));
        }

        return query;
    }

    [Authorize(RobotDogPermissions.Devices.Create)]
    public override async Task<RobotDeviceDto> CreateAsync(CreateUpdateRobotDeviceDto input)
    {
        var entity = new RobotDevice(
            GuidGenerator.Create(),
            input.Name,
            input.Brand,
            input.WifiInfo,
            input.RtspUrl);

        await Repository.InsertAsync(entity, autoSave: true);
        return ObjectMapper.Map<RobotDevice, RobotDeviceDto>(entity);
    }

    [Authorize(RobotDogPermissions.Devices.Edit)]
    public override async Task<RobotDeviceDto> UpdateAsync(Guid id, CreateUpdateRobotDeviceDto input)
    {
        var entity = await Repository.GetAsync(id);

        entity.Name = input.Name;
        entity.Brand = input.Brand;
        entity.WifiInfo = input.WifiInfo;
        entity.RtspUrl = input.RtspUrl;

        await Repository.UpdateAsync(entity, autoSave: true);
        return ObjectMapper.Map<RobotDevice, RobotDeviceDto>(entity);
    }

    [Authorize(RobotDogPermissions.Devices.Delete)]
    public override async Task DeleteAsync(Guid id)
    {
        var entity = await Repository.GetAsync(id);

        if (entity.IsBuiltIn)
        {
            throw new Volo.Abp.BusinessException("RobotDog:BuiltInDeviceCannotBeDeleted")
                .WithData("Name", entity.Name);
        }

        await base.DeleteAsync(id);
    }
}
