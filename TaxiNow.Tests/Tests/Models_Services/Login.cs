using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using TaxiNow.Application.Shared;
using TaxiNow.Enums;
using TaxiNow.Interfaces;
using TaxiNow.Models;
using TaxiNow.Services;

namespace TaxiNow.Tests.Tests.Models_Services
{
    public class Login
    {
        [Theory]
        [InlineData("1", UserRole.Customer)]
        [InlineData("2", UserRole.Driver)]
        [InlineData("3", UserRole.Admin)]
        public void Login_ReturnsTheRightUserRole(
            string choice,
            UserRole expectedUserRole)
        {
            // Arrange
            Console.SetIn(new StringReader(choice));

            // Act
            var userRole = UserLogin.ReturnUserRole();

            // Assert
            Assert.Equal(expectedUserRole, userRole);
        }


        [Fact]
        public void Admin_LoginAsksForUserId_IfMultipleUsersHaveEqualName()
        {
            // Arrange
            var admin1 = new Admin(new AdminId("A001"), "Hans", "91544132", "hans@online.no");
            var admin2 = new Admin(new AdminId("A002"), "Hans", "46419955", "hansemann@hotmail.com");

            var driverRepoMock = new Mock<IRepository<Driver>>();
            var customerRepoMock = new Mock<IRepository<Customer>>();
            var adminRepoMock = new Mock<IRepository<Admin>>();

            driverRepoMock
                .Setup(repo => repo.GetAll())
                .Returns(new List<Driver>());

            customerRepoMock
                .Setup(repo => repo.GetAll())
                .Returns(new List<Customer>());

            adminRepoMock
                .Setup(repo => repo.GetAll())
                .Returns(new List<Admin> { admin1, admin2 });

            adminRepoMock
                .Setup(repo => repo.GetBy(It.IsAny<Func<Admin, bool>>()))
                .Returns(admin1);

            var userService = new UserService(
                customerRepoMock.Object,
                driverRepoMock.Object,
                adminRepoMock.Object);

            var userLogin = new UserLogin(userService);

            var originalIn = Console.In;
            var originalOut = Console.Out;

            var output = new StringWriter();

            try
            {
                Console.SetIn(new StringReader(
                    "Hans\n" +
                    "3\n" +
                    "A001\n"
                ));

                Console.SetOut(output);

                // Act
                var login = userLogin.Login();

                // Assert
                Assert.Contains("You need to provide UserId", output.ToString());
                Assert.Same(admin1, login);
            }
            finally
            {
                Console.SetIn(originalIn);
                Console.SetOut(originalOut);
            }
        }

    }
}
