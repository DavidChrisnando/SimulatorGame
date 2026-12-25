using NUnit.Framework;

namespace HotelJuragan.Tests
{
    public sealed class LoopTests
    {
        [Test]
        public void ALoopThatNeverEndsFailsWithItsLine()
        {
            int rounds = 0;
            var problem = Assert.Throws<AssertionException>(() =>
            {
                while (Loop.Goes(true)) rounds++;
            });
            Assert.AreEqual(Loop.MostRounds, rounds);
            StringAssert.Contains("LoopTests.cs", problem.Message);
        }

        [Test]
        public void AFinishedLoopStartsCountingAgain()
        {
            for (int time = 0; time < 3; time++)
            {
                int rounds = 0;
                while (Loop.Goes(rounds < Loop.MostRounds / 2)) rounds++;
                Assert.AreEqual(Loop.MostRounds / 2, rounds);
            }
        }
    }
}
