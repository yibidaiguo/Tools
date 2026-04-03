using System;
using cfg;
using UnityEngine;

public class ItemBase
{
    public int id;
    public int count;
    
    private ItemConfig m_cachedConfig;
    private bool m_isConfigLoaded = false;

    public ItemConfig config
    {
        get
        {
            if (!m_isConfigLoaded)
            {
                m_cachedConfig = ConfigManage.Instance.Table.ItemInfo[id];

                if (m_cachedConfig == null)
                    Debug.LogError($"访问未知ID的物品配置，ID: {id}");
                else
                    m_isConfigLoaded = true;
            }

            return m_cachedConfig;
        }
    }

    public void Init(int id,int count)
    {
        this.id = id;
        this.count = count;
        m_isConfigLoaded = false;
    }

    public bool AddCount(int count)
    {
        this.count += count;
        return true;
    }
    
    public bool RemoveCount(int count)
    {
        if (this.count >= count)
        {
            this.count -= count;
            return true;
        }
        return false;
    }
    
    public bool GetItemSprite(out Sprite sprite)
    {
        if (m_isConfigLoaded)
        {
            sprite = Resources.Load<Sprite>(ConfigManage.Instance.Table.ItemInfo[id].IconPath);
            return true;
        }

        sprite = null;
        return false;
    }
}
