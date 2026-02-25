using System;

public static class RandomHandler
{
    public static readonly Random Random = new Random();

    #region bool
    /// <summary>
    /// * 주어진 확률에 따라 true 또는 false를 반환합니다.
    /// </summary>
    /// <param name="probability"></param>
    /// ? <returns>주어진 확률에 따라 true 또는 false</returns>
    /// ! <exception cref="ArgumentException">확률이 0과 1 사이가 아닐 경우</exception>
    public static bool IsRandomChance(double probability)
    {
        if (probability < 0 || probability > 1)
            throw new ArgumentException("RandomHandler> IsRandomChance> 확률은 0과 1 사이여야 함");

        return Random.NextDouble() < probability;
    }

    /// <summary>
    /// * 주어진 백분율 확률에 따라 true 또는 false를 반환합니다.
    /// </summary>
    /// <param name="percentage"></param>
    /// ? <returns>주어진 백분율 확률에 따라 true 또는 false</returns>
    /// ! <exception cref="ArgumentException">확률이 0과 100 사이가 아닐 경우</exception>
    public static bool IsRandomChancePercentage(double percentage)
    {
        if (percentage < 0 || percentage > 100)
            throw new ArgumentException("RandomHandler> IsRandomChancePercentage> 확률은 0과 100 사이여야 함");

        return Random.NextDouble() < (percentage / 100.0);
    }

    /// <summary>
    /// * 50% 확률로 true 또는 false를 반환합니다.
    /// </summary>
    /// <returns>랜덤으로 선택된 true 또는 false</returns>
    public static bool IsHalf()
    {
        return IsRandomChance(0.5);
    }
    #endregion

    #region T
    /// <summary>
    /// * 열거형 T에서 랜덤한 값을 반환합니다.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// ? <returns>랜덤으로 선택된 열거형 값</returns>
    public static T GetRandomEnumValue<T>() where T : Enum
    {
        Array values = Enum.GetValues(typeof(T));
        return (T)values.GetValue(Random.Next(values.Length));
    }
    #endregion

    #region number
    /// <summary>
    /// * 주어진 범위 내에서 랜덤한 int 값을 반환합니다.
    /// </summary>
    /// <param name="min"></param>
    /// <param name="max"></param>
    /// ? <returns>주어진 범위 내에서 랜덤한 int 값</returns>
    /// ! <exception cref="ArgumentException">min이 max보다 클 경우 발생</exception>
    public static int Range(int min, int max)
    {
        if (min > max)
            throw new ArgumentException("RandomHandler> Range> min은 max보다 작거나 같아야 함");

        return Random.Next(min, max);
    }

    /// <summary>
    /// * 주어진 범위 내에서 랜덤한 float 값을 반환합니다.
    /// </summary>
    /// <param name="min"></param>
    /// <param name="max"></param>
    /// ? <returns>주어진 범위 내에서 랜덤한 float 값</returns>
    /// ! <exception cref="ArgumentException">min이 max보다 클 경우 발생</exception>
    public static float Range(float min, float max)
    {
        if (min > max)
            throw new ArgumentException("RandomHandler> Range> min은 max보다 작거나 같아야 함");

        return (float)(min + Random.NextDouble() * (max - min));
    }

    /// <summary>
    /// * 랜덤으로 -1 또는 1을 반환합니다.
    /// </summary>
    /// ? <returns>랜덤으로 선택된 -1 또는 1</returns>
    public static int GetRandomSign()
    {
        return Random.Next(2) * 2 - 1;
    }

    /// <summary>
    /// * 0부터 count-1 사이의 랜덤한 인덱스를 반환합니다.
    /// </summary>
    /// <param name="count"></param>
    /// ? <returns>0부터 count-1 사이의 랜덤한 인덱스</returns>
    /// ! <exception cref="ArgumentException">count가 0보다 작거나 같을 경우 발생</exception>
    public static int GetRandomIndex(int count)
    {
        if (count <= 0)
            throw new ArgumentException("RandomHandler> GetRandomIndex> count는 0보다 커야 함");

        return Random.Next(count);
    }
    #endregion

    #region string
    /// <summary>
    /// * 지정된 길이의 랜덤 문자열을 생성합니다. includeSpecialChars가 true인 경우 특수 문자를 포함할 수 있습니다.
    /// </summary>
    /// <param name="length"></param>
    /// <param name="includeSpecialChars"></param>
    /// ? <returns>생성된 랜덤 문자열</returns>
    /// ! <exception cref="ArgumentException">length가 0보다 작을 경우 발생</exception>
    public static string GetRandomString(int length, bool includeSpecialChars = false)
    {
        if (length < 0)
            throw new ArgumentException("RandomHandler> GetRandomString> length는 0 이상이어야 함");

        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        const string specialChars = "!@#$%^&*()_+-=[]{}|;:',.<>?/";
        char[] stringChars = new char[length];

        for (int i = 0; i < length; i++)
        {
            if (includeSpecialChars && RandomHandler.Random.NextDouble() < 0.1)
            {
                stringChars[i] = specialChars[RandomHandler.Random.Next(specialChars.Length)];
            }
            else
            {
                stringChars[i] = chars[RandomHandler.Random.Next(chars.Length)];
            }
        }

        return new string(stringChars);
    }

    /// <summary>
    /// * 숫자로만 구성된 지정된 길이의 랜덤 문자열을 생성합니다.
    /// </summary>
    /// <param name="length"></param>
    /// ? <returns>생성된 숫자 랜덤 문자열</returns>
    /// ! <exception cref="ArgumentException">length가 0보다 작을 경우 발생</exception>
    public static string GetRandomStringWithNumber(int length)
    {
        if (length < 0)
            throw new ArgumentException("RandomHandler> GetRandomStringWithNumber> length는 0 이상이어야 함");

        const string numericChars = "0123456789";
        char[] stringChars = new char[length];

        for (int i = 0; i < length; i++)
        {
            stringChars[i] = numericChars[RandomHandler.Random.Next(numericChars.Length)];
        }

        return new string(stringChars);
    }

    /// <summary>
    /// * 알파벳으로만 구성된 지정된 길이의 랜덤 문자열을 생성합니다.
    /// </summary>
    /// <param name="length"></param>
    /// ? <returns>생성된 알파벳 랜덤 문자열</returns>
    /// ! <exception cref="ArgumentException">length가 0보다 작을 경우 발생</exception>
    public static string GetRandomStringWithAlphabet(int length)
    {
        if (length < 0)
            throw new ArgumentException("RandomHandler> GetRandomStringWithAlphabet> length는 0 이상이어야 함");

        const string alphabetChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
        char[] stringChars = new char[length];

        for (int i = 0; i < length; i++)
        {
            stringChars[i] = alphabetChars[RandomHandler.Random.Next(alphabetChars.Length)];
        }

        return new string(stringChars);
    }
    #endregion

}
