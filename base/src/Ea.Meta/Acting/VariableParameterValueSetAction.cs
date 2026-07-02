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
using System.Runtime.InteropServices;
using Ea.Customization;
using Ea.Expressive;
using Ea.Individual;
using Ea.Properties;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Acting;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("2c43a103-36ae-41b3-9146-fcd10a7a3d73")] //03a1432cae36b3419146fcd10a7a3d73
public sealed class VariableParameterValueSetAction : Action
{
    /// <summary>
    /// 参数全名
    /// </summary>
    public string GlobalName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public IParameter Parameter
    {
        get;
        private set;
    }

    /// <summary>
    /// 参数值
    /// </summary>
    public Expression Value
    {
        get;
        set;
    }

    #region 初始化

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void InitializeSelf(IRunningContext runningContext)
    {
        base.InitializeSelf(runningContext);
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="expressionContext"></param>
    protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
    {

        // 本身动作为空，主要意义是执行后面的子动作集
        ExecuteChildrenImpl(runningContext, expressionContext);
    }
}