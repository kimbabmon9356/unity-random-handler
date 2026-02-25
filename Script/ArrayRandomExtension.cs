using System;

public static partial class ArrayExtension
{
    /// <summary>
    /// * Span을 무작위로 섞습니다.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="span"></param>
    /// ! <exception cref="ArgumentException">Span이 비어있을 경우</exception>
    public static void ShuffleSpan<T>(this Span<T> span)
    {
        if (span.Length == 0)
            throw new ArgumentException("ArrayExtension> ShuffleSpan> Span이 비어있음");

        for (int i = span.Length - 1; i > 0; i--)
        {
            int j = RandomHandler.Random.Next(i + 1);
            (span[i], span[j]) = (span[j], span[i]);
        }
    }

    /// <summary>
    /// * 배열을 무작위로 섞습니다.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="array"></param>
    /// ! <exception cref="ArgumentException">배열이 null이거나 비어있을 경우</exception>
    public static void Shuffle<T>(this T[] array)
    {
        if (array == null || array.Length == 0)
            throw new ArgumentException("ArrayExtension> Shuffle> 배열이 null이거나 비어있음");

        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = RandomHandler.Random.Next(i + 1);

            (array[i], array[j]) = (array[j], array[i]);
        }
    }

    /// <summary>
    /// * 배열에서 랜덤한 요소를 반환합니다.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="array"></param>
    /// ? <returns>배열중 랜덤한 요소</returns>
    /// ! <exception cref="ArgumentException">배열이 null이거나 비어있을 경우</exception>
    public static T GetRandomElement<T>(this T[] array)
    {
        if (array == null || array.Length == 0)
            throw new ArgumentException("ArrayExtension> GetRandomElement> 배열이 null이거나 비어있음");

        int randomIndex = RandomHandler.Random.Next(array.Length);
        return array[randomIndex];
    }

    /// <summary>
    /// * 배열에서 랜덤한 요소를 반환하고 성공 여부를 반환합니다.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="array"></param>
    /// <param name="element"></param>
    /// ? <returns>요소 추출 성공 시 true, 실패 시 false</returns>
    public static bool TryGetRandomElement<T>(this T[] array, out T element)
    {
        if (array == null || array.Length == 0)
        {
            element = default;
            return false;
        }

        int randomIndex = RandomHandler.Random.Next(array.Length);
        element = array[randomIndex];
        return true;
    }

    /// <summary>
    /// * 배열에서 랜덤한 요소들의 부분집합을 반환합니다.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="array"></param>
    /// <param name="subsetSize"></param>
    /// ? <returns>랜덤한 요소들의 부분집합</returns>
    /// ! <exception cref="ArgumentException">배열이 null이거나 비어있거나, subsetSize가 배열 크기보다 크거나 작은 경우</exception>
    public static T[] GetRandomSubset<T>(this T[] array, int subsetSize)
    {
        if (array == null || array.Length == 0)
            throw new ArgumentException("ArrayExtension> GetRandomSubset> 배열이 null이거나 비어있음");

        if (subsetSize < 0 || subsetSize > array.Length)
            throw new ArgumentException("ArrayExtension> GetRandomSubset> subsetSize는 0과 배열 크기 사이여야 함");

        T[] copy = new T[array.Length];
        Array.Copy(array, copy, array.Length);
        copy.Shuffle();

        T[] subset = new T[subsetSize];
        Array.Copy(copy, subset, subsetSize);

        return subset;
    }
}