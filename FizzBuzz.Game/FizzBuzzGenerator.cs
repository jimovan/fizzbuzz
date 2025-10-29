namespace FizzBuzz.Game
{
    public static class FizzBuzzGenerator
    {
        public static string CheckResult(int i)
        {
            if (i % 15 == 0)
            {
                return "FizzBuzz";
            }
            else if (i % 3 == 0)
            {
                return "Fizz";
            }
            else if (i % 5 == 0)
            {
                return "Buzz";
            }
            else
            {
                return i.ToString();
            }
        }
    }
}