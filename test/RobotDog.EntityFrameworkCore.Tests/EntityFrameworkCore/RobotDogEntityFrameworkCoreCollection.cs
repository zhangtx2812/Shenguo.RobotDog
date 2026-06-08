using Xunit;

namespace RobotDog.EntityFrameworkCore;

[CollectionDefinition(RobotDogTestConsts.CollectionDefinitionName)]
public class RobotDogEntityFrameworkCoreCollection : ICollectionFixture<RobotDogEntityFrameworkCoreFixture>
{

}
