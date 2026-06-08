using RobotDog.Samples;
using Xunit;

namespace RobotDog.EntityFrameworkCore.Domains;

[Collection(RobotDogTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<RobotDogEntityFrameworkCoreTestModule>
{

}
