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

namespace Ea
{
    /// <summary>
    /// 强类型数据应实现的接口
    /// </summary>
    public interface IPlainSerializer
    {
        /// <summary>
        /// 数据类型
        /// </summary>
        Type Type
        {
            get;
        }

        /// <summary>
        /// 序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        string Serialize( Kernel kernel, object value );

        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        object Deserialize( Kernel kernel, string text );
    }
}
