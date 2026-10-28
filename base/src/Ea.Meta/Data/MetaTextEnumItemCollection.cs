// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

using System;
using System.Collections.Generic;
using Ea.Data;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data;

/// <summary>
/// 文本元枚举项集合
/// </summary>
[XmlEnumerable(typeof(MetaTextEnumItem), false)]
public sealed class MetaTextEnumItemCollection : IEnumerable<MetaTextEnumItem>, IXmlEnumerable, ISecondaryMetaModelEnumerable, IReorderable
{
    private readonly MetaTextEnumItems owner;
    private readonly Dictionary<string, MetaTextEnumItem> dictionary = new();
    private readonly List<MetaTextEnumItem> list = new();

    /// <summary>
    /// 
    /// </summary>
    /// <param name="owner"></param>
    internal MetaTextEnumItemCollection(MetaTextEnumItems owner)
    {
        this.owner = owner;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    void IXmlEnumerable.Add(object item)
    {
        Add((MetaTextEnumItem)item);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    public void Add(MetaTextEnumItem item)
    {
        ArgumentValidation.CheckNull(nameof(item), item);
        ArgumentValidation.CheckEmpty(nameof(item.Key), item.Key);
        item.Parent = owner;
        dictionary.Add(item.Key, item);
        list.Add(item);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    public bool Remove(string key)
    {
        MetaTextEnumItem item;
        if (dictionary.TryGetValue(key, out item))
        {
            list.Remove(item);
            return dictionary.Remove(key);
        }
        return false;
    }

    /// <summary>
    /// 
    /// </summary>
    public int Count
    {
        get { return dictionary.Count; }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public MetaTextEnumItem Get(string key)
    {
        return dictionary[key];
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public MetaTextEnumItem NullSafeGet(string key)
    {
        MetaTextEnumItem item;
        return key != null && dictionary.TryGetValue(key, out item) ? item : null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="item"></param>
    /// <returns></returns>
    public bool TryGet(string key, out MetaTextEnumItem item)
    {
        if (key == null)
        {
            item = null;
            return false;
        }
        return dictionary.TryGetValue(key, out item);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public bool Contains(string key)
    {
        return key != null && dictionary.ContainsKey(key);
    }

    #region IEnumerator 成员

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IEnumerator<MetaTextEnumItem> IEnumerable<MetaTextEnumItem>.GetEnumerator()
    {
        return list.GetEnumerator();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        return list.GetEnumerator();
    }

    #endregion

    #region ISecondaryMetaModelEnumerable

    /// <summary>
    /// 
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    ISecondaryMetaModel ISecondaryMetaModelEnumerable.Get(string index)
    {
        return Get(index);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="index"></param>
    void ISecondaryMetaModelEnumerable.Remove(string index)
    {
        Remove(index);
    }

    #endregion

    #region IReorderable 成员

    /// <summary>
    /// 
    /// </summary>
    /// <param name="start"></param>
    /// <param name="count"></param>
    /// <param name="target"></param>
    /// <returns></returns>
    bool IReorderable.Move(int start, int count, int target)
    {
        if (!CUtil.Move(list, start, count, target))
        {
            return false;
        }
        return true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="originalPositions"></param>
    void IReorderable.Reorder(int[] originalPositions)
    {
        CUtil.Reorder(list, originalPositions);
    }

    #endregion
}
