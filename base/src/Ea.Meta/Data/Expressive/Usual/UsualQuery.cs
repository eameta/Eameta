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

using Ea.Authorization;
using Ea.Expressive;
using Ea.Meta;
using Ea.Properties;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Expressive.Usual;

/// <summary>
/// 常用查询
/// </summary>
[XmlSerializable]
[GuidAttribute("045d9f03-2fac-46bc-a3ae-32d51e551b1c")] //039f5d04ac2fbc46a3ae32d51e551b1c
public sealed class UsualQuery: PrimaryMetaModelWithDisplayNameCombIdentified
{
    /// <summary>
    /// 
    /// </summary>
    internal const string META_PATH_ROOT = @$"Expressive\{nameof(UsualQuery)}";

    private ExpressionResource expressionResource;

    /// <summary>
    /// 
    /// </summary>
    public string EntityName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public Bentity Bentity
    {
        get;
        private set;
    }

    /// <summary>
    /// 查询条件
    /// </summary>
    public Expression Condition
    {
        get;
        set;
    }

    /// <summary>
    /// 默认排序
    /// </summary>
    public OrderCollection DefaultOrders
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public override ExpressionResource ExpressionResource => expressionResource;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        Bentity = runningContext.Service<IBentityService>().Get(EntityName);

        expressionResource = new ExpressionResource(Bentity.GetDynamicExpressionResource(runningContext));
        expressionResource.Queriables.Set(Bentity.SourcePrefix);
    }

    #region 模型方法

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override string BuildMetaPath()
    {
        return MetaUtil.Combine(META_PATH_ROOT, Id.ToString());
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="targetModel"></param>
    /// <returns></returns>
    protected override (MetaModelDependentLevel Level, IMetaModel Model) ParsePrimaryDependantLevel(IRunningContext runningContext, IMetaModel targetModel)
    {
        (MetaModelDependentLevel level, IMetaModel model) = base.ParsePrimaryDependantLevel(runningContext, targetModel);
        if (level == MetaModelDependentLevel.Strong)
        {
            return (level, model);
        }

        if (MetaUtil.IsSameKey(targetModel, Bentity))
        {
            return (MaxDependentLevel(level, MetaModelDependentLevel.Strong), this);
        }
        return (MetaModelDependentLevel.None, this);
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="bentity1"></param>
    /// <param name="bentity2"></param>
    /// <returns></returns>
    public static int Compare(IRunningContext runningContext, UsualQuery query1, UsualQuery query2)
    {
        int result = string.Compare(query1.DisplayName.Get(runningContext), query2.DisplayName.Get(runningContext), true);
        if (result != 0)
        {
            return result;
        }

        result = Bentity.Compare(runningContext, query1.Bentity, query2.Bentity);
        if (result != 0)
        {
            return result;
        }

        return query1.Id.CompareTo(query2.Id);
    }
}
