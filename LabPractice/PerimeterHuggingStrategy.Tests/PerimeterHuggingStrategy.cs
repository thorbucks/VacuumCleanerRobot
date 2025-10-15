using NUnit.Framework;
using RobotCleaner;

namespace RobotCleaner.Tests
{
    [TestFixture]
    public class PerimeterHuggerStrategyTests
    {
        private Map _map;
        private Robot _robot;
        private PerimeterHuggerStrategy _strategy;

        [SetUp]
        public void SetUp()
        {
            int width = 5;
            int height = 5;
            _map = new Map(width, height);
            _strategy = new PerimeterHuggerStrategy();
            _robot = new Robot(_map, _strategy);
            _robot.X = 0;
            _robot.Y = 0;
        }

        [Test]
        public void TestPerimeterCleaning()
        {

            _map.AddDirt(0, 0);   // top-left
            _map.AddDirt(0, 4);   // top-right
            _map.AddDirt(4, 0);   // bottom-left
            _map.AddDirt(4, 4);   // bottom-right

            _robot.StartCleaning();

            Assert.That(_map.IsDirt(0, 0), Is.False);  
            Assert.That(_map.IsDirt(0, 4), Is.False);  
            Assert.That(_map.IsDirt(4, 0), Is.False);
            Assert.That(_map.IsDirt(4, 4), Is.False);
        }
    }
}
