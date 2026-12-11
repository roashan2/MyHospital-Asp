using Xunit;
using MyHospital.Controllers;

namespace JobApi.Tests
{
    public class JobServiceTests
    {
        [Fact]
        public void Add_ReturnsCorrectResult()
        {   
            // Arrange
            var service = new HomeController();

            // Act
            var result = service.add(10, 20);

            // Assert
            Assert.Equal(30, result);
        }
        [Fact]
        public void Sub_ReturnsCorrectResult()
        {
            // Arrange
            var service = new HomeController();

            // Act
            var result = service.Sub(10, 20);

            // Assert
            Assert.Equal(10, result);
        }
    }
}