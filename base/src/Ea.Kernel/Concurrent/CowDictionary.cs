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
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace Ea.Concurrent;

/// <summary>
/// 无锁Dictionary（基于Copy-on-Write）
/// 适配场景：成员数量少（建议用于低于10000的情况）、修改频率低、读取频繁
/// </summary>
public sealed class CowDictionary<K, V> : ICollection<KeyValuePair<K, V>>
{
    // volatile保证多线程下引用的可见性
    private volatile Dictionary<K, V> _dictionary = new Dictionary<K, V>();

    #region 构造函数

    /// <summary>
    /// 
    /// </summary>
    public CowDictionary()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="collection"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public CowDictionary(IEnumerable<KeyValuePair<K, V>> collection)
    {
        ArgumentValidation.CheckNull(nameof(collection), collection);

        var newDict = new Dictionary<K, V>();
        foreach (var kvp in collection)
        {
            newDict.Add(kvp.Key, kvp.Value);
        }
        // 原子替换初始字典
        Interlocked.Exchange(ref _dictionary, newDict);
    }

    #endregion

    #region 核心方法（无锁实现）

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public bool TryAdd(K key, V value)
    {
        ArgumentValidation.CheckNull(nameof(key), key);

        while (true)
        {
            // 1. 获取当前字典快照（无锁）
            var currentDict = _dictionary;

            // 2. 检查键是否已存在（无锁）
            if (currentDict.ContainsKey(key))
                return false;

            // 3. 复制副本并修改
            var newDict = new Dictionary<K, V>(currentDict);
            newDict.Add(key, value);

            // 4. 原子替换：如果当前字典还是之前的快照，才替换
            var oldDict = Interlocked.CompareExchange(ref _dictionary, newDict, currentDict);
            if (oldDict == currentDict)
            {
                // 替换成功，返回true
                return true;
            }
            // 替换失败（有其他线程修改了字典），重新循环重试
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <exception cref="ArgumentException"></exception>
    public void Add(K key, V value)
    {
        if (!TryAdd(key, value))
            throw new ArgumentException($"键 {key} 已存在", nameof(key));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public V GetOrAdd(K key, V value)
    {
        if (key == null)
            throw new ArgumentNullException(nameof(key));

        // 先尝试无锁读取
        var currentDict = _dictionary;
        if (currentDict.TryGetValue(key, out var existing))
            return existing;

        // 读取不到则尝试添加
        while (true)
        {
            currentDict = _dictionary;
            if (currentDict.TryGetValue(key, out existing))
                return existing;

            var newDict = new Dictionary<K, V>(currentDict);
            newDict.Add(key, value);

            var oldDict = Interlocked.CompareExchange(ref _dictionary, newDict, currentDict);
            if (oldDict == currentDict)
                return value;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="handler"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public V GetOrAdd(K key, Func<K, V> handler)
    {
        ArgumentValidation.CheckNull(nameof(key), key);
        ArgumentValidation.CheckNull(nameof(handler), handler);

        var currentDict = _dictionary;
        if (currentDict.TryGetValue(key, out var existing))
            return existing;

        while (true)
        {
            currentDict = _dictionary;
            if (currentDict.TryGetValue(key, out existing))
                return existing;

            var newValue = handler(key);
            var newDict = new Dictionary<K, V>(currentDict);
            newDict.Add(key, newValue);

            var oldDict = Interlocked.CompareExchange(ref _dictionary, newDict, currentDict);
            if (oldDict == currentDict)
                return newValue;
        }
    }

    public delegate V ValueFactory(K key);
    public delegate V UpdateValueFactory(K key, V oldValue);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="addValue"></param>
    /// <param name="updateValueFactory"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public V AddOrUpdate(K key, V addValue, UpdateValueFactory updateValueFactory)
    {
        ArgumentValidation.CheckNull(nameof(key), key);
        ArgumentValidation.CheckNull(nameof(updateValueFactory), updateValueFactory);

        while (true)
        {
            var currentDict = _dictionary;
            if (currentDict.TryGetValue(key, out var oldValue))
            {
                // 存在则更新
                var newValue = updateValueFactory(key, oldValue);
                var newDict = new Dictionary<K, V>(currentDict);
                newDict[key] = newValue;

                var oldDict = Interlocked.CompareExchange(ref _dictionary, newDict, currentDict);
                if (oldDict == currentDict)
                    return newValue;
            }
            else
            {
                // 不存在则添加
                var newDict = new Dictionary<K, V>(currentDict);
                newDict.Add(key, addValue);

                var oldDict = Interlocked.CompareExchange(ref _dictionary, newDict, currentDict);
                if (oldDict == currentDict)
                    return addValue;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="addValueFactory"></param>
    /// <param name="updateValueFactory"></param>
    /// <returns></returns>
    public V AddOrUpdate(K key, ValueFactory addValueFactory, UpdateValueFactory updateValueFactory)
    {
        ArgumentValidation.CheckNull(nameof(key), key);
        ArgumentValidation.CheckNull(nameof(addValueFactory), addValueFactory);
        ArgumentValidation.CheckNull(nameof(updateValueFactory), updateValueFactory);

        while (true)
        {
            var currentDict = _dictionary;
            if (currentDict.TryGetValue(key, out var oldValue))
            {
                var newValue = updateValueFactory(key, oldValue);
                var newDict = new Dictionary<K, V>(currentDict);
                newDict[key] = newValue;

                var oldDict = Interlocked.CompareExchange(ref _dictionary, newDict, currentDict);
                if (oldDict == currentDict)
                    return newValue;
            }
            else
            {
                var newValue = addValueFactory(key);
                var newDict = new Dictionary<K, V>(currentDict);
                newDict.Add(key, newValue);

                var oldDict = Interlocked.CompareExchange(ref _dictionary, newDict, currentDict);
                if (oldDict == currentDict)
                    return newValue;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public bool TryRemove(K key, out V value)
    {
        value = default(V);
        if (key == null)
            return false;

        while (true)
        {
            var currentDict = _dictionary;
            if (!currentDict.TryGetValue(key, out value))
                return false;

            var newDict = new Dictionary<K, V>(currentDict);
            newDict.Remove(key);

            var oldDict = Interlocked.CompareExchange(ref _dictionary, newDict, currentDict);
            if (oldDict == currentDict)
                return true;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public V Remove(K key)
    {
        return TryRemove(key, out var value) ? value : default(V);
    }
    #endregion

    #region 索引器与只读属性（无锁）

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public V this[K key]
    {
        get
        {
            if (key == null)
                throw new ArgumentNullException("key");
            // 无锁读取（volatile保证可见性）
            return _dictionary[key];
        }
        set
        {
            if (key == null)
                throw new ArgumentNullException("key");

            while (true)
            {
                var currentDict = _dictionary;
                var newDict = new Dictionary<K, V>(currentDict);
                newDict[key] = value;

                var oldDict = Interlocked.CompareExchange(ref _dictionary, newDict, currentDict);
                if (oldDict == currentDict)
                    return;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="value"></param>
    public void Set(K key, V value)
    {
        this[key] = value;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <returns></returns>
    public bool ContainsKey(K key)
    {
        if (key == null)
            return false;
        return _dictionary.ContainsKey(key);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public bool TryGetValue(K key, out V value)
    {
        if (key == null)
        {
            value = default(V);
            return false;
        }
        return _dictionary.TryGetValue(key, out value);
    }

    /// <summary>
    /// 
    /// </summary>
    public int Count
    {
        get { return _dictionary.Count; }
    }

    /// <summary>
    /// 
    /// </summary>
    public ICollection<K> Keys
    {
        get
        {
            var currentDict = _dictionary;
            var keys = new K[currentDict.Keys.Count];
            currentDict.Keys.CopyTo(keys, 0);
            return keys;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public ICollection<V> Values
    {
        get
        {
            var currentDict = _dictionary;
            var values = new V[currentDict.Values.Count];
            currentDict.Values.CopyTo(values, 0);
            return values;
        }
    }
    #endregion

    #region ICollection<KeyValuePair<K, V>> 实现

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    void ICollection<KeyValuePair<K, V>>.Add(KeyValuePair<K, V> item)
    {
        Add(item.Key, item.Value);
    }

    /// <summary>
    /// 
    /// </summary>
    public void Clear()
    {
        // 原子替换为空字典
        Interlocked.Exchange(ref _dictionary, new Dictionary<K, V>());
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    bool ICollection<KeyValuePair<K, V>>.Contains(KeyValuePair<K, V> item)
    {
        if (!_dictionary.TryGetValue(item.Key, out var value))
            return false;
        return EqualityComparer<V>.Default.Equals(value, item.Value);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="array"></param>
    /// <param name="index"></param>
    /// <exception cref="ArgumentNullException"></exception>
    public void CopyTo(KeyValuePair<K, V>[] array, int index)
    {
        if (array == null)
            throw new ArgumentNullException("array");

        var currentDict = _dictionary;
        int i = index;
        foreach (var kvp in currentDict)
        {
            array[i++] = kvp;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    bool ICollection<KeyValuePair<K, V>>.IsReadOnly
    {
        get { return false; }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    bool ICollection<KeyValuePair<K, V>>.Remove(KeyValuePair<K, V> item)
    {
        if (!_dictionary.TryGetValue(item.Key, out var currentValue))
            return false;
        if (!EqualityComparer<V>.Default.Equals(currentValue, item.Value))
            return false;
        return TryRemove(item.Key, out _);
    }
    #endregion

    #region IEnumerable 实现（返回快照，无锁）

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public IEnumerator<KeyValuePair<K, V>> GetEnumerator()
    {
        var currentDict = _dictionary;
        var snapshot = new KeyValuePair<K, V>[currentDict.Count];
        int i = 0;
        foreach (var kvp in currentDict)
        {
            snapshot[i++] = kvp;
        }
        return ((IEnumerable<KeyValuePair<K, V>>)snapshot).GetEnumerator();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    #endregion
}