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
using Ea.Properties;

namespace Ea.Data
{
    /// <summary>
    /// 分页信息
    /// </summary>
    [Serializable]
    [TypeAbbreviation(nameof(PagingInfo))]
    public sealed class PagingInfo
    {
        // 基本属性
        private readonly int index;
        private readonly int size;
        private readonly int itemCount;
        private readonly bool isInquiringItemCount;

        // 计算属性
        private readonly int number;
        private readonly int firstItemIndex;

        private readonly int pageItemCount;
        private readonly int count;

        #region 初始化

        /// <summary>
        /// 分页信息
        /// </summary>
        public PagingInfo()
            : this(1, 0, -1)
        {
        }

        /// <summary>
        /// 分页信息
        /// </summary>
        /// <param name="size"></param>
        public PagingInfo(int size)
            : this(size, 0, -1)
        {
        }

        /// <summary>
        /// 分页信息
        /// </summary>
        /// <param name="size"></param>
        /// <param name="isInquiringItemCount">是否查询总记录数</param>
        public PagingInfo(int size, bool isInquiringItemCount)
            : this(size, 0, -1, isInquiringItemCount)
        {
        }

        /// <summary>
        /// 分页信息
        /// </summary>
        /// <param name="size"></param>
        /// <param name="index"></param>
        public PagingInfo(int size, int index): this(size, index, -1)
        {
        }

        /// <summary>
        /// 分页信息
        /// </summary>
        /// <param name="size"></param>
        /// <param name="index"></param>
        /// <param name="itemCount"></param>
        public PagingInfo(int size, int index, int itemCount): this(size, index, itemCount, true)
        {
        }

        /// <summary>
        /// 分页信息
        /// </summary>
        /// <param name="size"></param>
        /// <param name="index"></param>
        /// <param name="itemCount"></param>
        /// <param name="isInquiringItemCount"></param>
        public PagingInfo(int size, int index, int itemCount, bool isInquiringItemCount)
        {
            ArgumentValidation.CheckRange(nameof(size), size, 1, Int32.MaxValue);
            ArgumentValidation.CheckRange(nameof(index), index, 0, Int32.MaxValue - 1);

            this.size = size;
            this.index = index;
            number = index + 1;
            this.itemCount = itemCount;
            firstItemIndex = size * index;
            this.isInquiringItemCount = isInquiringItemCount;

            // 记录数小于零，无需继续计算
            if (itemCount < 0)
            {
                return;
            }

            // 记录数等于零，总页数和当前页记录数都为零
            if (itemCount == 0)
            {
                count = 0;
                pageItemCount = 0;
                return;
            }

            // 计算总页数
            count = (itemCount - 1) / size + 1;

            // 规范化页码数据
            // 当页码大于等于1，在总页数不等于零时小于等于总页数
            if (index >= count)
            {
                // 页索引数必须小于总页数
                // 这里用了属性值赋值，触发重算
                this.index = count - 1;
                number = this.index + 1;
                firstItemIndex = size * this.index;
            }

            if (firstItemIndex + size <= itemCount)
            {
                pageItemCount = size;
            }
            else
            {
                pageItemCount = itemCount - firstItemIndex;
            }
        }

        #endregion

        #region 基本属性

