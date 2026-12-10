using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Update.Internal;
using ShopTARpe25.Core.Domain;
using ShopTARpe25.Core.Dto;
using ShopTARpe25.Core.ServiceInterface;
using ShopTARpe25.Data;
using System.Xml;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ShopTARpe25.RealEstateTest
{
    public class RealEstateTest : TestBase
    {
        [Fact]
        public async Task ShouldNot_AddEmptyRealEstate_WhenReturnResult()
        {
            //Arrange
            RealEstateDto dto = new()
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
        //teha test, kus otsitakse ankeeti id alusel, aga seda ei ole andmebaasis
        [Fact]
        public async Task ShouldNot_GetByIdRealEstate_WhenReturnsEqual()
        {
            // Arrange
            Guid databaseGuid = Guid.Parse("d61e8ffa-9336-441b-af2d-4dcd15df0969");
            Guid wrongGuid = Guid.NewGuid();

            // Act - siia tuleb detailAsync
            await Svc<IRealEstateServices>().DetailAsync(databaseGuid);

            // Assert
            //vastupidist loogikat tuleb kasutada
            Assert.NotEqual(wrongGuid, databaseGuid);
        }

        [Fact]
        public async Task Should_GetByIdRealEstate_WhenReturnEqual()
        {
            //Arrange
            //see guid on andmebaasis juba olemas ankeedi juures
            Guid databaseGuid = Guid.Parse("d61e8ffa-9336-441b-af2d-4dcd15df0969");
            //kui vajutad nupule, siis see guid saadetakse andmebaasi, mida võrreldakse
            Guid guid = Guid.Parse("d61e8ffa-9336-441b-af2d-4dcd15df0969");

            //act
            await Svc<IRealEstateServices>().DetailAsync(guid);

            //Assert
            Assert.Equal(databaseGuid, guid);

        }

        [Fact]
        public async Task Should_DeleteByIdRealEstate_WhenDeleteRealEstate()
        {
            //Arrange
            RealEstateDto dto = MockRealEstateData();

            //Act
            var AddRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var deleteRealEstate = await Svc<IRealEstateServices>().Delete((Guid)AddRealEstate.Id);

            //Assert
            //võrdlen Id-sid, kas kasutasin selle ära, mis oli andmebaasis
            Assert.Equal(AddRealEstate.Id, deleteRealEstate.Id);
        }

        //mul on kaks ankeeti loodud ja ühe kustutan ära 
        //assertis võrdlen, kas need kaks on ühesugused
        [Fact]
        public async Task ShouldNot_DeleteByIdRealEstate_WhenDidNotDeleteRealEstate()
        {
            //Arrange
            RealEstateDto dto = MockRealEstateData();

            var addRealEstate1 = await Svc<IRealEstateServices>().Create(dto);
            var addRealEstate2 = await Svc<IRealEstateServices>().Create(dto);

            //Act
            var result = await Svc<IRealEstateServices>().Delete((Guid)addRealEstate2.Id);

            //Assert
            Assert.NotEqual(addRealEstate1.Id, result.Id);
        }

        //uuendab andmeid
        [Fact]
        public async Task Should_UpdateRealEstate_WhenUpdateData()
        {
            //Arrange
            var guid = new Guid("d61e8ffa-9336-441b-af2d-4dcd15df0969");

            RealEstateDto dto = MockRealEstateData();

            RealEstateDto domain = new();
            domain.Id = guid;
            domain.Area = 200.0;
            domain.Address = "UpdateLocation";
            domain.BuildingType = "Villa";
            domain.CreatedAt = DateTime.UtcNow;
            domain.ModifiedAt = DateTime.UtcNow;

            //Act
            await Svc<IRealEstateServices>().Update(dto);

            //Assert, 5tk teha

            Assert.Equal(domain.Id, guid);
            Assert.NotEqual(dto.Area, domain.Area);
            Assert.NotEqual(dto.RoomNumber, domain.RoomNumber);
            //võrrelda RoomNumber'it ja kasutada DoesNotMatch
            //DoesNotMatch tahab string andmetüüpe
            Assert.DoesNotMatch(dto.RoomNumber.ToString(), domain.RoomNumber.ToString());
            Assert.DoesNotMatch(dto.Address, domain.Address);

        }
        //[Fact]
        public async Task Should_UpdateRealEstate_WhenUpdateDataVersion2()
        {
            //tuleb kasutada MockRealEstateDataUpdate ja MockRealEstateData2
            RealEstateDto dto = MockRealEstateData2();
            RealEstateDto Updatedto = MockRealEstateDataUpdate();

            //Act
            var createRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var result = await Svc<IRealEstateServices>().Update(dto);

            //Assert
            Assert.DoesNotMatch(createRealEstate.Address, result.Address);
            Assert.NotEqual(createRealEstate.ModifiedAt, result.ModifiedAt);
        }


        //iseseisev töö

        //kasutame ankeeti kus kõik andmed on null ja
        //tuleb kasutada create'i ja update'i
        //ei tööta hetkel
        [Fact]
        public async Task Should_CreateUpdateDeleteRealEstate()
        {
            var guid = Guid.NewGuid();

            //Arrange
            RealEstateDto dto = new()
            {
                Id = guid,
                Area = 100,
                Address = "Test location1",
                RoomNumber = 1,
                BuildingType = "house1",
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow,
            };

            RealEstateDto dto2 = new();

            dto2.Area = 200;
            dto2.Address = "Test location2";
            dto2.RoomNumber = 2;
            dto2.BuildingType = "house2";
            dto2.CreatedAt = DateTime.UtcNow;
            dto2.ModifiedAt = DateTime.UtcNow;

            //Act
            var addRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var UpdateRealEstate = await Svc<IRealEstateServices>().Update(dto2);
            var result = await Svc<IRealEstateServices>().Delete((Guid)UpdateRealEstate.Id);

            //Assert
            Assert.NotEqual(addRealEstate, UpdateRealEstate);
            //Assert.Null(result);
        }

        //õpetaja variant iseseisvast tööst 
        [Fact]
        public async Task ShouldNot_UpdateRealEstate_WhenDidNotUpdateData()
        {
            //arrange
            //kasutate MockRealEstateData meetodit, kus on andmed
            //tuleb kasutada Create meetodit, et andmed luua
            RealEstateDto dto = MockRealEstateData();
            RealEstateDto nullDto = MockNullRealEstateData();

            //tuleb teha uus meetod nimega MockNullRealEstateData(),
            //kus on tühjad andmed e null või ""
            var createRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var result = await Svc<IRealEstateServices>().Update(nullDto);

            //assert
            //toimub võrdlemine, et andmed ei ole võrdsed
            Assert.NotEqual(createRealEstate.Id, result.Id);
            Assert.NotEqual(createRealEstate.Address, result.Address);
        }

        [Fact]
        public async Task ShouldCreateData_CreateRealEstateWithNegativeArea_WhenAreaIdnegative()
        {
            //arrange - paika panemine
            RealEstateDto dto = MockRealEstateNegativeAreaData();

            //act - tegevus
            var result = await Svc<IRealEstateServices>().Create(dto);

            //assert - kinnitamine
            //kontrollime, et kas loodud kinnisvara objékt aksepteerib
            //negatiivset pindala
            Assert.NotNull(result);

        }


        //test kontrollib, et kas realestate kustutamisel kauob
        //ankeet süsteemist
        //tuleb kasutada Assertis Equal ja null

        [Fact]
        public async Task Should_RemoveRealEstateFromDatabase_WhenDelete()
        {
            // Arrange - paika panemine
            RealEstateDto dto = MockRealEstateData();

            // Act - tegevus
            var createdRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var deleteRealEstate = await Svc<IRealEstateServices>().Delete((Guid)createdRealEstate.Id);

            var result = await Svc<IRealEstateServices>().DetailAsync((Guid)createdRealEstate.Id);

            // Assert - kinnitamine
            Assert.Equal(createdRealEstate.Id, deleteRealEstate.Id);
            Assert.Null(result);
        }

        //test kontrollib, et realEstate roomNumber-i uuendamisel muutuks see DB-s ära
        [Fact]
        public async Task Should_UpdateRealEstateRoomNumber_WhenUpdateNr()
        {
            // Arrange - paika panemine
            RealEstateDto dto = MockRealEstateData();
            var createdRealEstate = await Svc<IRealEstateServices>().Create(dto);

            //loo täiesti uus DTO uuendamiseks, kus tracking viga ei teki
            RealEstateDto updateDto = MockRealEstateDataUpdate();
            //uuendame ainult roomNumber muutjat

            // Act - tegevus
            updateDto.RoomNumber = 10;
            //kasutame Create'i, e vältida viga
            var result = await Svc<IRealEstateServices>().Update(updateDto);

            // Assert - kinnitamine
            //kuidas teha Assert'is niimoodi, et kas uuendas tubade arvu nr 10 peale
            Assert.Equal(10, result.RoomNumber);
            Assert.NotEqual(createdRealEstate.RoomNumber, result.RoomNumber);
        }


        //kontrollimine, kas ModifiedAt muutub peale uuendamist
        [Fact]
        public async Task Should_UpdateModifiedAt_WhenUpdateData()
        {
            //arrange
            var create = await Svc<IRealEstateServices>().Create(MockRealEstateData());

            //act
            var update = await Svc<IRealEstateServices>().Update(MockRealEstateData2());

            //assert
            Assert.NotEqual(create.ModifiedAt, update.ModifiedAt);
        }

        //Tunni lõpus pidi iseseisvalt tegema testi, mis vastaks tingimustele:
        //Kasuta Assert.NotNull ja Assert.Null, et kontrollida, kas objekt leiti.
        //Kasuta Assert.Equal, et kontrollida oodatud väärtusi.
        //Kasuta Assert.NotEqual, et kontrollida, et väärtus muutus.
        //Kasuta Assert.ThrowsAsync, kui teenus peab vigase sisendi korral erindi viskama.
        //Kasuta Assert.InRange, kui väärtus peab jääma lubatud vahemikku.

        //[Fact]
        //public async Task ShouldNot_CreateRealEstate_WhenRequiredDataIsNull()
        //{
        //    // Arrange
        //    RealEstateDto dto = new()
        //    {
        //        Area = 50,
        //        Address = null,
        //        RoomNumber = 1,
        //        BuildingType = null,
        //    };
        //    await Assert.ThrowsAsync<DbUpdateException>(async () =>
        //    await Svc<IRealEstateServices>().Create(dto));
        //}

        [Fact]
        public async Task Should_CreateRealEstate_WhenAreaIsInRange()
        {
            // Arrange
            RealEstateDto dto = MockRealEstateData();

            // Act
            var result = await Svc<IRealEstateServices>().Create(dto);

            // Assert
            Assert.InRange(result.Area.Value, 1, 1000);
        }

        //teha test, kus kogu ankeedis on väärtused null ja lisada see andmebaasi
        //NotNull
        [Fact]
        public async Task ShouldAddData_AddEmptyRealEstate()
        {
            // Arrange
            RealEstateDto dto = MockNullRealEstateData();

            // Act
            var result = await Svc<IRealEstateServices>().Create(dto);

            // Assert
            Assert.NotNull(result);
        }

        //test kus alguses tehakse create ja siis detailAsync
        [Fact]
        public async Task Should_ReturnRealEstate_WhenCorrectDataDetailAsync()
        {
            //arrange
            var dto = MockRealEstateData();

            //act
            var create = await Svc<IRealEstateServices>().Create(dto);
            var detail = await Svc<IRealEstateServices>().DetailAsync((Guid)create.Id);

            //assert
            Assert.NotNull(detail);
            Assert.Equal(create.Id, detail.Id);
            Assert.Equal(create.Area, detail.Area);
            Assert.Equal(create.Address, detail.Address);
            Assert.Equal(create.RoomNumber, detail.RoomNumber);
            Assert.Equal(create.BuildingType, detail.BuildingType);
        }

        [Fact]
        public async Task Should_AddValidRealEstate_WhenDataIsValid_WhenDataIsValid()
        {
            //tuleb testida IsType
            var dto = MockRealEstateData();

            //act
            var create = await Svc<IRealEstateServices>().Create(dto);

            //assert
            Assert.IsType<int>(create.RoomNumber);
            Assert.IsType<string>(create.Address);
            Assert.IsType<DateTime>(create.CreatedAt);
        }

        [Fact]
        public async Task Should_DeleteRelatedImages_WhendeleteRealEstate()
        {
            //arrange
            //üks Mockdata
            //ankeediga on vaja ühendada pildid

            //arrange
            var dto = MockRealEstateData();
            var created = await Svc<IRealEstateServices>().Create(dto);

            var db = Svc<ShopTARpe25Context>();
            db.FileToDatabases.Add(new FileToDatabase
            {
                Id = Guid.NewGuid(),
                RealEstateId = created.Id,
                ImageTitle = "kitten.jpg",
                ImageData = new byte[] { 1, 2, 3, 4 }
            });
            db.FileToDatabases.Add(new FileToDatabase
            {
                Id = Guid.NewGuid(),
                RealEstateId = created.Id,
                ImageTitle = "livingRoom.jpg",
                ImageData = new byte[] { 5, 6, 7, 8 }
            });
            await db.SaveChangesAsync();

            //act
            await Svc<IRealEstateServices>().Delete((Guid)created.Id);

            //assert
            var leftovers = db.FileToDatabases
                .Where(x => x.RealEstateId == created.Id)
                .ToList();

            Assert.Empty(leftovers);

        }

        //kasutada Theory, kaks inline data't: Tartu, 2; Tallinn, 4;
        //Should_NotFindRealEstate_AfterDelete
        //teooria
        [Theory]
        [InlineData("Tartu", 2)]
        [InlineData("Tallinn", 4)]

        public async Task Should_NotFindRealEstate_AfterDelete(
            string address, //Tartu, Tallinn; ...
            int roomNumber) //roomnumber 2; 4; ...
        {
            //arrange
            var created = await Svc<IRealEstateServices>().Create(
                new RealEstateDto
                {
                    Area = 75.0,
                    RoomNumber = roomNumber,
                    Address = address,
                    BuildingType = "House"
                });

            //act
            await Svc<IRealEstateServices>().Delete((Guid)created.Id);

            var result = await Svc<IRealEstateServices>().DetailAsync((Guid)created.Id);

            Assert.Null(result);
        }


        //kasutada Theory
        //uuendamisel salvestatakse uued väärtused
        [Theory]
        [InlineData("Pärnu", 2, 90.0)]
        [InlineData("Viljandi", 4, 140.0)] //Area(mitu ruutmeetrit)
        public async Task Should_UpdateRealEstate_WithNewValues(
            string Newaddress, // Tartu, Tallinn; ...
            int NewroomNumber, //roomnumber 2; 4; ...
            double NewArea) // Ruutmeetrites, mitu ruutmeetrit seal on
        {
            //arrange
            var created = await Svc<IRealEstateServices>().Create(
                new RealEstateDto
                {
                    Area = 77.0,
                    RoomNumber = 1,
                    Address = "Tallinn",
                    BuildingType = "Apartment",
                });

            var updateDto = new RealEstateDto
            {
                //Id = created.Id,
                Area = NewArea,
                RoomNumber = NewroomNumber,
                Address = Newaddress,
                BuildingType = "House",
                CreatedAt = created.CreatedAt,
            };

            //act
            var update = await Svc<IRealEstateServices>().Update(updateDto);

            //assert
            //Assert.Equal(created.Id, update.Id);
            Assert.Equal(Newaddress, update.Address);
            Assert.Equal(NewroomNumber, update.RoomNumber);
            Assert.Equal(NewArea, update.Area);
        }

        //kustutamisel tagastatakse kustutatud kinnisvara
        //milleks Theory testi on vaja?
        //selleks, et mitut andme rida korraga testida
        [Theory]
        [InlineData("Haapsalu", 2)]
        [InlineData("Rakvere", 4)]
        public async Task Should_ReturmDeletedRealEstate_WhenDeleteById(
        string address, // Tartu, Tallinn; ...
        int roomNumber) //roomnumber 2; 4; ...
        {
            //arrage
            var created = await Svc<IRealEstateServices>().Create(
               new RealEstateDto
               {
                   Area = 78.0,
                   RoomNumber = roomNumber,
                   Address = address,
                   BuildingType = "House",
               });

            var deleted = await Svc<IRealEstateServices>().Delete((Guid)created.Id);

            Assert.NotNull(deleted);
            Assert.Equal(created.Id, deleted.Id);
            Assert.Equal(address, deleted.Address);
            Assert.Equal(roomNumber, deleted.RoomNumber);
        }

        //see loob kinnisvara, leiab selle, uuendab välju, kontrollib muutunud väärtusi
        //ning kustutab objekti
        [Theory]
        [InlineData("Tallinn", "Pärnu", 2, 4, 65.0, 120.0)]
        [InlineData("Tatru", "Viljandi", 3, 5, 80.0, 145.0)]
        [InlineData("Rakvere", "Haapsalu", 1, 2, 45.0, 70.0)]
        public async Task Should_CreateFindUpdateDeleteRealEstate(
        string address, // Tartu, Tallinn; ...
        string Newaddress,
        int roomNumber, //roomnumber 2; 4; ...
        int NewroomNumber,
        double Area, // Ruutmeetrites, mitu ruutmeetrit seal on
        double NewArea)
        {
            var service = Svc<IRealEstateServices>();
            var dto = new RealEstateDto
            {
                Area = Area,
                RoomNumber = roomNumber,
                Address = address,
                BuildingType = "House"
            };

            //act
            var created = await Svc<IRealEstateServices>().Create(dto); 
            var found = await service.DetailAsync((Guid)created.Id);

            Assert.NotNull(found);

            var updateDto = new RealEstateDto
            {
                Id = found.Id,
                Address = Newaddress,
                RoomNumber = NewroomNumber,
                Area = NewArea,
                BuildingType = found.BuildingType
            };

            //uuendame ja uue objekti leidmine
            var updated = await Svc<IRealEstateServices>().Update(updateDto);
            var foundAfterUpdate = await Svc<IRealEstateServices>().DetailAsync((Guid)created.Id);


            //kustutab objekti ja proovime uuesti seda leida
            var delete = await Svc<IRealEstateServices>().Delete((Guid)created.Id);
            var foundAfterDelete = await Svc<IRealEstateServices>().DetailAsync((Guid)created.Id);

            //Assert loomine ja leidmine(6)
            Assert.NotNull(created);
            Assert.NotNull(found);

            Assert.Equal(created.Id, found.Id);
            Assert.Equal(address, found.Address);
            Assert.Equal(roomNumber, found.RoomNumber);
            Assert.Equal(Area, found.Area);

            //Assert uuendamine(8)
            Assert.NotNull(updated);
            Assert.Equal(created.Id, updated.Id);

            Assert.NotEqual(address, updated.Address);
            Assert.Equal(Newaddress, updated.Address);

            Assert.NotEqual(roomNumber, updated.RoomNumber);
            Assert.Equal(NewroomNumber, updated.RoomNumber);

            Assert.Equal(Area, updated.Area);
            Assert.InRange(updated.RoomNumber, 1, 20);

            //Assert uuesti DB-st lugemine, et vaadata andmete lugemist(4)
            Assert.NotNull(foundAfterUpdate);
            Assert.Equal(Newaddress, foundAfterUpdate.Address);
            Assert.Equal(NewroomNumber, foundAfterUpdate.RoomNumber);
            Assert.Equal(NewArea, foundAfterUpdate.Area);

            //Asset kustutamine(3)
            Assert.NotNull(delete);
            Assert.Equal(created.Id, delete.Id);
            Assert.Null(foundAfterDelete);

        }

        private RealEstateDto MockRealEstateData()
        {
            return new RealEstateDto
            {
                Area = 88.65,
                Address = "TestAadress",
                RoomNumber = 1,
                BuildingType = "TestBuildingType",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }

        private RealEstateDto MockRealEstateData2()
        {
            return new RealEstateDto
            {
                Area = 120.00,
                Address = "Sample Address",
                RoomNumber = 8,
                BuildingType = "House",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }

        private RealEstateDto MockRealEstateDataUpdate()
        {
            return new RealEstateDto
            {
                Area = 100.00,
                Address = "Woodland",
                RoomNumber = 2,
                BuildingType = "Hideout",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }

        private RealEstateDto MockNullRealEstateData()
        {
            return new RealEstateDto
            {
                Area = null,
                Address = null,
                RoomNumber = 0,
                BuildingType = null,
                CreatedAt = null,
                ModifiedAt = null
            };
        }

        private RealEstateDto MockRealEstateNegativeAreaData()
        {
            return new RealEstateDto
            {
                Area = -55,
                Address = "Woodland",
                RoomNumber = 2,
                BuildingType = "Hideout",
                CreatedAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }

    }
}
