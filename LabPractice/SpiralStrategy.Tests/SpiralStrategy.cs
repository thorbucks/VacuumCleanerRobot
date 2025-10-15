using NUnit.Framework;
using RobotCleaner;

namespace RobotCleaner.Tests
{
    [TestFixture]
    public class SpiralStrategyTests
    {
    private Map? _map;
    private Robot? _robot;
    private SpiralStrategy? _strategy;

        [SetUp]
        public void SetUp()
        {
            int width = 5;
            int height = 5;
            _map = new Map(width, height);
            _strategy = new SpiralStrategy();
            _robot = new Robot(_map, _strategy);
            _robot.X = 2;
            _robot.Y = 2;
        }

        [Test]
        public void TestSpiralCleansCenter()
        {
            int targetX = _robot!.X + 1;
            int targetY = _robot.Y;
            _map!.AddDirt(targetX, targetY);

            _robot.StartCleaning();

            Assert.That(_map.IsDirt(targetX, targetY), Is.False, "SpiralStrategy should clean the first visited cell");
        }
    }
}