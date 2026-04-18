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

using Antlr.Runtime;
using Ea.Acting;
using Ea.Authorization;
using Ea.Collections;
using Ea.Data;
using Ea.Expressive;
using Ea.Text;
using Ea.Workflowing.Properties;
using Ea.Workflowing.Runtime;
using Ea.Xml;
using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Ea.Workflowing;

/// <summary>
/// 人工节点基类，即需要人参与的节点，包括人工节点、前加签节点和后加签节点
/// </summary>
public abstract class AbstractManualActivity: Activity
{
    /// <summary>
    /// 获取协作类型
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="workflowRunner"></param>
    /// <param name="instance"></param>
    /// <returns></returns>
    protected abstract ManualWorkType GetWorkType(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance);

    /// <summary>
    /// 获取协作顺序
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="workflowRunner"></param>
    /// <param name="instance"></param>
    /// <returns></returns>
    protected abstract ManualWorkOrder GetWorkOrder(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance);

    /// <summary>
    /// 获取人工节点类型
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="workflowRunner"></param>
    /// <param name="instance"></param>
    /// <returns></returns>
    protected abstract ManualType GetManualType(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance);

    /// <summary>
    /// 是否一票否决
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="workflowRunner"></param>
    /// <param name="instance"></param>
    /// <returns></returns>
    protected abstract bool GetRefuseFirst(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance);

    /// <summary>
    /// 获取同意限比率
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="workflowRunner"></param>
    /// <param name="instance"></param>
    /// <returns></returns>
    protected abstract decimal GetEndBoundRatio(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance);

    /// <summary>
    /// 获取同意限数
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="workflowRunner"></param>
    /// <param name="instance"></param>
    /// <returns></returns>
    protected abstract int GetEndBound(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="workflowRunner"></param>
    /// <param name="instance"></param>
    /// <param name="isInstantiating"></param>
    protected override void OnExecute(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance, bool isInstantiating)
    {
        // 执行时进行结束判断，符合条件则执行相应动作，否则等待下次执行

        if (GetWorkType(runningContext, workflowRunner, instance) == ManualWorkType.Or)
        {
            if (GetManualType(runningContext, workflowRunner, instance) == ManualType.AgreeOrRefuse)
            {
                // 找到第一个同意或拒绝
                if (instance.Executors.HasRefuse())
                {
                    OnRefuse(runningContext, workflowRunner, instance, isInstantiating);
                }
                else if (instance.Executors.HasAgree())
                {
                    OnArgee(runningContext, workflowRunner, instance, isInstantiating);
                }
            }
            else if (GetManualType(runningContext, workflowRunner, instance) == ManualType.Done)
            {
                // 找到第一个办理完成
                if (instance.Executors.HasDone())
                {
                    OnComplete(runningContext, workflowRunner, instance, isInstantiating);
                }
            }
            else if (GetManualType(runningContext, workflowRunner, instance) == ManualType.Cc)
            {
                // 抄送无需执行处理
            }
        }
        else if (GetWorkType(runningContext, workflowRunner, instance) == ManualWorkType.And)
        {
            if (GetManualType(runningContext, workflowRunner, instance) == ManualType.AgreeOrRefuse)
            {
                if (GetRefuseFirst(runningContext, workflowRunner, instance) && instance.Executors.HasRefuse())
                {
                    // 一票否决
                    OnRefuse(runningContext, workflowRunner, instance, isInstantiating);
                }

                // 是否达到同意限
                if (instance.Executors.IsAgree(GetEndBoundRatio(runningContext, workflowRunner, instance), GetEndBound(runningContext, workflowRunner, instance)))
                {
                    // 有结束限时按结束限判断；无结束限时按全部完成判断
                    OnArgee(runningContext, workflowRunner, instance, isInstantiating);
                }

                // 全部工作项结束未达到同意限，处理为拒绝
                if (instance.Executors.IsAllEnd())
                {
                    OnRefuse(runningContext, workflowRunner, instance, isInstantiating);
                }
            }
            else if (GetManualType(runningContext, workflowRunner, instance) == ManualType.Done)
            {
                // 是否达到同意限
                if (instance.Executors.IsDone(GetEndBoundRatio(runningContext, workflowRunner, instance), GetEndBound(runningContext, workflowRunner, instance)))
                {
                    // 有结束限时按结束限判断；无结束限时按全部完成判断
                    OnComplete(runningContext, workflowRunner, instance, isInstantiating);
                }
            }
            else if (GetManualType(runningContext, workflowRunner, instance) == ManualType.Cc)
            {
                // 抄送无需执行处理
            }
        }
    }

    /// <summary>
    /// 节点拒绝动作
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="workflowRunner"></param>
    /// <param name="instance"></param>
    /// <param name="isInstantiating"></param>
    private void OnArgee(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance, bool isInstantiating)
    {
        instance.OnAgree();
        OnEnd(runningContext, workflowRunner, instance);
    }

    /// <summary>
    /// 节点拒绝动作
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="workflowRunner"></param>
    /// <param name="instance"></param>
    /// <param name="isInstantiating"></param>
    private void OnRefuse(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance, bool isInstantiating)
    {
        instance.OnRefuse();
        OnEnd(runningContext, workflowRunner, instance);
    }

    /// <summary>
    /// 节点办理动作
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="workflowRunner"></param>
    /// <param name="instance"></param>
    /// <param name="isInstantiating"></param>
    private void OnComplete(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance, bool isInstantiating)
    {
        instance.OnComplete();
        OnEnd(runningContext, workflowRunner, instance);
    }

    /// <summary>
    /// 节点结束
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="workflowRunner"></param>
    /// <param name="instance"></param>
    protected virtual void OnEnd(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityInstance instance)
    {
    }

    /// <summary>
    /// 当前工作项完成，继续下一个工作项（顺序审批时激活下一个工作项）
    /// </summary>
    /// <param name="runningContext"></param>
    /// <param name="workflowRunner"></param>
    /// <param name="workItem"></param>
    /// <param name="isInstantiating">释放示例化</param>
    public virtual void ContinueNextWorkItem(IRunningContext runningContext, WorkflowRunner workflowRunner, ActivityExecutor workItem, bool isInstantiating)
    {
        // 顺序审批时激活下一个工作项
        if (GetWorkOrder(runningContext, workflowRunner, workItem.ActivityInstance) == ManualWorkOrder.Sequential)
        {
            ActivityExecutor nextItem = workItem.Next();
            if (nextItem != null)
            {
                nextItem.IsActive = true;
                nextItem.StartingAt = DateTimeUtil.Now();
                // 激活工作项时可发送通知
                workflowRunner.Notifier.ToNextWorkItem(runningContext, workflowRunner.WorkflowInstance, nextItem);
            }
        }
    }
}
