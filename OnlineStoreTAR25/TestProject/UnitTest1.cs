namespace TestProject
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            //Arrange
            LibraryDto dto = new()
            {
                Area = 120.5,
                Address = "Test location",
                RoomNumber = 3,
                BuildingType = "house",
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow,
            };

            //Tuleb kutsuda välja RealEstate Create meetod esile
            var result = await Svc<IRealEstateServices>().Create(dto);

            //Assert
            Assert.NotNull(result);

            //kuidas testi käima panna??
            //Run Tests - Test Explorer

        }
    }
}
