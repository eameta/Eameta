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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 函数分类
    /// </summary>
    public enum FunctionCategory
    {
        /// <summary>
        /// 常用
        /// </summary>
        Usual,
        /// <summary>
        /// 日期时间
        /// </summary>
        DateTime,
        /// <summary>
        /// 数值
        /// </summary>
        Numeric,
        /// <summary>
        /// 文本
        /// </summary>
        Text,
        /// <summary>
        /// 数据
        /// </summary>
        Data,
        /// <summary>
        /// 聚合
        /// </summary>
        Converge,
        /// <summary>
        /// 高级报表
        /// </summary>
        Report,
        /// <summary>
        /// 权限
        /// </summary>
        Purview,
        /// <summary>
        /// WEB
        /// </summary>
        Web,
        /// <summary>
        /// JSON
        /// </summary>
        Json,
        /// <summary>
        /// 二进制
        /// </summary>
        Binary,
        /// <summary>
        /// 安全（加密解密及相关）
        /// </summary>
        Security,
        /// <summary>
        /// 设计类
        /// </summary>
        Design,
        /// <summary>
        /// 其它
        /// </summary>
        Other
    }
}
