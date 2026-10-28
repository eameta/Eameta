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
using System.Text;
using Ea.Data;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public sealed class DateTimeRanges: IEnumerable<DateTimeRange>
    {
        private readonly DateTimePrecise precise = DateTimePrecise.Second;
        private readonly TimeSpan unit;
        private readonly List<DateTimeRange> list = new List<DateTimeRange>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="precise"></param>
        public DateTimeRanges(DateTimePrecise precise)
        {
            this.precise = precise;
            unit = DateTimeUtil.GetUnit(precise);
        }

        /// <summary>
        /// 精度（默认为秒）
        /// </summary>
        public DateTimePrecise Precise
        {
            get { return precise; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return list.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public DateTimeRange GetFirst()
        {
            return list.Count > 0 ? list[0] : null;
        }

        /// <summary>
        /// 返回与指定范围重叠的第一个时间范围，找不到是返回空引用
        /// </summary>
        /// <param name="range"></param>
        /// <returns></returns>
        public DateTimeRange GetFirst(DateTimeRange range)
        {
            ArgumentValidation.CheckNull("range", range);
            foreach (DateTimeRange member in list)
            {
                if (member.IsOverlapped(range))
                {
                    return member;
                }
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public DateTimeRange GetLast()
        {
            return list.Count > 0 ? list[list.Count - 1] : null;
        }

        /// <summary>
        /// 获取包含指定时间点的时间范围，找不到时返回空引用
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public DateTimeRange Get(DateTime dateTime)
        {
            foreach(DateTimeRange member in list)
            {
                if (member.Contains(dateTime))
                {
                    return member;
                }
            }
            return null;
        }

        #region 合并

        /// <summary>
        /// 
        /// </summary>
        /// <param name="range"></param>
        public void Add(DateTimeRange range)
        {
            ArgumentValidation.CheckNull("range", range);

            int memberCount = list.Count;

            DateTimeRange begin = null, end = null;
            int beginIndex = -1, endIndex = -1;
            for (int i = 0; i < memberCount; i++)
            {
                DateTimeRange member = list[i];
                if (member.IsOverlapped(range))
                {
                    if (begin == null)
                    {
                        begin = member;
                        beginIndex = i;
                    }
                    end = member;
                    endIndex = i;
                }
                else
                {
                    // 已有重叠，现已越过重叠区
                    if (begin != null)
                    {
                        break;
                    }

                    // 无重叠，且刚到插入点
                    if (range.End < member.Start)
                    {
                        InsertAt(i, range);
                        return;
                    }
                }
            }

            if (begin == null)
            {
                // 插入到最后
                InsertAt(memberCount, range);
                return;
            }

            // 处理有重叠的情况
            DateTimeRange mergedRange = new DateTimeRange(DateTimeUtil.Min(range.Start, begin.Start), DateTimeUtil.Max(range.End, end.End));
            list.RemoveRange(beginIndex, endIndex - beginIndex + 1);
            InsertAt(beginIndex, mergedRange);
        }

        /// <summary>
        /// 插入到指定位置，并判断与插入位置前后的范围是否可合并
        /// </summary>
        /// <param name="index"></param>
        /// <param name="range"></param>
        private void InsertAt(int index, DateTimeRange range)
        {
            DateTime begin = range.Start, end = range.End;
            int removeStart = 0, removeCount = 0;

            if (index > 0)
            {
                int previousIndex = index - 1;
                DateTimeRange previous = list[previousIndex];
                if ((range.Start - previous.End) <= unit)
                {
                    begin = previous.Start;
                    removeStart = previousIndex;
                    removeCount++;
                }
            }

            if (index < list.Count)
            {
                DateTimeRange next = list[index];
                if ((next.Start - range.End) <= unit)
                {
                    end = next.End;
                    removeCount++;
                }
            }

            if (removeCount > 0)
            {
                list.RemoveRange(removeStart, removeCount);
                list.Add(new DateTimeRange(begin, end));
            }
            else
            {
                list.Insert(index, range);
            }
        }

        #endregion

        #region 交集

        /// <summary>
        /// 交集
        /// </summary>
        /// <param name="range"></param>
        public void Intersect(DateTimeRange range)
        {
            ArgumentValidation.CheckNull("range", range);

            List<DateTimeRange> intersections = new List<DateTimeRange>(list.Count);
            foreach (DateTimeRange member in list)
            {
                DateTimeRange intersection = member.Intersect(range);
                if (intersection == null)
                {
                    if (intersections.Count > 0)
                    {
                        break;
                    }
                    continue;
                }
                intersections.Add(intersection);
            }

            list.Clear();
            list.AddRange(intersections);
        }

        #endregion

        #region IEnumerator 成员

        IEnumerator<DateTimeRange> IEnumerable<DateTimeRange>.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return ToString(precise);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_precise"></param>
        /// <returns></returns>
        public string ToString(DateTimePrecise _precise)
        {
            return CUtil.Join(list, ",", delegate(DateTimeRange range)
                                                      {
                                                          return range.ToString(_precise);
                                                      });
        }
    }
}
