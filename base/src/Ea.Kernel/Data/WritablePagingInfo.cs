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

namespace Ea.Data
{
    /// <summary>
    /// 可读写的分页信息，主要用于数据上下文的绑定替换，解决分页信息无法改写的问题
    /// </summary>
    [DataItemResource]
    [TypeAbbreviation(nameof(WritablePagingInfo))]
    public sealed class WritablePagingInfo
    {
        private PagingInfo value;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="size"></param>
        public WritablePagingInfo(int size)
        {
            value = new PagingInfo(size, true);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pagingInfo"></param>
        internal WritablePagingInfo(PagingInfo pagingInfo)
        {
#if DEBUG
            Debug.AssertIsNotNull(pagingInfo);
#endif
            value = pagingInfo;
        }

        /// <summary>
        /// 
        /// </summary>
        public PagingInfo Value
        {
            get { return value; }
            set
            {
                ArgumentValidation.CheckNull(nameof(value), value);
                this.value = value;
            }
        }

        /// <summary>
        /// 每页记录数
        /// </summary>
        public int Size
        {
            get { return value.Size; }
            set { this.value = this.value.SetSize(value); }
        }

        /// <summary>
        /// 页索引（与页码相关）
        /// </summary>
        public int Index
        {
            get { return value.Index; }
            set { this.value = this.value.SetIndex(value); }
        }

        /// <summary>
        /// 页码
        /// </summary>
        public int Number
        {
            get { return value.Number; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="size"></param>
        /// <param name="index"></param>
        public void Change(int size, int index)
        {
            value = value.Change(size, index);
        }

        /// <summary>
        /// 总页数
        /// </summary>
        public int Count
        {
            get { return value.Count; }
        }

        /// <summary>
        /// 总记录数
        /// </summary>
        public int ItemCount
        {
            get { return value.ItemCount; }
        }

        /// <summary>
        /// 是否查询总记录数
        /// </summary>
        public bool IsInquiringItemCount
        {
            get { return value.IsInquiringItemCount; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="numberItemCount"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        public void GetNumberRange(int numberItemCount, out int start, out int end)
        {
            value.GetNumberRange(numberItemCount, out start, out end);
        }
    }
}
