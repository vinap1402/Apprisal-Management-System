using AutoFixture;
using AutoFixture.AutoMoq;
using BL_ApprSystem;
using DL_ApprSystem.Model;
using Microsoft.IdentityModel.Tokens;
using System.Runtime.CompilerServices;
using Xunit;
using Moq;

namespace Arr.Test
{
    public class UserManagementBusinessTest
    {
        //private readonly UserManagementBusiness service;
        //private readonly IFixture fixture = new Fixture().Customize(new AutoMoqCustomization());
        //public UserManagementBusinessTest()
        //{
        //     service = new UserManagementBusiness();
        //}

        //[Fact]
        //public void SaveUserDetailsBL_Success()
        //{ 
        //   UserDetail user =fixture.Create<UserDetail>();
        //   var result = service.SaveUserDetailsBL(user);
        //   Assert.NotNull(result);
        //   Assert.Equal("success", result);
        //}


        private readonly UserManagementBusiness service;
        private readonly IFixture fixture;

        public UserManagementBusinessTest()
        {
            service = new UserManagementBusiness();

            fixture = new Fixture().Customize(new AutoMoqCustomization());

            // Remove recursion-throwing behavior
            fixture.Behaviors.OfType<ThrowingRecursionBehavior>().ToList()
                .ForEach(b => fixture.Behaviors.Remove(b));

            // Add recursion-omitting behavior
            fixture.Behaviors.Add(new OmitOnRecursionBehavior());
        }

        [Fact]
        public void SaveUserDetailsBL_Success()
        {
            // This will now create a UserDetail object without blowing up
            UserDetail user = fixture.Create<UserDetail>();

            var result = service.SaveUserDetailsBL(user);

            Assert.NotNull(result);
            Assert.Equal("success", result);
        }

    }
}
