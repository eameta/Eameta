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
using Ea.Data.Expressive;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Globalization;
using Ea.Operational;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Inner;

/// <summary>
/// 
/// </summary>
[XmlSerializable]
[GuidAttribute("63399403-950a-48ec-9543-def78e4d4bad")] //039439630a95ec489543def78e4d4bad
public sealed class BentityScalar : PrimaryMetaModelWithCombIdentified
{
    /// <summary>
    /// 
    /// </summary>
    public const string META_PATH_ROOT = @"Data\Scalar";

    /// <summary>
    /// 表
    /// </summary>
    public string EntityName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public Bentity Bentity
    {
        get;
        private set;
    }

    /// <summary>
    /// 
    /// </summary>
    public Comb OperationId
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public BentityOperation Operation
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
    /// 排序条件
    /// </summary>
    public OrderCollection Orders
    {
        get;
        set;
    }

    /// <summary>
    /// 值
    /// </summary>
    public Expression Value
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    private bool HasAggregation
    {
        get;
        set;
    }

    /// <summary>
    /// 是否是用户型标量
    /// </summary>
    [XmlIgnoreValue(false)]
    public bool IsUser
    {
        get;
        set;
    }

    /// <summary>
    /// 补充侦听字段名
    /// </summary>
    public string[] ListenFieldNames { get; set; }

    /// <summary>
    /// 侦听字段
    /// </summary>
    [XmlIgnore]
    public EntityFieldBits ListenFields
    {
        get;
        private set;
    }

    #region 验证

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    public void Check(IRunningContext runningContext)
    {
        // 关联条件很难分析中间表的数据变化对目标表的影响

        ResourceManager rm = runningContext.Resource;
        string msg = "{0}不允许使用负向关联开头的表达式";

        if (!IsValid(Condition))
        {
            throw new ValidatingException(string.Format(msg, rm.GetPropertyString<BentityScalar>(nameof(Condition))));
        }

        // 注意：值的必填校验不在这里做。Check 在配置加载（Initialize）时也会跑，
        // 一旦存量配置里有空值，就会卡住平台加载。必填只在保存时校验，见设计器的 Add/Modify。
        if (!IsValid(Value))
        {
            throw new ValidatingException(string.Format(msg, rm.GetPropertyString<BentityScalar>(nameof(Value))));
        }

        if (!IsValid(Orders))
        {
            throw new ValidatingException(string.Format(msg, rm.GetPropertyString<BentityScalar>(nameof(Orders))));
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="expression"></param>
    /// <returns></returns>
    public static bool IsValid(Expression expression)
    {
        if (Expression.IsNullOrEmpty(expression))
        {
            return true;
        }

        foreach (VariableExpression variableExpression in VariableExpression.FindAll(expression))
        {
            if (!string.IsNullOrEmpty(variableExpression.VariableName.JoinPrefix) && variableExpression.VariableName.JoinPrefix.StartsWith("-"))
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="orders"></param>
    /// <returns></returns>
    public static bool IsValid(OrderCollection orders)
    {
        if (orders == null)
        {
            return true;
        }

        foreach (Order order in orders)
        {
            if (!IsValid(order.Expression))
            {
                return false;
            }
        }
        return true;
    }

    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);

        Check(runningContext);

        Bentity = runningContext.Service<IBentityService>().Get(EntityName);
        if (!OperationId.IsEmpty)
        {
            Operation = runningContext.Service<IOperationService>().Get<BentityOperation>(OperationId);
        }

        HasAggregation = DataExpression.CheckAggregation(Value);

        ListenFields = new EntityFieldBits(Bentity.Entity);
        VariableExpression.ForEach(Condition, delegate(VariableExpression variableExpression)
        {
            ListenFields.Set(variableExpression.VariableName.FieldName, true);
            return true;
        });
        VariableExpression.ForEach(Value, delegate (VariableExpression variableExpression)
        {
            ListenFields.Set(variableExpression.VariableName.FieldName, true);
            return true;
        });
        if (Orders != null)
        {
            foreach (Order order in Orders)
            {
                VariableExpression.ForEach(order.Expression, delegate (VariableExpression variableExpression)
                {
                    ListenFields.Set(variableExpression.VariableName.FieldName, true);
                    return true;
                });
            }
        }

        if (ListenFieldNames != null)
        {
            foreach (string fieldName in ListenFieldNames)
            {
                ListenFields.Set(fieldName, true);
            }
        }

        ListenFields = ListenFields.AsReadOnly();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <returns></returns>
    public object Inquire(IRunningContext runningContext)
    {
        ICriteria criteria = runningContext.Actuator<IDao>()
            .CreateCriteria(EntityName, false);

        if (Operation != null)
        {
            // 排除已标记删除的数据：删掉的东西不该再算进标量，否则角标永远减不下去
            Operation.ProcessCriteria(runningContext, Principal.Current, criteria, false);
        }
        else if (Bentity.DeleteFlagBfield != null)
        {
            // 没指定操作时，平台不会自动加删除标记的过滤，这里补上
            criteria.Add(VariableExpression.Eq(Bentity.DeleteFlagBfield.EntityFieldName, false), true);
        }

        criteria.Add(Condition, true);

        if (HasAggregation)
        {
            return criteria.ExecuteScalar(Value);
        }
        else
        {
            if (Orders != null)
            {
                criteria.AddOrder(Orders);
            }
            criteria.SetMaxResults(1);
            return criteria.ExecuteScalar(Value);
        }
    }


    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override string BuildMetaPath()
    {
        return MetaUtil.Combine(META_PATH_ROOT, Id);
    }
}
