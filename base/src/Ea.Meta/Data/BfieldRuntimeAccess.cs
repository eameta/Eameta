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
    /// 字段运行时的可访问性
    /// </summary>
    public sealed class BfieldRuntimeAccess
    {
        /// <summary>
        /// 字段运行时的可访问性
        /// </summary>
        /// <param name="current"></param>
        /// <param name="isDynamic"></param>
        public BfieldRuntimeAccess(BfieldAccess current, bool isDynamic)
        {
            Current = current;
            IsDynamic = isDynamic;
        }

        /// <summary>
        /// 当前可访问性（因为有动态的可访问性，所以这里是当前数据情况下的可访问性）
        /// </summary>
        public BfieldAccess Current
        {
            get;
            private set;
        }

        /// <summary>
        /// 是否动态（在可写和只读之间切换）
        /// </summary>
        public bool IsDynamic
        {
            get;
            private set;
        }

        /// <summary>
        /// 是否只读不可写
        /// </summary>
        /// <returns></returns>
        public bool IsReadOnly()
        {
            return Current == BfieldAccess.Readable;
        }

        /// <summary>
        /// 是否可读
        /// </summary>
        /// <returns></returns>
        public bool IsReadable()
        {
            return (Current & BfieldAccess.Readable) > 0;
        }

        /// <summary>
        /// 是否可写
        /// </summary>
        /// <returns></returns>
        public bool IsWritable()
        {
            return (Current & BfieldAccess.Writable) > 0;
        }

        /// <summary>
        /// 是否可写或动态可写（禁用于无数据时的判断，有数据时用IsWritable即可）
        /// </summary>
        /// <returns></returns>
        public bool IsWritableOrDynamic()
        {
            return (Current & BfieldAccess.Writable) > 0 || IsDynamic;
        }

        /// <summary>
        /// 是否不可读写
        /// </summary>
        /// <returns></returns>
        public bool IsNone()
        {
            return Current == BfieldAccess.None;
        }

        #region 常用实例

        /// <summary>
        /// 只读
        /// </summary>
        public static readonly BfieldRuntimeAccess ReadOnly = new BfieldRuntimeAccess(BfieldAccess.Readable, false);

        /// <summary>
        /// 可读写，不可切换
        /// </summary>
        public static readonly BfieldRuntimeAccess ReadWriteOnly = new BfieldRuntimeAccess(BfieldAccess.Writable | BfieldAccess.Readable, false);

        /// <summary>
        /// 当前为读，且可切换
        /// </summary>
        public static readonly BfieldRuntimeAccess ReadOrWrite = new BfieldRuntimeAccess(BfieldAccess.Readable, true);

        /// <summary>
        /// 当前为写，且可切换
        /// </summary>
        public static readonly BfieldRuntimeAccess WriteOrRead = new BfieldRuntimeAccess(BfieldAccess.Writable, true);

        /// <summary>
        /// 空
        /// </summary>
        public static readonly BfieldRuntimeAccess None = new BfieldRuntimeAccess(BfieldAccess.None, false);

        #endregion
    }
}
