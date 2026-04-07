namespace Kata.Tests;

public class Tests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void ShouldWorkTest()
    {
        Assert.That(Kata.IsInteresting(3, new List<int>() { 1337, 256 }), Is.EqualTo(0));
        Assert.That(Kata.IsInteresting(1336, new List<int>() { 1337, 256 }), Is.EqualTo(1));
        Assert.That(Kata.IsInteresting(1337, new List<int>() { 1337, 256 }), Is.EqualTo(2));
        Assert.That(Kata.IsInteresting(11208, new List<int>() { 1337, 256 }), Is.EqualTo(0));
        Assert.That(Kata.IsInteresting(11209, new List<int>() { 1337, 256 }), Is.EqualTo(1));
        Assert.That(Kata.IsInteresting(11211, new List<int>() { 1337, 256 }), Is.EqualTo(2));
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

    [Test]
    public void AdvanceTest()
    {
        Assert.That(Kata.IsInteresting(98, new List<int>() { }), Is.EqualTo(1));
    }
}
