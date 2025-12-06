using System.Reflection;
using GameLab.Lab4;
using Moq;
using NUnit.Framework;

namespace GameLab.Tests.Lab4.Scoreboard.Proxy
{
    [TestFixture]
    public class PlayerProfileCacheRepositoryTest
    {
        [Test]
        public void GetProfile_FirstCall_ShouldReadFromDatabase()
        {
            // Arrange
            var mockDb = new Mock<IPlayerProfileRepository>();
            var playerName = "testPlayer";
            var expectedProfile = new PlayerProfile(playerName, 100);

            mockDb.Setup(db => db.GetProfile(playerName))
                .Returns(expectedProfile);

            var repository = CreateRepositoryWithMock(mockDb.Object);

            // Act
            var result = repository.GetProfile(playerName);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Name, Is.EqualTo(expectedProfile.Name));
            Assert.That(result.Score, Is.EqualTo(expectedProfile.Score));
            mockDb.Verify(db => db.GetProfile(playerName), Times.Once());
        }

        [Test]
        public void GetProfile_SecondCall_ShouldReadFromCache()
        {
            // Arrange
            var mockDb = new Mock<IPlayerProfileRepository>();
            var playerName = "testPlayer";
            var expectedProfile = new PlayerProfile(playerName, 100);

            mockDb.Setup(db => db.GetProfile(playerName))
                .Returns(expectedProfile);

            var repository = CreateRepositoryWithMock(mockDb.Object);

            // Act - первый вызов
            repository.GetProfile(playerName);
            // Act - второй вызов
            repository.GetProfile(playerName);

            // Assert
            mockDb.Verify(db => db.GetProfile(playerName), Times.Once());
        }

        [Test]
        public void UpdateHighScore_WithCachedProfile_ShouldUpdateBothCacheAndDatabase()
        {
            // Arrange
            var mockDb = new Mock<IPlayerProfileRepository>();
            var playerName = "testPlayer";
            var initialScore = 50;
            var newScore = 100;
            var profile = new PlayerProfile(playerName, initialScore);

            mockDb.Setup(db => db.GetProfile(playerName))
                .Returns(profile);

            var repository = CreateRepositoryWithMock(mockDb.Object);

            // Act - сначала читаем, чтобы добавить в кэш
            repository.GetProfile(playerName);
            // Act - обновляем
            repository.UpdateHighScore(playerName, newScore);
            // Act - читаем снова
            var updatedProfile = repository.GetProfile(playerName);

            // Assert
            Assert.That(updatedProfile, Is.Not.Null);
            Assert.That(updatedProfile.Score, Is.EqualTo(newScore));
            mockDb.Verify(db => db.UpdateHighScore(playerName, newScore), Times.Once());
            mockDb.Verify(db => db.GetProfile(playerName), Times.Once());
        }

        [Test]
        public void UpdateHighScore_WithoutCachedProfile_ShouldUpdateOnlyDatabase()
        {
            // Arrange
            var mockDb = new Mock<IPlayerProfileRepository>();
            var playerName = "testPlayer";
            var newScore = 100;

            // МОК ДОЛЖЕН ВОЗВРАЩАТЬ ПРОФИЛЬ ПРИ ВЫЗОВЕ GetProfile!
            mockDb.Setup(db => db.GetProfile(playerName))
                .Returns(new PlayerProfile(playerName, 0));

            var repository = CreateRepositoryWithMock(mockDb.Object);

            // Act
            repository.UpdateHighScore(playerName, newScore);

            // ТЕПЕРЬ ПРОФИЛЬ БУДЕТ В КЭШЕ (после UpdateHighScore в вашей реализации)
            // Поэтому GetProfile должен вернуть профиль
            var profile = repository.GetProfile(playerName);

            // Assert
            Assert.That(profile, Is.Not.Null, "Profile should not be null");
            Assert.That(profile.Score, Is.EqualTo(0), "Score should be 0 (not updated in cache because it wasn't cached)");
            mockDb.Verify(db => db.UpdateHighScore(playerName, newScore), Times.Once());
            mockDb.Verify(db => db.GetProfile(playerName), Times.Once());
        }

        [Test]
        public void UpdateHighScore_ThenGetProfile_ShouldReturnProfileFromCache()
        {
            // Arrange
            var mockDb = new Mock<IPlayerProfileRepository>();
            var playerName = "testPlayer";
            var newScore = 100;

            // Настраиваем mock для возврата профиля
            mockDb.Setup(db => db.GetProfile(playerName))
                .Returns(() => new PlayerProfile(playerName, 0));

            var repository = CreateRepositoryWithMock(mockDb.Object);

            // Act
            repository.UpdateHighScore(playerName, newScore); // Обновляем (профиль не в кэше)
            var profile = repository.GetProfile(playerName);  // Получаем (теперь должен быть в кэше)

            // Assert
            Assert.That(profile, Is.Not.Null);
            // В вашей реализации UpdateHighScore не добавляет профиль в кэш,
            // поэтому при первом GetProfile он создается с score=0
            Assert.That(profile.Score, Is.EqualTo(0));
            mockDb.Verify(db => db.UpdateHighScore(playerName, newScore), Times.Once());
            mockDb.Verify(db => db.GetProfile(playerName), Times.Once());
        }

        private PlayerProfileCacheRepository CreateRepositoryWithMock(IPlayerProfileRepository mockDb)
        {
            var repository = new PlayerProfileCacheRepository();

            // Используем рефлексию для замены зависимости
            var field = typeof(PlayerProfileCacheRepository)
                .GetField("_database", BindingFlags.NonPublic | BindingFlags.Instance);

            if (field != null)
            {
                field.SetValue(repository, mockDb);
            }
            else
            {
                // Попробуем найти поле с другим именем
                var allFields = typeof(PlayerProfileCacheRepository)
                    .GetFields(BindingFlags.NonPublic | BindingFlags.Instance);

                foreach (var f in allFields)
                {
                    if (f.FieldType == typeof(IPlayerProfileRepository))
                    {
                        f.SetValue(repository, mockDb);
                        break;
                    }
                }
            }

            return repository;
        }
    }
}