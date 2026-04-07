namespace Kata;

public static class Kata
{
  public static int IsInteresting(int number, List<int> awesomePhrases)
  {
    int i = 0;

    if (number.ToString().Length < 3)
    {
      return 0;
    }

    for (i = number; i <= number + 2; i++)
    {
      if (IsFollowedByAllZeros(number))
      {
        break;
      }
      else if (IsSameNumber(number))
      {
        break;
      }
    }

    if (i == number)
    {
      return 2;
    }
    else if(i == number + 1 || i == number + 2)
    {
      return 1;
    }

    return 0;
  }

  private static bool IsFollowedByAllZeros(int num)
  {
    string numString = num.ToString();

    for (int i = 0; i < numString.Length; i++)
    {
      if (i > 0 && numString[i] != '0')
      {
        return false;
      }
    }

    return true;
  }

  private static bool IsSameNumber(int num)
  {
    string numString = num.ToString();

    for (int i = 1; i < numString.Length; i++)
    {
      if (numString[i] != numString[i - 1])
      {
        return false;
      }
    }

    return true;
  }
}
