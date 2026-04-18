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

namespace Ea.Web.UI
{
    /// <summary>
    /// 表单经典布局类型
    /// </summary>
    public enum FormClassicColumnsType
    {
        /// <summary>
        /// 标题和内容各自占整行
        /// </summary>
        Full,
        /// <summary>
        /// 每行1组
        /// </summary>
        One,
        /// <summary>
        /// 每行2组
        /// </summary>
        Two,
        /// <summary>
        /// 每行3组
        /// </summary>
        Three,
        /// <summary>
        /// 每行4组
        /// </summary>
        Four,
        /// <summary>
        /// 每行5组
        /// </summary>
        Five,
        /// <summary>
        /// 自定义
        /// </summary>
        Custom
    }
}