        /// <summary>
        /// 页索引
        /// </summary>
        public int Index
        {
            get { return index; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public PagingInfo SetIndex(int value)
        {
            return new PagingInfo(size, value, itemCount, isInquiringItemCount);
        }

        /// <summary>
        /// 页码
        /// </summary>
        public int Number
        {
            get { return number; }
        }

        /// <summary>
        /// 每页记录数
        /// </summary>
        public int Size
        {
            get { return size; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public PagingInfo SetSize(int value)
        {
            return new PagingInfo(value, index, itemCount, isInquiringItemCount);
        }

        /// <summary>
        /// 首记录索引数
        /// </summary>
        public int FirstItemIndex
        {
            get { return firstItemIndex; }
        }

        /// <summary>
        /// 总记录数
        /// </summary>
        public int ItemCount
        {
            get { return itemCount; }
        }

        /// <summary>
        /// 是否查询总记录数
        /// </summary>
        /// <remarks>
        /// 本属性为否时，也会有记录总数，但并不一定准确。在大数据量时，本属性可能导致性能问题，因为会增加一个查询总记录数的查询。
        /// </remarks>
        public bool IsInquiringItemCount
        {
            get => isInquiringItemCount && size < Int32.MaxValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public PagingInfo SetItemCount(int value)
        {
            return new PagingInfo(size, index, value, isInquiringItemCount);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_size"></param>
        /// <param name="_index"></param>
        /// <returns></returns>
        public PagingInfo Change(int _size, int _index)
        {
            return new PagingInfo(_size, _index, itemCount, isInquiringItemCount);
        }

        #endregion

        #region 高级属性

        /// <summary>
        /// 总页数
        /// </summary>
        public int Count
        {
            get { return count; }
        }

        /// <summary>
        /// 当前是否为最后一页
        /// </summary>
        public bool IsLastPage
        {
            get { return itemCount >= 0 && number >= count; }
        }

        /// <summary>
        /// 当前页面记录数
        /// </summary>
        public int PageItemCount
        {
            get { return pageItemCount; }
        }

        /// <summary>
        /// 翻到下一页
        /// </summary>
        /// <returns></returns>
        public PagingInfo Next()
        {
            int nextIndex = index + 1;
            if (nextIndex >= Count)
            {
                return null;
            }
            return new PagingInfo(size, nextIndex, itemCount, false);
        }

        #endregion

        #region 指定要显示的页码项总数，计算页面起始范围（用于分页控件显示）。

        /// <summary>
        /// 指定要显示的页码项总数，计算页面起始范围（用于分页控件显示）。
        /// </summary>
        /// <param name="numberItemCount">页码项总数</param>
        /// <param name="start">起始页码</param>
        /// <param name="end">结束页码</param>
        public void GetNumberRange(int numberItemCount, out int start, out int end)
        {
            numberItemCount = Math.Max(numberItemCount, 2);

            if (numberItemCount >= Count)
            {
                // 当显示页码数小于等于总页数时
                start = 1;
                end = Count;
            }
            else
            {
                start = Number - Convert.ToInt32(Math.Ceiling(numberItemCount/2m)) + 1;
                if (start < 1)
                {
                    start = 1;
                }

                end = start + numberItemCount - 1;
                if (end > Count)
                {
                    end = Count;
                }

                // 处理当前页面处于最后几页的情况，这时候应调整开始位置
                /*
                if ((end - start) < numberItemCount)
                {
                    start = end - numberItemCount;
                    if (start < 1)
                    {
                        start = 1;
                    }
                }*/
            }
        }

        #endregion

        /// <summary>
        /// 获取当前分页段内的集合
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="all"></param>
        /// <param name="pagingInfo"></param>
        /// <returns></returns>
        public T[] GetItems<T>(List<T> all, ref PagingInfo pagingInfo)
        {
            ArgumentValidation.CheckNull(nameof(all), all);
            //PagingInfo pagingInfo = new PagingInfo(size, index, all.Count, IsInquiringItemCount);
            pagingInfo = SetItemCount(all.Count);
            T[] results = new T[pagingInfo.PageItemCount];
            all.CopyTo(pagingInfo.FirstItemIndex, results, 0, pagingInfo.PageItemCount);
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public WritablePagingInfo ToWritable()
        {
            return new WritablePagingInfo(this);
        }

        #region 格式化

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetFormat1()
        {
            return Formatter.String(Resources.TypeRes_Ea_Data_PagingInfo_Format2, ItemCount, FirstItemIndex + 1, FirstItemIndex + PageItemCount);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetFormat2()
        {
            return Formatter.String(Resources.TypeRes_Ea_Data_PagingInfo_Format2, ItemCount, FirstItemIndex + PageItemCount);
        }

        #endregion

        #region 分页方法

        /// <summary>
        /// 分页方式执行传入方法
        /// </summary>
        /// <param name="pageSize"></param>
        /// <param name="handler"></param>
        public static void Page(int pageSize, Func<PagingInfo, PagingInfo> handler)
        {
            ArgumentValidation.CheckRange(nameof(pageSize), pageSize, 1, Int32.MaxValue);
            ArgumentValidation.CheckNull(nameof(handler), handler);

            int pageIndex = 0;
            PagingInfo pageInfo;
            do
            {
                pageInfo = handler(new PagingInfo(pageSize, pageIndex));
                pageIndex++;
            } while (pageIndex < pageInfo.Count);
        }

        #endregion
    }
}