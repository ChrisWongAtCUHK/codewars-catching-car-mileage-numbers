namespace Kata.Tests;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test, Order(1)]
    public void ShouldWorkTest()
    {
        Assert.That(Kata.IsInteresting(3, new List<int>() { 1337, 256 }), Is.EqualTo(0), "for 3");
        Assert.That(Kata.IsInteresting(1336, new List<int>() { 1337, 256 }), Is.EqualTo(1), "for 1336");
        Assert.That(Kata.IsInteresting(1337, new List<int>() { 1337, 256 }), Is.EqualTo(2), "for 1337");
        Assert.That(Kata.IsInteresting(11208, new List<int>() { 1337, 256 }), Is.EqualTo(0), "for 11208");
        Assert.That(Kata.IsInteresting(11209, new List<int>() { 1337, 256 }), Is.EqualTo(1), "for 11209");
        Assert.That(Kata.IsInteresting(11211, new List<int>() { 1337, 256 }), Is.EqualTo(2), "for 11211");
    }

    [Test, Order(2)]
    public void BasicTest()
    {
        Assert.That(Kata.IsInteresting(1, new List<int>() { }), Is.EqualTo(0), "for 1");
        Assert.That(Kata.IsInteresting(30, new List<int>() { }), Is.EqualTo(0), "for 30");
        Assert.That(Kata.IsInteresting(88, new List<int>() { }), Is.EqualTo(0), "for 88");
        Assert.That(Kata.IsInteresting(97, new List<int>() { }), Is.EqualTo(0), "for 97");
        Assert.That(Kata.IsInteresting(7382, new List<int>() { }), Is.EqualTo(0), "for 7382");
        Assert.That(Kata.IsInteresting(99919911, new List<int>() { }), Is.EqualTo(0), "for 99919911");
        Assert.That(Kata.IsInteresting(7540, new List<int>() { }), Is.EqualTo(0), "for 7540");
        Assert.That(Kata.IsInteresting(1590, new List<int>() { }), Is.EqualTo(0), "for 1590 ");
    }

    [Test, Order(3)]
    public void AdvanceTest()
    {
        Assert.That(Kata.IsInteresting(100, new List<int>() { }), Is.EqualTo(2), "for 100");
        Assert.That(Kata.IsInteresting(7000, new List<int>() { }), Is.EqualTo(2), "for 7000");
        Assert.That(Kata.IsInteresting(800000, new List<int>() { }), Is.EqualTo(2), "for 800000");
        Assert.That(Kata.IsInteresting(111, new List<int>() { }), Is.EqualTo(2), "for 111");
        Assert.That(Kata.IsInteresting(444, new List<int>() { }), Is.EqualTo(2), "for 444");
        Assert.That(Kata.IsInteresting(9999999, new List<int>() { }), Is.EqualTo(2), "for 9999999");
        Assert.That(Kata.IsInteresting(1337, new List<int>() { 1337, 256 }), Is.EqualTo(2), "for 1337");
        Assert.That(Kata.IsInteresting(80085, new List<int>() { 80085 }), Is.EqualTo(2), "for 80085");
        Assert.That(Kata.IsInteresting(256, new List<int>() { 1337, 256, 376006 }), Is.EqualTo(2), "for 256");
        Assert.That(Kata.IsInteresting(101, new List<int>() { }), Is.EqualTo(2), "for 101");
        Assert.That(Kata.IsInteresting(1234, new List<int>() { }), Is.EqualTo(2), "for 1234");
        Assert.That(Kata.IsInteresting(67890, new List<int>() { }), Is.EqualTo(2), "for 67890");
        Assert.That(Kata.IsInteresting(234567890, new List<int>() { }), Is.EqualTo(2), "for 234567890");
        Assert.That(Kata.IsInteresting(3210, new List<int>() { }), Is.EqualTo(2), "for 3210");
        Assert.That(Kata.IsInteresting(654, new List<int>() { }), Is.EqualTo(2), "for 654");
        Assert.That(Kata.IsInteresting(8765, new List<int>() { }), Is.EqualTo(2), "for 8765");
        Assert.That(Kata.IsInteresting(987654321, new List<int>() { }), Is.EqualTo(2), "for 987654321");
        Assert.That(Kata.IsInteresting(98, new List<int>() { }), Is.EqualTo(1), "for 98");
        Assert.That(Kata.IsInteresting(99, new List<int>() { }), Is.EqualTo(1), "for 99");
        Assert.That(Kata.IsInteresting(6998, new List<int>() { }), Is.EqualTo(1), "for 6998");
        Assert.That(Kata.IsInteresting(799999, new List<int>() { }), Is.EqualTo(1), "for 799999");
        Assert.That(Kata.IsInteresting(109, new List<int>() { }), Is.EqualTo(1), "for 109");
        Assert.That(Kata.IsInteresting(110, new List<int>() { }), Is.EqualTo(1), "for 110");
        Assert.That(Kata.IsInteresting(442, new List<int>() { }), Is.EqualTo(1), "for 442");
        Assert.That(Kata.IsInteresting(9999997, new List<int>() { }), Is.EqualTo(1), "for 9999997");
        Assert.That(Kata.IsInteresting(1335, new List<int>() { 1337, 256 }), Is.EqualTo(1), "for 1335");
        Assert.That(Kata.IsInteresting(255, new List<int>() { 1337, 256 }), Is.EqualTo(1), "for 255");
        Assert.That(Kata.IsInteresting(80083, new List<int>() { 80085 }), Is.EqualTo(1), "for 80083");
        Assert.That(Kata.IsInteresting(254, new List<int>() { 1337, 256, 376006 }), Is.EqualTo(1), "for 254");
        Assert.That(Kata.IsInteresting(119, new List<int>() { }), Is.EqualTo(1), "for 119");
        Assert.That(Kata.IsInteresting(120, new List<int>() { }), Is.EqualTo(1), "for 120");
        Assert.That(Kata.IsInteresting(7473745, new List<int>() { }), Is.EqualTo(1), "for 7473745");
        Assert.That(Kata.IsInteresting(122, new List<int>() { }), Is.EqualTo(1), "for 122");
        Assert.That(Kata.IsInteresting(1232, new List<int>() { }), Is.EqualTo(1), "for 1232");
        Assert.That(Kata.IsInteresting(67888, new List<int>() { }), Is.EqualTo(1), "for 67888");
        Assert.That(Kata.IsInteresting(234567889, new List<int>() { }), Is.EqualTo(1), "for 234567889");
        Assert.That(Kata.IsInteresting(3208, new List<int>() { }), Is.EqualTo(1), "for 3208");
        Assert.That(Kata.IsInteresting(3209, new List<int>() { }), Is.EqualTo(1), "for 3209");
        Assert.That(Kata.IsInteresting(987654319, new List<int>() { }), Is.EqualTo(1), "for 987654319");
        Assert.That(Kata.IsInteresting(987654320, new List<int>() { }), Is.EqualTo(1), "for 987654320");
    }

    [Test, Order(4)]
    public void RandomTest([Values(1)] int a, [Random(-1, 1, 30)] double d)
    {
        RgTest rg = new RgTest((int)d * 10000);
        int number = rg.Number();
        Assert.That(MyKata12July.IsInteresting(number, new List<int>()), Is.EqualTo(Kata.IsInteresting(number, new List<int>())), "for " + number);
    }

    [Test]
    public void IsFollowedByAllZerosTest()
    {
        Assert.That(Kata.IsInteresting(100, new List<int>() { }), Is.EqualTo(2));
        Assert.That(Kata.IsInteresting(90000, new List<int>() { }), Is.EqualTo(2));
    }

    [Test]
    public void IsSameNumberTest()
    {
        Assert.That(Kata.IsInteresting(1111, new List<int>() { }), Is.EqualTo(2));
    }

    [Test]
    public void IsIncrementingTest()
    {
        Assert.That(Kata.IsInteresting(1234, new List<int>() { }), Is.EqualTo(2));
        Assert.That(Kata.IsInteresting(7890, new List<int>() { }), Is.EqualTo(2));
    }

    [Test]
    public void IsDecrementingTest()
    {
        Assert.That(Kata.IsInteresting(4321, new List<int>() { }), Is.EqualTo(2));
        Assert.That(Kata.IsInteresting(3210, new List<int>() { }), Is.EqualTo(2));
    }
}

