using NUnit.Framework;
using SoftwareEngineeringAssignment.Core.Classes;
using MyStack = SoftwareEngineeringAssignment.Core.Classes.Stack<string>;

namespace SoftwareEngineerinAssignment.Test
{
    [TestFixture]
    public class DemeritPointsCalculatorTests
    {
        private DemeritPointsCalculator _calculator = null;
        

        [SetUp] // Her bir testten önce çalışacak olan Setup metodu -> nesne oluşturmak için birebir.
        public void Setup()
        {
            _calculator = new DemeritPointsCalculator();
        }


        // Non-ArgumentOutOfRangeException Cases
        [TestCase(0, 0)]
        [TestCase(65, 0)]
        [TestCase(66, 0)]
        [TestCase(67, 0)]
        [TestCase(70, 1)]
        [TestCase(75, 2)]
        [TestCase(300, 47)]
        public void CalculateDemeritPoints_ValidSpeed_ReturnsExpectedPoints(int speed, int expectedPoints)
        {
            var result = _calculator.CalculateDemeritPoints(speed);
            Assert.That(result, Is.EqualTo(expectedPoints)); 
        }

        // ArgumentOutOfRangeException
        [TestCase(-1)]
        [TestCase(301)]
        public void CalculateDemeritPoints_SpeedOutOfRange_ThrowsArgumentOutOfRangeException(int speed)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.CalculateDemeritPoints(speed));
        }
    }

    [TestFixture]
    public class FizzBuzzAdvancedTests
    {

        private FizzBuzzAdvanced _fizzBuzz = null;

        [SetUp] // Her bir testten önce çalışacak olan Setup metodu -> nesne oluşturmak için birebir.
        public void Setup()
        {
            _fizzBuzz = new FizzBuzzAdvanced(); // Default minLimit = 1, maxLimit = 100
        }


        [TestCase(10, 5)]
        [TestCase(0, -1)]
        [TestCase(101, 100)]
        public void Constructor_MinGreaterThanMax_ThrowsArgumentException(int min, int max)
        {
            // Act & Assert
            var ex = Assert.Throws<ArgumentException>(() => new FizzBuzzAdvanced(min, max));
            Assert.That(ex.Message, Is.EqualTo("Min limit cannot be greater than max limit."));
        }

        [Test]
        public void Constructor_MinEqualsMax_CreatesInstanceAndAcceptsSingleValue()
        {
            // Arrange
            var fb = new FizzBuzzAdvanced(5, 5); // Bu nesnenin kabul etmesi gereken tek geçerli sayı 5.

            // Act
            var result = fb.GetOutput(5);

            // Assert
            Assert.That(result, Is.EqualTo("Buzz"));
            Assert.Throws<ArgumentOutOfRangeException>(() => fb.GetOutput(4));
            Assert.Throws<ArgumentOutOfRangeException>(() => fb.GetOutput(6));
        }

        [Test]
        public void Constructor_CustomValidLimits_AppliesNewBoundaries()
        {
            // Arrange
            var fb = new FizzBuzzAdvanced(-10, 12);

            // Act & Assert (Yeni sınırların içi geçerli olmalı)
            Assert.That(fb.GetOutput(-10), Is.EqualTo("Buzz"));
            Assert.That(fb.GetOutput(0), Is.EqualTo("Zero"));
            Assert.That(fb.GetOutput(12), Is.EqualTo("Fizz"));

            // Yeni sınırların hemen dışı hata fırlatmalı
            Assert.Throws<ArgumentOutOfRangeException>(() => fb.GetOutput(-11));
            Assert.Throws<ArgumentOutOfRangeException>(() => fb.GetOutput(13));
        }


        [TestCase(-10)]
        [TestCase(0)]
        [TestCase(101)]
        [TestCase(200)]
        public void GetOutput_NumberOutOfDefaultRange_ThrowsArgumentOutOfRangeException(int number)
        {
            // Setup da oluşturduğumuz nesneyi kullanıyoruz (minLimit = 1, maxLimit = 100).
            Assert.Throws<ArgumentOutOfRangeException>(() => _fizzBuzz.GetOutput(number));
        }


        [Test]
        public void GetOutput_NumberIsZeroWithinRange_ReturnsZero()
        {
            // Arrange (0 varsayılan 1-100 aralığında olmadığı için özel aralık gerekir)
            var fb = new FizzBuzzAdvanced(-10, 10);

            // Act
            var result = fb.GetOutput(0);

            // Assert
            Assert.That(result, Is.EqualTo("Zero"));
        }


        // 3' bölünüp Fizz dönenler.
        [TestCase(6)]
        [TestCase(9)]
        [TestCase(12)]
        [TestCase(18)]
        public void GetOutput_DivisibleBy3Only_ReturnsFizz(int number)
        {
            // Act
            var result = _fizzBuzz.GetOutput(number);

            // Assert
            Assert.That(result, Is.EqualTo("Fizz"));
        }

        // 3 rakamını içerip Fizz dönenler.
        [TestCase(13)]
        [TestCase(23)]
        [TestCase(43)]
        public void GetOutput_ContainsDigit3Only_ReturnsFizz(int number)
        {
            // Act
            var result = _fizzBuzz.GetOutput(number);

            // Assert
            Assert.That(result, Is.EqualTo("Fizz"));
        }

        // 5' bölünüp Buzz dönenler.
        [TestCase(10)]
        [TestCase(20)]
        [TestCase(40)]
        [TestCase(100)] // Varsayılan üst sınır testi
        public void GetOutput_DivisibleBy5Only_ReturnsBuzz(int number)
        {
            // Act
            var result = _fizzBuzz.GetOutput(number);

            // Assert
            Assert.That(result, Is.EqualTo("Buzz"));
        }

        // 5 rakamını içerip Buzz dönenler.
        [TestCase(52)]
        [TestCase(58)]
        [TestCase(59)]
        public void GetOutput_ContainsDigit5Only_ReturnsBuzz(int number)
        {
            // Act
            var result = _fizzBuzz.GetOutput(number);

            // Assert
            Assert.That(result, Is.EqualTo("Buzz"));
        }

        // 7'ye bölünüp Bang dönenler.
        [TestCase(7)]
        [TestCase(14)]
        [TestCase(28)]
        [TestCase(49)]
        public void GetOutput_DivisibleBy7Only_ReturnsBang(int number)
        {
            // Act
            var result = _fizzBuzz.GetOutput(number);

            // Assert
            Assert.That(result, Is.EqualTo("Bang"));
        }

        // 2 * 2 = 4 olasılık
        [TestCase(15)] // 3 ve 5'e bölünür
        [TestCase(30)] // 3 ve 5'e bölünür, 3 içerir
        [TestCase(51)] // 3'e bölünür, 5 içerir
        [TestCase(53)] // Hem 3 hem 5 rakamını içerir ikisine de bölünmez
        public void GetOutput_MatchesFizzAndBuzz_ReturnsFizzBuzz(int number)
        {
            // Act
            var result = _fizzBuzz.GetOutput(number);

            // Assert
            Assert.That(result, Is.EqualTo("FizzBuzz"));
        }


        // 1-100 arasında 3'e ve 5'e bölünmeyip 7'ye bölünüp 3'ü içeren bir sayı yok. -> 392
        [TestCase(21)] // 3 ve 7'ye bölünür (TEK sayı)
        [TestCase(42)] // 3 ve 7'ye bölünür (ÇİFT sayı)
        [TestCase(63)] // 3 ve 7'ye bölünür ve 3 içerir
        public void GetOutput_MatchesFizzAndBang_ReturnsFizzBang(int number)
        {
            // Act
            var result = _fizzBuzz.GetOutput(number);

            // Assert
            Assert.That(result, Is.EqualTo("FizzBang"));
        }

        [TestCase(56)] // 5 rakamını içerir ve 7'ye bölünür
        [TestCase(70)] // 5 ve 7'ye bölünür
        public void GetOutput_MatchesBuzzAndBang_ReturnsBuzzBang(int number)
        {
            // Act
            var result = _fizzBuzz.GetOutput(number);

            // Assert
            Assert.That(result, Is.EqualTo("BuzzBang"));
        }

        [Test]
        public void GetOutput_MatchesAllThreeInDefaultRange_ReturnsJackpot()
        {
            // Act (35: '3' içerir -> Fizz, 5'e bölünür -> Buzz, 7'ye bölünür -> Bang)
            var result = _fizzBuzz.GetOutput(35);

            // Assert
            Assert.That(result, Is.EqualTo("JACKPOT"));
        }


        // 3 üne de bölünen ve 5 rakamını içeren.
        [Test]
        public void GetOutput_DivisibleBy3And5And7InCustomRange_ReturnsJackpot()
        {
            // Arrange
            var fb = new FizzBuzzAdvanced(1, 150);

            // Act (105 = 3 * 5 * 7)
            var result = fb.GetOutput(105);

            // Assert
            Assert.That(result, Is.EqualTo("JACKPOT"));
        }


        [TestCase(2, "Even:2")]
        [TestCase(4, "Even:4")]
        [TestCase(8, "Even:8")]
        [TestCase(16, "Even:16")]
        public void GetOutput_NoRuleMatchedAndEven_ReturnsEvenFormattedString(int number, string expected)
        {
            // Act
            var result = _fizzBuzz.GetOutput(number);

            // Assert
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase(1, "1")] // Varsayılan alt sınır testi
        [TestCase(11, "11")]
        [TestCase(17, "17")]
        [TestCase(19, "19")]
        public void GetOutput_NoRuleMatchedAndOdd_ReturnsNumberAsString(int number, string expected)
        {
            // Act
            var result = _fizzBuzz.GetOutput(number);

            // Assert
            Assert.That(result, Is.EqualTo(expected));
        }
    }

    [TestFixture]
    public class StackTests
    {
        private MyStack _stack;

        [SetUp]
        public void Setup()
        {
            // Her testten önce sıfırdan boş bir Stack oluşturur
            _stack = new MyStack();
        }

        [Test]
        public void Count_EmptyStack_ReturnsZero()
        {
            // Assert
            Assert.That(_stack.Count, Is.EqualTo(0));
        }

        [Test]
        public void Push_NullArgument_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => _stack.Push(null));
        }

        [Test]
        public void Push_ValidArgument_AddsObjectToStackAndIncrementsCount()
        {
            // Act
            _stack.Push("a");

            // Assert
            Assert.That(_stack.Count, Is.EqualTo(1));
        }

        [Test]
        public void Push_MultipleValidArguments_IncrementsCountAccordingly()
        {
            // Act
            _stack.Push("a");
            _stack.Push("b");
            _stack.Push("c");

            // Assert
            Assert.That(_stack.Count, Is.EqualTo(3));
        }

        [Test]
        public void Pop_EmptyStack_ThrowsInvalidOperationException()
        {
            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => _stack.Pop());
        }

        [Test]
        public void Pop_StackWithObjects_ReturnsObjectOnTheTop()
        {
            // Arrange
            _stack.Push("a");
            _stack.Push("b");
            _stack.Push("c");

            // Act
            var result = _stack.Pop();

            // Assert (LIFO: Son giren ilk çıkar)
            Assert.That(result, Is.EqualTo("c"));
        }

        // Count doğru çalışıyor mu?
        [Test]
        public void Pop_StackWithObjects_RemovesObjectOnTheTop()
        {
            // Arrange
            _stack.Push("a");
            _stack.Push("b");
            _stack.Push("c");

            // Act
            _stack.Pop();

            // Assert
            Assert.That(_stack.Count, Is.EqualTo(2));
        }

        [Test]
        public void Pop_AllElementsRemoved_FollowsLifoOrderAndBecomesEmpty()
        {
            // Arrange
            _stack.Push("first");
            _stack.Push("second");

            // Act
            var popped1 = _stack.Pop();
            var popped2 = _stack.Pop();

            // Assert
            Assert.That(popped1, Is.EqualTo("second"));
            Assert.That(popped2, Is.EqualTo("first"));
            Assert.That(_stack.Count, Is.EqualTo(0));
            Assert.Throws<InvalidOperationException>(() => _stack.Pop());
        }

        [Test]
        public void Peek_EmptyStack_ThrowsInvalidOperationException()
        {
            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => _stack.Peek());
        }

        [Test]
        public void Peek_StackWithObjects_ReturnsObjectOnTheTop()
        {
            // Arrange
            _stack.Push("a");
            _stack.Push("b");
            _stack.Push("c");

            // Act
            var result = _stack.Peek();

            // Assert
            Assert.That(result, Is.EqualTo("c"));
        }

        [Test]
        public void Peek_StackWithObjects_DoesNotRemoveObjectOnTheTop()
        {
            // Arrange
            _stack.Push("a");
            _stack.Push("b");
            _stack.Push("c");

            // Act
            var firstPeek = _stack.Peek();
            var secondPeek = _stack.Peek();

            // Assert (Count değişmemeli ve üst üste aynı elemanı dönmeli)
            Assert.That(_stack.Count, Is.EqualTo(3));
            Assert.That(secondPeek, Is.EqualTo(firstPeek));
        }

        [Test]
        public void Stack_WithValueTypeInt_WorksCorrectly()
        {
            // Arrange
            var intStack = new SoftwareEngineeringAssignment.Core.Classes.Stack<int>();

            // Act
            intStack.Push(10);
            intStack.Push(20);

            // Assert
            Assert.That(intStack.Peek(), Is.EqualTo(20));
            Assert.That(intStack.Pop(), Is.EqualTo(20));
            Assert.That(intStack.Count, Is.EqualTo(1));
        }
    }
}
