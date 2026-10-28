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
using System.Text;
using Ea.Collections;
using Ea.Properties;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public static class CUtil
    {
        /// <summary>
        /// 空类型数组
        /// </summary>
        public static readonly Type[] EmptyTypes = Array.Empty<Type>();

        /// <summary>
        /// 空对象数组
        /// </summary>
        public static readonly object[] EmptyObjects = Array.Empty<object>();

        /// <summary>
        /// 空字符串数组
        /// </summary>
        public static readonly string[] EmptyStrings = Array.Empty<string>();

        /// <summary>
        /// 空Comb数组
        /// </summary>
        public static readonly Comb[] EmptyCombs = Array.Empty<Comb>();

        /// <summary>
        /// 
        /// </summary>
        public static readonly int[] EmptyInt32s = Array.Empty<int>();

        /// <summary>
        /// 字节数组
        /// </summary>
        public static readonly byte[] EmptyBytes = Array.Empty<byte>();

        #region 字符串连接

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumerable"></param>
        /// <param name="seperator"></param>
        /// <returns></returns>
        public static string Join(IEnumerable<string> enumerable, string seperator)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            StringBuilder builder = new StringBuilder();
            bool first = true;
            foreach (string item in enumerable)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Append(seperator);
                }
                builder.Append(item);
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumerable"></param>
        /// <param name="seperator"></param>
        /// <returns></returns>
        public static string Join<T>(IEnumerable<T> enumerable, string seperator)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            return InnerJoin(enumerable, seperator, delegate(T item) { return Equals(item, null) ? null : item.ToString(); });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="enumerable"></param>
        /// <param name="seperator"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static string Join<T>(IEnumerable<T> enumerable, string seperator, Converter<T, string> handler)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            ArgumentValidation.CheckNull(nameof(handler), handler);
            return InnerJoin(enumerable, seperator, handler);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="seperator"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        private static string InnerJoin<T>(IEnumerable<T> enumerable, string seperator, Converter<T, string> handler)
        {
            StringBuilder builder = new StringBuilder();
            bool first = true;
            foreach (T item in enumerable)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    builder.Append(seperator);
                }
                builder.Append(handler(item));
            }
            return builder.ToString();
        }

        #endregion

        /// <summary>
        /// 计数
        /// </summary>
        /// <param name="enumerable"></param>
        /// <returns></returns>
        public static int Count<T>(IEnumerable<T> enumerable)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);

            if (enumerable is ICollection<T>)
            {
                return ((ICollection<T>) enumerable).Count;
            }

            int count = 0;
            IEnumerator<T> enumerator = enumerable.GetEnumerator();
            while (enumerator.MoveNext())
            {
                count++;
            }
            return count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <returns></returns>
        public static bool Has<T>(IEnumerable<T> enumerable)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);

            if (enumerable is ICollection<T>)
            {
                return ((ICollection<T>) enumerable).Count > 0;
            }

            return enumerable.GetEnumerator().MoveNext();
        }

        #region 获取集合中的第一个成员

        /// <summary>
        /// 获取集合中的第一个成员（找不到时抛出异常）
        /// </summary>
        /// <param name="enumerable"></param>
        /// <returns></returns>
        public static T First<T>(IEnumerable enumerable)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);

            return InternalFirst<T>(enumerable, null, false);
        }

        /// <summary>
        /// 获取集合中的第一个成员（找不到时抛出异常）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <returns></returns>
        public static T First<T>(IEnumerable<T> enumerable)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            return InternalFirst<T>(enumerable, null, true);
        }

        /// <summary>
        /// 获取集合中的第一个成员（找不到时抛出异常或返回空值）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="throwIfEmpty"></param>
        /// <returns></returns>
        public static T First<T>(IEnumerable<T> enumerable, bool throwIfEmpty)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            return InternalFirst<T>(enumerable, null, throwIfEmpty);
        }

        /// <summary>
        /// 获取集合中符合条件的第一个成员（找不到时抛出异常）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public static T First<T>(IEnumerable<T> enumerable, Predicate<T> predicate)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            return InternalFirst(enumerable, predicate, true);
        }

        /// <summary>
        /// 获取集合中符合条件的第一个成员
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="throwIfEmpty">集合为空时抛出异常</param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public static T First<T>(IEnumerable<T> enumerable, Predicate<T> predicate, bool throwIfEmpty)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            return InternalFirst(enumerable, predicate, throwIfEmpty);
        }

        /// <summary>
        /// 获取集合中的第一个成员
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="ignoreIfEmpty"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        private static T InternalFirst<T>(IEnumerable enumerable, Predicate<T> predicate, bool ignoreIfEmpty)
        {
#if DEBUG
            Debug.AssertIsNotNull(enumerable);
#endif

            IList list;
            if ((list = enumerable as IList) != null)
            {
                int count;
                if ((count = list.Count) > 0)
                {
                    if (predicate == null)
                    {
                        return (T) list[0];
                    }

                    for (int i = 0; i < count; i++)
                    {
                        T item = (T) list[i];
                        if (predicate(item))
                        {
                            return item;
                        }
                    }
                }
            }
            else
            {
                IEnumerator enumerator = enumerable.GetEnumerator();
                if (predicate == null)
                {
                    if (enumerator.MoveNext())
                    {
                        return (T) enumerator.Current;
                    }
                }
                else
                {
                    while (enumerator.MoveNext())
                    {
                        T item = (T) enumerator.Current;
                        if (predicate(item))
                        {
                            return item;
                        }
                    }
                }
            }

            if (ignoreIfEmpty)
            {
                return default(T);
            }
            throw new ArgumentException(Resources.Ex_Ea_CUtil_First__IsEmpty, "enumerable");
        }

        #endregion

        #region 获取集合中的最后一个成员

        /// <summary>
        /// 获取集合中的最后一个成员（找不到时抛出异常）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <returns></returns>
        public static T Last<T>(IEnumerable enumerable)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            return InternalLast<T>(enumerable, false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <returns></returns>
        public static T Last<T>(IEnumerable<T> enumerable)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            return InternalLast<T>(enumerable, false);
        }

        /// <summary>
        /// 获取集合中的最后一个成员
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="ignoreIfEmpty"></param>
        /// <returns></returns>
        public static T Last<T>(IEnumerable enumerable, bool ignoreIfEmpty)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            return InternalLast<T>(enumerable, ignoreIfEmpty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="ignoreIfEmpty"></param>
        /// <returns></returns>
        public static T Last<T>(IEnumerable<T> enumerable, bool ignoreIfEmpty)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            return InternalLast<T>(enumerable, ignoreIfEmpty);
        }

        /// <summary>
        /// 获取集合中的最后一个成员
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="ignoreIfEmpty"></param>
        /// <returns></returns>
        private static T InternalLast<T>(IEnumerable enumerable, bool ignoreIfEmpty)
        {
#if DEBUG
            Debug.AssertIsNotNull(enumerable);
#endif

            IList list;
            if ((list = enumerable as IList) != null)
            {
                int count;
                if ((count = list.Count) > 0)
                {
                    return (T) list[count - 1];
                }
            }
            else
            {
                IEnumerator enumerator = enumerable.GetEnumerator();
                if (enumerator.MoveNext())
                {
                    object last = enumerator.Current;
                    while (enumerator.MoveNext())
                    {
                        last = enumerator.Current;
                    }
                    return (T) last;
                }
            }

            if (ignoreIfEmpty)
            {
                return default(T);
            }

            throw new ArgumentException(Resources.Ex_Ea_CUtil_Last__IsEmpty, "enumerable");
        }

        #endregion

        #region 移动

        /// <summary>
        /// 移动列表内的成员
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <param name="start">首个待移动成员索引</param>
        /// <param name="count">待移动成员数</param>
        /// <param name="target">目标位置索引，0表示最前面，大于最末索引表示移动到最后</param>
        /// <returns></returns>
        public static bool Move<T>(List<T> list, int start, int count, int target)
        {
            ArgumentValidation.CheckNull("list", list);
            int listCount = list.Count;
            ArgumentValidation.CheckRange("start", start, 0, listCount - 1);
            ArgumentValidation.CheckRange("count", count, 1, listCount - start);
            ArgumentValidation.CheckRange("target", target, 0, Int32.MaxValue);

            // 当前位置与目标位置相同，或目标位置处于待移动集合内
            if (start == target || (start < target && start + count >= target))
            {
                return false;
            }

            if (start < target)
            {
                // 向后移动的情况
                target = Math.Min(listCount, target);
                for (int i = 0; i < count; i++)
                {
                    list.Insert(target, list[start]);
                    list.RemoveAt(start);
                }
            }
            else
            {
                // 向前移动的情况
                for (int i = 0; i < count; i++)
                {
                    int current = start + i;
                    T moving = list[current];
                    list.RemoveAt(current);
                    list.Insert(target + i, moving);
                }
            }

            return true;
        }

        #endregion

        #region 重排

        /// <summary>
        /// 重排
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list">待排序列表</param>
        /// <param name="originalPositions">以原位置信息表示的新顺序</param>
        public static void Reorder<T>(List<T> list, List<int> originalPositions)
        {
            ArgumentValidation.CheckNull("list", list);
            ArgumentValidation.CheckNull("originalPositions", originalPositions);
            ArgumentValidation.CheckEqual("list.Count", list.Count, originalPositions.Count);
            InnerReorder(list, delegate(int newIndex) { return originalPositions[newIndex]; });
        }

        /// <summary>
        /// 重排
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list">待排序列表</param>
        /// <param name="originalPositions">以原位置信息表示的新顺序</param>
        public static void Reorder<T>(List<T> list, int[] originalPositions)
        {
            ArgumentValidation.CheckNull("list", list);
            ArgumentValidation.CheckNull("originalPositions", originalPositions);
            ArgumentValidation.CheckEqual("originalPositions.Length", list.Count, originalPositions.Length);
            InnerReorder(list, delegate(int newIndex) { return originalPositions[newIndex]; });
        }

        /// <summary>
        /// 重排
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <param name="originalPositionHandler"></param>
        private static void InnerReorder<T>(List<T> list, Func<int, int> originalPositionHandler)
        {
            int length = list.Count;
            for (int i = 0; i < length; i++)
            {
                list.Add(list[originalPositionHandler(i)]);
            }
            list.RemoveRange(0, length);
        }

        #endregion

        #region 去掉重复成员，同时去掉空引用成员

        /// <summary>
        /// 去掉重复成员，同时去掉空引用成员
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <returns></returns>
        public static List<T> Unique<T>(IEnumerable enumerable)
        {
            if (enumerable == null)
            {
                throw new ArgumentNullException(nameof(enumerable));
            }
            return InternalUnique<T>(enumerable);
        }

        /// <summary>
        /// 去掉重复成员，同时去掉空引用成员
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <returns></returns>
        public static List<T> Unique<T>(IEnumerable<T> enumerable)
        {
            if (enumerable == null)
            {
                throw new ArgumentNullException(nameof(enumerable));
            }
            return InternalUnique<T>(enumerable);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <returns></returns>
        private static List<T> InternalUnique<T>(IEnumerable enumerable)
        {
            ICollection collection = enumerable as ICollection;
            List<T> results = collection != null ? new List<T>(collection.Count) : new List<T>();

            Hashtable hashtable = new Hashtable();
            foreach (object item in enumerable)
            {
                if (item == null || hashtable.ContainsKey(item))
                {
                    continue;
                }

                results.Add((T) item);
                hashtable.Add(item, null);
            }

            if (collection != null)
            {
                results.TrimExcess();
            }
            return results;
        }

        #endregion

        #region 去掉指定成员

        /// <summary>
        /// 去掉指定成员
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public static List<T> Without<T>(IEnumerable<T> enumerable, T target)
        {
            ArgumentValidation.CheckNull(nameof(enumerable), enumerable);
            List<T> results = new List<T>();
            foreach (T item in enumerable)
            {
                if (!Equals(item, target))
                {
                    results.Add(item);
                }
            }
            return results;
        }

        /// <summary>
        /// 去掉指定成员
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="array"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public static T[] Without<T>(T[] array, T target)
        {
            if (array == null || array.Length == 0)
            {
                return array;
            }

            List<T> results = new List<T>();
            foreach (T item in array)
            {
                if (!Equals(item, target))
                {
                    results.Add(item);
                }
            }
            return results.ToArray();
        }

        #endregion

        #region 字典及多重字典

        /// <summary>
        /// 确保字典中存在指定键值的值
        /// </summary>
        /// <typeparam name="TK"></typeparam>
        /// <typeparam name="TV"></typeparam>
        /// <param name="dict"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static TV EnsureGet<TK, TV>(IDictionary<TK, TV> dict, TK key) where TV : new()
        {
            TV value;
            if (!dict.TryGetValue(key, out value))
            {
                dict.Add(key, value = new TV());
            }
            return value;
        }

        /// <summary>
        /// 确保字典中存在指定键值的值
        /// </summary>
        /// <typeparam name="TK1"></typeparam>
        /// <typeparam name="TK2"></typeparam>
        /// <typeparam name="TV"></typeparam>
        /// <param name="dict"></param>
        /// <param name="key1"></param>
        /// <param name="key2"></param>
        /// <returns></returns>
        public static TV EnsureGet<TK1, TK2, TV>(IDictionary<TK1, IDictionary<TK2, TV>> dict, TK1 key1, TK2 key2) where TV: new()
        {
            IDictionary<TK2, TV> dict2;
            if (!dict.TryGetValue(key1, out dict2))
            {
                dict.Add(key1, dict2 = new Dictionary<TK2, TV>());
                TV v;
                dict2.Add(key2, v = new TV());
                return v;
            }

            TV value;
            if (!dict2.TryGetValue(key2, out value))
            {
                dict2.Add(key2, value = new TV());
            }
            return value;
        }

        /// <summary>
        /// 字典中确保指定键值的值
        /// </summary>
        /// <typeparam name="TK1"></typeparam>
        /// <typeparam name="TK2"></typeparam>
        /// <typeparam name="TV"></typeparam>
        /// <param name="dict"></param>
        /// <param name="key1"></param>
        /// <param name="key2"></param>
        /// <param name="value"></param>
        public static void EnsureAdd<TK1, TK2, TV>(IDictionary<TK1, IDictionary<TK2, TV>> dict, TK1 key1, TK2 key2, TV value)
        {
            IDictionary<TK2, TV> dict2;
            if (!dict.TryGetValue(key1, out dict2))
            {
                dict.Add(key1, dict2 = new Dictionary<TK2, TV>());
            }
            dict2.Add(key2, value);
        }

        /// <summary>
        /// 尝试从多重字典中获取
        /// </summary>
        /// <typeparam name="TK1"></typeparam>
        /// <typeparam name="TK2"></typeparam>
        /// <typeparam name="TV"></typeparam>
        /// <param name="dict"></param>
        /// <param name="key1"></param>
        /// <param name="key2"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool TryGet<TK1, TK2, TV>(IDictionary<TK1, IDictionary<TK2, TV>> dict, TK1 key1, TK2 key2, out TV value)
        {
            IDictionary<TK2, TV> dict2;
            if (dict.TryGetValue(key1, out dict2))
            {
                return dict2.TryGetValue(key2, out value);
            }
            value = default(TV);
            return false;
        }

        /// <summary>
        /// 确保字典中存在指定键值的值
        /// </summary>
        /// <typeparam name="TK"></typeparam>
        /// <typeparam name="TV"></typeparam>
        /// <param name="dict"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static List<TV> EnsureList<TK, TV>(IDictionary<TK, List<TV>> dict, TK key)
        {
            List<TV> value;
            if (!dict.TryGetValue(key, out value))
            {
                dict.Add(key, value = new List<TV>());
            }
            return value;
        }

        /// <summary>
        /// 确保字典中存在指定键值的值
        /// </summary>
        /// <typeparam name="TK"></typeparam>
        /// <typeparam name="TV"></typeparam>
        /// <param name="dict"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static HashSet<TV> EnsureHashSet<TK, TV>(IDictionary<TK, HashSet<TV>> dict, TK key)
        {
            HashSet<TV> value;
            if (!dict.TryGetValue(key, out value))
            {
                dict.Add(key, value = new HashSet<TV>());
            }
            return value;
        }

        #endregion

        #region 字典键列表及多重字典键列表

        /// <summary>
        /// 确保字典键列表中存在指定键值的值
        /// </summary>
        /// <typeparam name="TK"></typeparam>
        /// <typeparam name="TV"></typeparam>
        /// <param name="dict"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static TV EnsureGet<TK, TV>(ListKey<TK, TV> dict, TK key) where TV : new()
        {
            TV value;
            if (!dict.TryGetValue(key, out value))
            {
                dict.Add(key, value = new TV());
            }
            return value;
        }

        /// <summary>
        /// 确保字典键列表中存在指定键值的值
        /// </summary>
        /// <typeparam name="TK1"></typeparam>
        /// <typeparam name="TK2"></typeparam>
        /// <typeparam name="TV"></typeparam>
        /// <param name="dict"></param>
        /// <param name="key1"></param>
        /// <param name="key2"></param>
        /// <returns></returns>
        public static TV EnsureGet<TK1, TK2, TV>(ListKey<TK1, ListKey<TK2, TV>> dict, TK1 key1, TK2 key2) where TV : new()
        {
            ListKey<TK2, TV> dict2;
            if (!dict.TryGetValue(key1, out dict2))
            {
                dict.Add(key1, dict2 = new ListKey<TK2, TV>());
                TV v;
                dict2.Add(key2, v = new TV());
                return v;
            }

            TV value;
            if (!dict2.TryGetValue(key2, out value))
            {
                dict2.Add(key2, value = new TV());
            }
            return value;
        }

        /// <summary>
        /// 尝试从多重字典键列表中获取
        /// </summary>
        /// <typeparam name="TK1"></typeparam>
        /// <typeparam name="TK2"></typeparam>
        /// <typeparam name="TV"></typeparam>
        /// <param name="dict"></param>
        /// <param name="key1"></param>
        /// <param name="key2"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool TryGet<TK1, TK2, TV>(ListKey<TK1, ListKey<TK2, TV>> dict, TK1 key1, TK2 key2, out TV value)
        {
            ListKey<TK2, TV> dict2;
            if (dict.TryGetValue(key1, out dict2))
            {
                return dict2.TryGetValue(key2, out value);
            }
            value = default(TV);
            return false;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="hashSet"></param>
        /// <param name="enumerable"></param>
        public static void BatchAdd<T>(HashSet<T> hashSet, IEnumerable<T> enumerable)
        {
            foreach(T item in enumerable)
            {
                if (!hashSet.Contains(item))
                {
                    hashSet.Add(item);
                }
            }
        }

        /// <summary>
        /// 两个数组是否有相同交集（即是否有相同的成员）
        /// </summary>
        /// <param name="array1"></param>
        /// <param name="array2"></param>
        /// <returns></returns>
        public static bool HasIntersection(string[] array1, string[] array2)
        {
            if (array1 == null || array1.Length == 0 || array2 == null || array2.Length == 0)
            {
                return false;
            }

            foreach(string item1 in array1)
            {
                foreach(string item2 in array2)
                {
                    if (item1 == item2)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// 简单合并两个数组为新数组
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="array1"></param>
        /// <param name="array2"></param>
        /// <returns></returns>
        public static T[] Merge<T>(T[] array1, T[] array2)
        {
            if (array1 == null)
            {
                return array2 == null ? null : (T[]) array2.Clone();
            }

            if (array2 == null)
            {
                return (T[]) array1.Clone();
            }

            T[] results = new T[array1.Length + array2.Length];
            Array.Copy(array1, 0, results, 0, array1.Length);
            Array.Copy(array2, 0, results, array1.Length, array2.Length);
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="handler"></param>
        public static void ForEach<T>(IEnumerable<T> enumerable, Action<T> handler)
        {
            ArgumentValidation.CheckNull("enumerable", enumerable);
            ArgumentValidation.CheckNull("handler", handler);
            foreach (T item in enumerable)
            {
                handler(item);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="handler"></param>
        public static void ForEach<T>(IEnumerable<T> enumerable, Action<T, int> handler)
        {
            ArgumentValidation.CheckNull("enumerable", enumerable);
            ArgumentValidation.CheckNull("handler", handler);
            int index = 0;
            foreach(T item in enumerable)
            {
                handler(item, index++);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static bool TrueForAny<T>(IEnumerable<T> enumerable, Predicate<T> handler)
        {
            if (enumerable == null)
            {
                return false;
            }

            ArgumentValidation.CheckNull("handler", handler);
            foreach(T item in enumerable)
            {
                if (handler(item))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <returns></returns>
        public static IList<T> AsReadOnly<T>(params T[] enumerable)
        {
            return new List<T>(enumerable).AsReadOnly();
        }

        #region 转换

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TA"></typeparam>
        /// <typeparam name="TB"></typeparam>
        /// <param name="enumerable"></param>
        /// <returns></returns>
        public static List<TB> Convert<TA, TB>(IEnumerable<TA> enumerable)
        {
// ReSharper disable RedundantTypeArgumentsOfMethod
            return Convert<TA, TB>(enumerable, delegate(TA a) { return (TB) (object) a; });
// ReSharper restore RedundantTypeArgumentsOfMethod
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TA"></typeparam>
        /// <typeparam name="TB"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="converter"></param>
        /// <returns></returns>
        public static List<TB> Convert<TA, TB>(IEnumerable<TA> enumerable, Func<TA, TB> converter)
        {
            if (enumerable == null)
            {
                return null;
            }

            ArgumentValidation.CheckNull("converter", converter);

            List<TB> results = new List<TB>();
            foreach (TA a in enumerable)
            {
                results.Add(converter(a));
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="nullAsEmpty"></param>
        /// <returns></returns>
        public static List<string> ConvertString<T>(IEnumerable<T> enumerable, bool nullAsEmpty)
        {
            if (enumerable == null)
            {
                return nullAsEmpty ? new List<string>() : null;
            }

            List<string> list = new List<string>();
            foreach(T item in enumerable)
            {
                list.Add(item == null ? null : item.ToString());
            }
            return list;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public static bool Contains<T>(IEnumerable<T> enumerable, T target)
        {
            if (enumerable == null)
            {
                return false;
            }

            foreach (T item in enumerable)
            {
                if (Equals(item, target))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static List<T> Filter<T>(IEnumerable<T> enumerable, Predicate<T> handler)
        {
            ArgumentValidation.CheckNull("enumerable", enumerable);
            ArgumentValidation.CheckNull("handler", handler);

            ICollection collection = enumerable as ICollection;
            List<T> results = (collection == null ? new List<T>() : new List<T>(collection.Count));

            foreach (T item in enumerable)
            {
                if (handler(item))
                {
                    results.Add(item);
                }
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="handler"></param>
        /// <returns></returns>
        public static int Count<T>(IEnumerable<T> enumerable, Predicate<T> handler)
        {
            ArgumentValidation.CheckNull("enumerable", enumerable);
            ArgumentValidation.CheckNull("handler", handler);
            int counter = 0;
            foreach (T item in enumerable)
            {
                if (handler(item))
                {
                    counter++;
                }
            }
            return counter;
        }

        /// <summary>
        /// 组合两个字节数组
        /// </summary>
        /// <param name="buffer1"></param>
        /// <param name="buffer2"></param>
        /// <returns></returns>
        public static byte[] CombineBytes(byte[] buffer1, byte[] buffer2)
        {
            ArgumentValidation.CheckNull("buffer1", buffer1);
            ArgumentValidation.CheckNull("buffer2", buffer2);

            byte[] combinedBytes = new byte[buffer1.Length + buffer2.Length];
            Buffer.BlockCopy(buffer1, 0, combinedBytes, 0, buffer1.Length);
            Buffer.BlockCopy(buffer2, 0, combinedBytes, buffer1.Length, buffer2.Length);

            return combinedBytes;
        }

        /// <summary>
        /// 将集合转换为字典
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="keyConverter"></param>
        /// <returns></returns>
        public static Dictionary<TKey, TValue> ToDict<TKey, TValue>(IEnumerable<TValue> enumerable, Converter<TValue, TKey> keyConverter)
        {
            ArgumentValidation.CheckNull("enumerable", enumerable);
            ArgumentValidation.CheckNull("keyConverter", keyConverter);
            Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();
            foreach (TValue value in enumerable)
            {
                TKey key = keyConverter(value);
                dictionary.Add(key, value);
            }
            return dictionary;
        }

        /// <summary>
        /// 将集合转换为字典列表
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="keyConverter"></param>
        /// <returns></returns>
        public static Dictionary<TKey, List<TValue>> ToDictList<TKey, TValue>(IEnumerable<TValue> enumerable, Converter<TValue, TKey> keyConverter)
        {
            ArgumentValidation.CheckNull("enumerable", enumerable);
            ArgumentValidation.CheckNull("keyConverter", keyConverter);
            Dictionary<TKey, List<TValue>> dictionary = new Dictionary<TKey, List<TValue>>();
            foreach (TValue value in enumerable)
            {
                TKey key = keyConverter(value);
                List<TValue> list;
                if (!dictionary.TryGetValue(key, out list))
                {
                    list = new List<TValue>();
                    dictionary.Add(key, list);
                }

                list.Add(value);
            }
            return dictionary;
        }

        /// <summary>
        /// 将集合转换为字典列表
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="enumerable"></param>
        /// <param name="keyConverter"></param>
        /// <returns></returns>
        public static Dictionary<TKey, List<TValue>> ToDictList<TKey, TValue>(IEnumerable enumerable, Converter<TValue, TKey> keyConverter)
        {
            ArgumentValidation.CheckNull("enumerable", enumerable);
            ArgumentValidation.CheckNull("keyConverter", keyConverter);

            Dictionary<TKey, List<TValue>> dictionary = new Dictionary<TKey, List<TValue>>();
            foreach (TValue value in enumerable)
            {
                TKey key = keyConverter(value);
                List<TValue> list;
                if (!dictionary.TryGetValue(key, out list))
                {
                    list = new List<TValue>();
                    dictionary.Add(key, list);
                }

                list.Add(value);
            }
            return dictionary;
        }
    }
}