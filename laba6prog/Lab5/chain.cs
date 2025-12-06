using GameLab.Lab5;
using Moq;
using NUnit.Framework;

namespace GameLab.Tests.Lab5.Chain
{
    [TestFixture]
    public class DamageHandlerTest
    {
        // Создаем неабстрактный класс для тестирования
        private class TestDamageHandler : AbstractDamageHandler
        {
            // Простая реализация для тестирования базовой логики
            public override int Handle(int damage)
            {
                return base.Handle(damage);
            }
        }

        [Test]
        public void AbstractDamageHandler_WithoutNext_ShouldReturnSameDamage()
        {
            // Arrange - используем наш тестовый класс вместо абстрактного
            var handler = new TestDamageHandler();
            int damage = 100;

            // Act
            var result = handler.Handle(damage);

            // Assert
            Assert.That(result, Is.EqualTo(damage));
        }

        [Test]
        public void AbstractDamageHandler_WithNext_ShouldCallNextHandler()
        {
            // Arrange
            var handler = new TestDamageHandler();
            var nextHandler = new Mock<AbstractDamageHandler>();
            int damage = 100;
            int expectedResult = 50;

            nextHandler.Setup(h => h.Handle(damage))
                .Returns(expectedResult);

            handler.SetNext(nextHandler.Object);

            // Act
            var result = handler.Handle(damage);

            // Assert
            Assert.That(result, Is.EqualTo(expectedResult));
            nextHandler.Verify(h => h.Handle(damage), Times.Once());
        }

        [Test]
        public void InvulnerabilityDamageHandler_ShouldAlwaysReturnZero()
        {
            // Arrange
            var handler = new InvulnerabilityDamageHandler();

            // Act & Assert
            Assert.That(handler.Handle(100), Is.EqualTo(0));
            Assert.That(handler.Handle(1000), Is.EqualTo(0));
            Assert.That(handler.Handle(0), Is.EqualTo(0));
        }

        [Test]
        public void BarrierDamageHandler_WithSufficientHealth_ShouldAbsorbAllDamage()
        {
            // Arrange
            int barrierHealth = 100;
            var handler = new BarrierDamageHandler(barrierHealth);
            int damage = 50;

            // Act
            var result = handler.Handle(damage);

            // Assert
            Assert.That(result, Is.EqualTo(0));
        }

        [Test]
        public void BarrierDamageHandler_WithInsufficientHealth_ShouldPassRemainingDamage()
        {
            // Arrange
            int barrierHealth = 100;
            var handler = new BarrierDamageHandler(barrierHealth);
            int damage = 150;

            // Act
            var result = handler.Handle(damage);

            // Assert
            Assert.That(result, Is.EqualTo(50)); // 150 - 100 = 50
        }

        [Test]
        public void BarrierDamageHandler_ShouldDepleteHealthOverTime()
        {
            // Arrange
            int barrierHealth = 100;
            var handler = new BarrierDamageHandler(barrierHealth);

            // Act & Assert
            Assert.That(handler.Handle(30), Is.EqualTo(0)); // Осталось 70
            Assert.That(handler.Handle(30), Is.EqualTo(0)); // Осталось 40
            Assert.That(handler.Handle(30), Is.EqualTo(0)); // Осталось 10
            Assert.That(handler.Handle(30), Is.EqualTo(20)); // 30 - 10 = 20
        }

        [Test]
        public void BuffDebuffDamageHandler_Buff_ShouldReduceDamage()
        {
            // Arrange
            float multiplier = 0.5f;
            var handler = new BuffDebuffDamageHandler(multiplier);
            int damage = 100;

            // Act
            var result = handler.Handle(damage);

            // Assert
            Assert.That(result, Is.EqualTo(50)); // 100 * 0.5 = 50
        }

        [Test]
        public void BuffDebuffDamageHandler_Debuff_ShouldIncreaseDamage()
        {
            // Arrange
            float multiplier = 1.5f;
            var handler = new BuffDebuffDamageHandler(multiplier);
            int damage = 100;

            // Act
            var result = handler.Handle(damage);

            // Assert
            Assert.That(result, Is.EqualTo(150)); // 100 * 1.5 = 150
        }

        [Test]
        public void Chain_ShouldProcessDamageSequentially()
        {
            // Arrange - создаем цепочку: барьер -> бафф
            int barrierHealth = 100;
            float buffMultiplier = 0.5f;

            var barrier = new BarrierDamageHandler(barrierHealth);
            var buff = new BuffDebuffDamageHandler(buffMultiplier);

            barrier.SetNext(buff);

            int damage = 150; // 150 проходит через барьер, остается 50, затем умножается на 0.5 = 25

            // Act
            var result = barrier.Handle(damage);

            // Assert
            Assert.That(result, Is.EqualTo(25));
        }

        [Test]
        public void Chain_WithInvulnerability_ShouldStopChain()
        {
            // Arrange
            var invulnerability = new InvulnerabilityDamageHandler();
            var nextHandler = new Mock<AbstractDamageHandler>();

            invulnerability.SetNext(nextHandler.Object);
            int damage = 100;

            // Act
            var result = invulnerability.Handle(damage);

            // Assert
            Assert.That(result, Is.EqualTo(0));
            nextHandler.Verify(h => h.Handle(It.IsAny<int>()), Times.Never());
        }

        [Test]
        public void AbstractDamageHandler_SetNext_ShouldSetNextHandler()
        {
            // Arrange
            var handler = new TestDamageHandler();
            var nextHandler = new TestDamageHandler();

            // Act
            handler.SetNext(nextHandler);

            // Assert - проверяем через рефлексию, что _next установлен
            var field = typeof(AbstractDamageHandler)
                .GetField("_next", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var actualNext = field?.GetValue(handler);
            Assert.That(actualNext, Is.SameAs(nextHandler));
        }
    }
}