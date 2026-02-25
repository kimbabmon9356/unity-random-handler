using System;
using System.Collections.Generic;

public static partial class ListExtension
{
    /// <summary>
    /// * List를 무작위로 섞습니다.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="list"></param>
    /// ! <exception cref="ArgumentException">List가 null이거나 비어있을 경우</exception>
    public static void Shuffle<T>(this List<T> list)
    {
        if (list == null || list.Count == 0)
        {
            throw new ArgumentException("ListExtension> Shuffle> List가 null이거나 비어있음");
        }

        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = RandomHandler.Random.Next(i + 1);

            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    /// <summary>
    /// * List에서 랜덤한 요소를 반환합니다.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="list"></param>
    /// ? <returns>List중 랜덤한 요소</returns>
    /// ! <exception cref="ArgumentException">List가 null이거나 비어있을 경우</exception>
    public static T GetRandomElement<T>(this List<T> list)
    {
        if (list == null || list.Count == 0)
        {
            throw new ArgumentException("ListExtension> GetRandomElement> List가 null이거나 비어있음");
        }

        int randomIndex = RandomHandler.Random.Next(list.Count);
        return list[randomIndex];
    }

    /// <summary>
    /// * List에서 랜덤한 요소를 반환하고 성공 여부를 반환합니다.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="list"></param>
    /// <param name="element"></param>
    /// ? <returns>요소 추출 성공 시 true, 실패 시 false</returns>
    public static bool TryGetRandomElement<T>(this List<T> list, out T element)
    {
        if (list == null || list.Count == 0)
        {
            element = default;
            return false;
        }

        int randomIndex = RandomHandler.Random.Next(list.Count);
        element = list[randomIndex];
        return true;
    }

    /// <summary>
    /// * List에서 랜덤한 요소들의 부분집합을 반환합니다.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="list"></param>
    /// <param name="subsetSize"></param>
    /// ? <returns>랜덤한 요소들의 부분집합</returns>
    /// ! <exception cref="ArgumentException">List가 null이거나 비어있거나, subsetSize가 List 크기보다 크거나 작은 경우</exception>
    public static List<T> GetRandomSubset<T>(this List<T> list, int subsetSize)
    {
        if (list == null || list.Count == 0)
            throw new ArgumentException("ListExtension> GetRandomSubset> List가 null이거나 비어있음");

        if (subsetSize < 0 || subsetSize > list.Count)
            throw new ArgumentException("ListExtension> GetRandomSubset> subsetSize는 0과 List 크기 사이여야 함");

        List<T> copy = new List<T>(list);
        copy.Shuffle();

        return copy.GetRange(0, subsetSize);
    }

    /// <summary>
    /// * List에서 랜덤한 요소를 반환하고, 해당 요소는 List에서 제거됩니다.
    /// </summary>  
    /// <typeparam name="T"></typeparam>
    /// <param name="list"></param>
    /// ? <returns>랜덤으로 선택된 요소</returns>
    /// ! <exception cref="ArgumentException">List가 null이거나 비어있을 경우</exception>
    public static T GetRandomPop<T>(this List<T> list)
    {
        if (list == null || list.Count == 0)
            throw new ArgumentException("ListExtension> GetRandomPop> List가 null이거나 비어있음");

        int randomIndex = RandomHandler.Random.Next(list.Count);
        T element = list[randomIndex];
        list.RemoveAt(randomIndex);
        return element;
    }

    /// <summary>
    /// * List에서 랜덤한 요소를 반환하고, 해당 요소를 제거한 뒤 성공 여부를 반환합니다.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="list"></param>
    /// <param name="element"></param>
    /// ? <returns>요소 추출 및 제거 성공 시 true, 실패 시 false</returns>
    public static bool TryGetRandomPop<T>(this List<T> list, out T element)
    {
        if (list == null || list.Count == 0)
        {
            element = default;
            return false;
        }

        int randomIndex = RandomHandler.Random.Next(list.Count);
        element = list[randomIndex];
        list.RemoveAt(randomIndex);
        return true;
    }
}