namespace Kata;

public static class Kata
{
  public static int IsInteresting(int number, List<int> awesomePhrases)
  {
    int i = 0;

    for (i = number; i <= number + 2; i++)
    {
      if (i.ToString().Length < 3)
      {
        continue; ;
      }
      if (IsFollowedByAllZeros(i))
      {
        break;
      }
      else if (IsSameNumber(i))
      {
        break;
      }
      else if (IsIncrementing(i))
      {
        break;
      }
      else if (IsDecrementing(i))
      {
        break;
      }
      else if (IsPalindrome(i.ToString()))
      {
        break;
      }
      else if (awesomePhrases.Contains(i))
      {
        break;
      }
    }

    if (i == number)
    {
      return 2;
    }
    else if (i == number + 1 || i == number + 2)
    {
      return 1;
    }

    return 0;
  }

  /// <summary>
  /// Any digit followed by all zeros: `100`, `90000`
  /// </summary>
  /// <param name="num"></param>
  /// <returns></returns>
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

  /// <summary>
  /// Every digit is the same number: `1111`
  /// </summary>
  /// <param name="num"></param>
  /// <returns></returns>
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

  /// <summary>
  /// The digits are sequential, incrementing<sup>†</sup>: `1234`
  /// </summary>
  /// <param name="num"></param>
  /// <returns></returns>

  private static bool IsIncrementing(int num)
  {
    string numString = num.ToString();

    for (int i = 1; i < numString.Length; i++)
    {
      if (numString[i] != numString[i - 1] + 1)
      {
        // For incrementing sequences, 0 should come after 9, and not before 1, as in 7890.
        if (i == numString.Length - 1)
        {
          if (numString[i] == '0' && numString[i - 1] == '9')
          {
            return true;
          }
        }
        return false;
      }
    }

    return true;
  }

  /// <summary>
  /// The digits are sequential, decrementing<sup>‡</sup>: `4321`
  /// </summary>
  /// <param name="num"></param>
  /// <returns></returns>

  private static bool IsDecrementing(int num)
  {
    string numString = num.ToString();

    for (int i = 1; i < numString.Length; i++)
    {
      if (numString[i] != numString[i - 1] - 1)
      {
        // For decrementing sequences, 0 should come after 1, and not before 9, as in 3210.
        if (i == numString.Length - 1)
        {
          if (numString[i] == '0' && numString[i - 1] == '1')
          {
            return true;
          }
        }
        return false;
      }
    }

    return true;
  }

  /// <summary>
  /// The digits are a palindrome: `1221` or `73837`
  /// </summary>
  /// <param name="num"></param>
  /// <returns></returns>
  private static bool IsPalindrome(string numString)
  {
    if (numString.Length <= 1)
    {
      return true;
    }

    if (numString[0] != numString[numString.Length - 1])
    {
      return false;
    }

    return IsPalindrome(numString.Substring(1, numString.Length - 2));
  }
}
