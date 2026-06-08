using RobotDog.Samples;
using Xunit;

namespace RobotDog.EntityFrameworkCore.Applications;

[Collection(RobotDogTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<RobotDogEntityFrameworkCoreTestModule>
{

}
