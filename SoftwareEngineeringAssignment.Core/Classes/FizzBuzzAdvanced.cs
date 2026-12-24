using System.Text;

namespace SoftwareEngineeringAssignment.Core.Classes
{
    public class FizzBuzzAdvanced
    {
        private readonly int _minLimit;
        private readonly int _maxLimit;
        public FizzBuzzAdvanced(int minLimit = 1, int maxLimit = 100)
        {
            if (minLimit > maxLimit)
                throw new ArgumentException("Min limit cannot be greater than max limit.");

            _minLimit = minLimit;
            _maxLimit = maxLimit;
        }

        public string GetOutput(int number)
        {
            if (number < _minLimit || number > _maxLimit)
                throw new ArgumentOutOfRangeException(nameof(number));

            if (number == 0)
                return "Zero";

            var result = new StringBuilder();

            if (number % 3 == 0 || number.ToString().Contains('3'))
                result.Append("Fizz");

            if (number % 5 == 0 || number.ToString().Contains('5'))
                result.Append("Buzz");

            if (number % 7 == 0)
                result.Append("Bang");

            if (result.Length == 0)
                return number % 2 == 0 ? $"Even:{number}" : number.ToString();

            return result.ToString() == "FizzBuzzBang" ? "JACKPOT" : result.ToString();
        }
    }
}
