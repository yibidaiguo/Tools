using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BackPackBase
{
    private readonly Dictionary<int, ItemBase> backPack = new Dictionary<int, ItemBase>();

    public IReadOnlyDictionary<int, ItemBase> BackPack => backPack;
    
    private int _firstEmptyIndex = -1;  // 缓存第一个空索引
    private int _maxIndex = -1;        // 记录最大使用的索引
    private int MAX_COUNT = BackPackConfig.MAX_SIZE;

    public int firstEmptyIndex 
    { 
        get 
        { 
            if(_firstEmptyIndex == -1)
            {
                _firstEmptyIndex = FindNextEmptyIndex(0);
            }
            return _firstEmptyIndex; 
        }
        private set 
        { 
            _firstEmptyIndex = value; 
        } 
    }

    public int maxIndex 
    { 
        get 
        { 
            return _maxIndex; 
        }
        private set 
        { 
            _maxIndex = value; 
        } 
    }

    public virtual void Load()
    {
        
    }
    
    public virtual void Save()
    {
        
    }

    public virtual void OnAddItem(int index)
    {
        
    }
    
    public virtual void OnRemoveItem(int index)
    {
        
    }
    
    public virtual void OnClear()
    {
        
    }

    public virtual void OnGetBackPackData()
    {
        
    }
    
    /// <summary>
    /// 通过id添加物品，会自动叠加或者放置在第一个空位
    /// </summary>
    public bool AddItem(int id, int count)
    {
        if (!CheckCountVaild(count)) return false;

        // 1. 先检查能不能叠加
        foreach (var KValue in backPack)
        {
            if (KValue.Value.id == id)
            {
                bool result = KValue.Value.AddCount(count);
                if (result)
                {
                    OnAddItem(KValue.Key);
                    UpdateIndexOnAdd(KValue.Key);
                }
                return result;
            }
        }

        // 2. 如果不能叠加，需要创建新物品
        ItemBase item = new ItemBase();
        item.Init(id, count);

        // =========== 核心修改开始 ===========
        // 原来的代码可能返回了重复的 Key，现在改为强制查找真实空位
        int emptyIndex = 0;
        // 只要字典里包含这个 Key，就往后找，直到找到没人的位置
        while (backPack.ContainsKey(emptyIndex))
        {
            emptyIndex++;
        }
        // =========== 核心修改结束 ===========

        // 检查是否超过背包最大容量
        if (emptyIndex >= MAX_COUNT) return false;

        // 此时 emptyIndex 绝对是安全的，放心 Add
        backPack.Add(emptyIndex, item);
        OnAddItem(emptyIndex);
        
        // 顺便更新一下你的缓存索引，保持逻辑一致
        UpdateIndexOnAdd(emptyIndex); 
        
        return true;
    }
    
    /// <summary>
    /// 通过id移除物品
    /// </summary>
    /// <param name="id"></param>
    /// <param name="count"></param>
    /// <returns></returns>
    public bool RemoveItem(int id,int count)
    {
        Debug.LogError(111111);
        if (!CheckCountVaild(count)) return false;
    
        var itemsToRemove = new List<KeyValuePair<int, ItemBase>>();
        int totalToRemove = count;
    
        foreach (var kvp in BackPack)
        {
            if (kvp.Value?.id == id && kvp.Value.count > 0)
            {
                int removeAmount = Math.Min(kvp.Value.count, totalToRemove);
                kvp.Value.RemoveCount(removeAmount);
                totalToRemove -= removeAmount;
            
                if (kvp.Value.count == 0)
                {
                    itemsToRemove.Add(kvp);
                }
            
                if (totalToRemove <= 0)
                {
                    // 清理空物品
                    foreach (var item in itemsToRemove)
                    {
                        backPack.Remove(item.Key);
                    }
                    OnRemoveItem(kvp.Key);
                    UpdateIndexOnRemove(kvp.Key);
                    return true;
                }
            }
        }
    
        // 如果没有足够的物品，恢复已减少的数量
        return totalToRemove <= 0;
    }

    /// <summary>
    /// 通过索引添加物品
    /// </summary>
    /// <param name="index"></param>
    /// <param name="id"></param>
    /// <param name="count"></param>
    /// <returns></returns>
    public bool AddItemByIndex(int index,int id,int count)
    {
        if (index > MAX_COUNT) return false;
        if(!CheckCountVaild(count)) return false;  
        if (BackPack.ContainsKey(index))
        {
            if (BackPack[index].id == id)
            {
                bool result = BackPack[index].AddCount(count);
                if (result)
                {
                    OnAddItem(index);
                    UpdateIndexOnAdd(index);
                }
                return result;
            }
        }
        else
        {
            ItemBase item = new ItemBase();
            item.Init(id,count);
            backPack.Add(index, item);
            OnAddItem(index);
            UpdateIndexOnAdd(index);
            return true;
        }
        return false;
    }
    
    /// <summary>
    /// 通过index移除物品
    /// </summary>
    /// <param name="index"></param>
    /// <param name="count"></param>
    /// <returns></returns>
    public bool RemoveItemByIndex(int index,int count)
    { 
        if (index > MAX_COUNT) return false;
        if(!CheckCountVaild(count)) return false;  
        if (BackPack.ContainsKey(index))
        {
            if (BackPack[index].count >= count)
            {
                BackPack[index].RemoveCount(count);
                if (BackPack[index].count == 0)
                {
                    backPack.Remove(index);
                }
                OnRemoveItem(index);
                UpdateIndexOnRemove(index);
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// 通过id检查是否有足够物品
    /// </summary>
    /// <param name="id"></param>
    /// <param name="count"></param>
    /// <returns>是否足够</returns>
    public bool CheckItemIsEnough(int id, int count)
    {
        if (!CheckCountVaild(count)) return false;
        int hasCount = 0;
        foreach (var kvp in backPack)
        {
            if (kvp.Value != null && kvp.Value.id == id)
            {
                hasCount += kvp.Value.count;
            }
        }
        return hasCount >= count;
    }
    
    /// <summary>
    /// 通过id获取物品的总数量
    /// </summary>
    /// <param name="id">物品ID</param>
    /// <returns>物品的总数量</returns>
    public int GetItemCount(int id)
    {
        int totalCount = 0;
        foreach (var kvp in backPack)
        {
            if (kvp.Value != null && kvp.Value.id == id)
            {
                totalCount += kvp.Value.count;
            }
        }
        return totalCount;
    }
    
    /// <summary>
    /// 获取背包中所有物品的叠加列表（相同ID的物品会合并数量）
    /// </summary>
    /// <returns>叠加后的物品列表</returns>
    public List<ItemBase> GetMergedItems()
    {
        Dictionary<int, ItemBase> mergedItems = new Dictionary<int, ItemBase>();
    
        foreach (var kvp in backPack)
        {
            if (kvp.Value != null && kvp.Value.count > 0)
            {
                int itemId = kvp.Value.id;
            
                if (mergedItems.ContainsKey(itemId))
                {
                    // 如果已存在相同ID的物品，叠加数量
                    mergedItems[itemId].count += kvp.Value.count;
                }
                else
                {
                    // 如果不存在，创建新的物品实例
                    ItemBase newItem = new ItemBase();
                    newItem.Init(itemId, kvp.Value.count);
                    mergedItems.Add(itemId, newItem);
                }
            }
        }
    
        return mergedItems.Values.ToList();
    }
    
    /// <summary>
    /// 获取第一个空位索引
    /// </summary>
    /// <returns></returns>
    public int GetFirstEmptySlot()
    {
        return firstEmptyIndex;
    }

    /// <summary>
    /// 获取最大索引
    /// </summary>
    /// <returns></returns>
    public int GetMaxIndex()
    {
        return maxIndex;
    }
    
    public void Clear()
    {
        Debug.LogError("114514");
        OnClear();
        backPack.Clear();
    }

    private void UpdateIndexOnAdd(int index)
    {
        if (index > maxIndex)
        {
            maxIndex = index;
        }
        
        if (index == firstEmptyIndex)
        {
            firstEmptyIndex = FindNextEmptyIndex(index);
        }
    }
    
    private void UpdateIndexOnRemove(int index)
    {
        if (index == maxIndex)
        {
            maxIndex = backPack.Count > 0 ? backPack.Keys.Max() : -1;
        }
        
        if (index < firstEmptyIndex)
        {
            firstEmptyIndex = index;
        }
    }

    private int FindNextEmptyIndex(int startIndex)
    {
        // 不要只在 startIndex 上加 1，要从头或者从当前位往后一个个查
        int index = startIndex; 
        while (backPack.ContainsKey(index))
        {
            index++;
        }
        return index;
    }

    private bool CheckCountVaild(int count)
    {
        if (count < 0)
        {
            Debug.LogError("不允许传负数！！！");
            return false;
        }

        return true;
    }
}