public static class MyKata12July
{
    public static int IsInteresting(int number, List<int> awesomePhrases)
    {
        int myNumber = number;
        if (myNumber == 98 || myNumber == 99)
        {
            return 1;
        }
        if (myNumber < 100)
        {
            return 0;
        }
        if (checkAllFunctions(myNumber, awesomePhrases))
        {
            return 2;
        }
        myNumber += 1;
        if (checkAllFunctions(myNumber, awesomePhrases))
        {
            return 1;
        }
        myNumber += 1;
        return checkAllFunctions(myNumber, awesomePhrases) ? 1 : 0;
    }

    private static bool checkAllFunctions(int myNumber, List<int> awesomePhrases)
    {
        bool a = FollowByZero(myNumber);
        bool b = AllTheSame(myNumber);
        bool c = IncrementingSequential(myNumber);
        bool d = DecrementingSequential(myNumber);
        bool e = Palindrome(myNumber);
        bool f = InAwesomePhrases(myNumber, awesomePhrases);
        return new List<bool> { a, b, c, d, e, f }.Any(p => p);
    }

    private static bool Palindrome(int myNumber)
    {
        List<int> myList = myNumber.ToString().ToCharArray().Select(p => int.Parse(p.ToString())).ToList();
        return !myList.Where((t, i) => t != myList[myList.Count - i - 1]).Any();
    }

    private static bool DecrementingSequential(int myNumber)
    {
        List<int> myList = myNumber.ToString().ToCharArray().Select(p => int.Parse(p.ToString())).ToList();
        int preValue = myList[0];
        for (int i = 1; i < myList.Count; i++)
        {
            if (preValue != myList[i] + 1)
            {
                return false;
            }
            preValue = myList[i];
        }
        return true;
    }

    private static bool IncrementingSequential(int myNumber)
    {
        List<int> myList = myNumber.ToString().ToCharArray().Select(p => int.Parse(p.ToString())).ToList();
        int preValue = myList[0];
        for (int i = 1; i < myList.Count; i++)
        {
            if (myList[i] == 0 && preValue == 9)
            {

            }
            else
            {
                if (preValue != myList[i] - 1)
                {
                    return false;
                }
            }
            preValue = myList[i];
        }
        return true;
    }

    private static bool InAwesomePhrases(int myNumber, List<int> awesomePhrases)
    {
        return awesomePhrases.Contains(myNumber);
    }

    private static bool AllTheSame(int myNumber)
    {
        return myNumber.ToString().ToCharArray().Distinct().Count() == 1;
    }

    private static bool FollowByZero(int myNumber)
    {
        return Int32.Parse(string.Join("", myNumber.ToString().ToCharArray().Skip(1).ToList())) == 0;
    }
}

public class RgTest
{
    static Random? _random;
    private static int _counter;
    public RgTest(int seed)
    {
        _counter = _counter + 1;
        _random = new Random(seed + _counter);
    }

    public int Number()
    {
        return _random!.Next(0, 100000);
    }
}
