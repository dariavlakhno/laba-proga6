using NUnit.Framework;
using GameLab.Lab3;

namespace GameLab.Tests.Lab3
{
    [TestFixture]
    public class GameLoggerTest
    {
        [Test]
        public void Instance_ShouldReturnSameObject()
        {
            // Arrange
            var first = GameLogger.Instance;
            var second = GameLogger.Instance;

            // Act & Assert
            Assert.That(first, Is.SameAs(second));
        }

        [Test]
        public void Instance_ShouldNotBeNull()
        {
            // Arrange & Act
            var instance = GameLogger.Instance;

            // Assert
            Assert.That(instance, Is.Not.Null);
        }

        [Test]
        public void Instance_ShouldBeThreadSafe()
        {
            // Arrange
            const int threadCount = 10;
            var instances = new GameLogger[threadCount];
            var threads = new System.Threading.Thread[threadCount];

            // Act
            for (int i = 0; i < threadCount; i++)
            {
                int index = i;
                threads[i] = new System.Threading.Thread(() =>
                {
                    instances[index] = GameLogger.Instance;
                });
                threads[i].Start();
            }

            foreach (var thread in threads)
            {
                thread.Join();
            }

            // Assert - все экземпляры должны быть одинаковыми
            var firstInstance = instances[0];
            for (int i = 1; i < threadCount; i++)
            {
                Assert.That(instances[i], Is.SameAs(firstInstance));
            }
        }
    }
}