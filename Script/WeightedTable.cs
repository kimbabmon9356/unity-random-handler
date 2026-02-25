using System.Collections.Generic;

public class WeightedTable<T>
{
    private readonly List<T> _items = new List<T>();
    private readonly List<float> _cumulativeWeights = new List<float>();

    private float _totalWeight = 0;

    public WeightedTable(IEnumerable<(T item, float weight)> items)
    {
        foreach (var (item, weight) in items)
        {
            Add(item, weight);
        }
    }

    /// <summary>
    /// * 가중치에 따라 랜덤한 아이템을 반환합니다.
    /// </summary>
    /// ? <returns>랜덤으로 선택된 아이템</returns>
    /// ! <exception cref="System.InvalidOperationException">아이템이 없을 경우</exception>
    public T GetRandomItem()
    {
        if (_items.Count == 0)
            throw new System.InvalidOperationException("WeightedTable> GetRandomItem> 아이템이 없음");

        float randomValue = (float)(RandomHandler.Random.NextDouble() * _totalWeight);

        for (int i = 0; i < _cumulativeWeights.Count; i++)
        {
            if (randomValue < _cumulativeWeights[i])
            {
                return _items[i];
            }
        }

        return _items[_items.Count - 1];
    }

    private void Add(T item, float weight)
    {
        if (weight < 0)
            throw new System.ArgumentException("WeightedTable> Add> 가중치는 음수일 수 없음");

        _totalWeight += weight;
        _items.Add(item);
        _cumulativeWeights.Add(_totalWeight);
    }
}