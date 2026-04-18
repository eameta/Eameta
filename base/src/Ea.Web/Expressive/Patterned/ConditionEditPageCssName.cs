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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Web.Css;

namespace Ea.Web.Expressive.Patterned
{
    /// <summary>
    /// 
    /// </summary>
    [EnumCssGroup]
    [GuidAttribute("b7d37403-36ad-4ddb-8709-99f9b17eb731")] //0374d3b7ad36db4d870999f9b17eb731
    public enum ConditionEditPageCssName
    {
        /// <summary>
        /// 表达式树面板呈现
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0374d3b7fe36bc48a584553bac4c747e")]
        ExpressionTreePanel,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "expression-tree")]
        ExpressionTree,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "cell-or")]
        CellOr,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "cell-and")]
        CellAnd,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "cell-not")]
        CellNot,
        /// <summary>
        /// 
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "cell-pattern")]
        CellPattern,
        /// <summary>
        /// 操作面板
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0374d7ed1c816c47837fe348d60f7fa1")]
        OperationPanel,
        /// <summary>
        /// 底部面板
        /// </summary>
        [EnumCssName(EnumCssType.Meta, "0374d7ed49205d459741c92824a172ba")]
        BottomPanel,
        /// <summary>
        /// 运算子
        /// </summary>
        [EnumCssName(EnumCssType.Inbuilt, "operator")]
        Operator
    }
}
