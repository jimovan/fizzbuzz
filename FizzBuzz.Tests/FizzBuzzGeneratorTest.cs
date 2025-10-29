using FizzBuzz.Game;

namespace FizzBuzz.Tests
{
    public class FizzBuzzGeneratorTest
    {
        [Theory]
        [InlineData(1, "1")]
        [InlineData(2, "2")]
        public void NormalNumberTest(int num, string expected)
        {
            var result = FizzBuzzGenerator.CheckResult(num);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(3)]
        [InlineData(6)]
        public void FizzTest(int num)
        {
            var result = FizzBuzzGenerator.CheckResult(num);

            Assert.Equal("Fizz", result);
        }

        [Theory]
        [InlineData(5)]
        [InlineData(10)]
        public void BuzzTest(int num)
        {
            var result = FizzBuzzGenerator.CheckResult(num);

            Assert.Equal("Buzz", result);
        }

        [Theory]
        [InlineData(15)]
        [InlineData(30)]
        public void FizzBuzzTest(int num)
        {
            var result = FizzBuzzGenerator.CheckResult(num);

            Assert.Equal("FizzBuzz", result);
        }
    }
}