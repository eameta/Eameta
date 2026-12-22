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

using Ea.Acting;
using Ea.Authorization;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Globalization;
using Ea.Operational;
using Ea.Web.Css;
using Ea.Web.Operational;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data.Operational;

/// <summary>
/// 修改操作互斥按钮
/// </summary>
[ControlTag(ControlTag.Entity, nameof(EntityControlTag.Modify))]
[XmlSerializable]
[Childfree]
[HtmlTag(HtmlTag.Button)]
[GuidAttribute("112ea203-d616-47f0-9763-49677adea2cc")] //03a22e1116d6f047976349677adea2cc
public sealed class ModifyOperationExclusiveButton: ActButton, IBentityOperationControl, IEntityReadonlyControl, IDataControl
{
    ModifyOperation operation1;
    CssName operation1CssName;
    ModifyOperation operation2;
    CssName operation2CssName;
    ModifyOperation operation3;
    CssName operation3CssName;

    /// <summary>
    /// 
    /// </summary>
    public ModifyOperationExclusiveButton()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    [PropertyDesigner]
    public string EntityName
    {
        get
        {
            if (OperationId.IsEmpty || !HasRunningContext())
            {
                return null;
            }
            return Operation1.EntityName;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnoreValue("")]
    public string DataName
    {
        get;
        set;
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
    /// 操作
    /// </summary>
    private ModifyOperation Operation1
    {
        get { return operation1 ??= (OperationId.IsEmpty ? null : Service<IOperationService>().Get<ModifyOperation>(OperationId)); }
    }

    /// <summary>
    /// 
    /// </summary>
    public CssName Operation1CssName
    {
        get
        {
            if (operation1CssName == null)
            {
                operation1CssName = new CssName();
            }
            return operation1CssName;
        }
        set
        {
            operation1CssName = value;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [PropertyDesigner(DataType2 = typeof(BentityOperation), DataType3 = typeof(ModifyOperation))]
    public Comb Operation2Id
    {
        get;
        set;
    }

    /// <summary>
    /// 操作
    /// </summary>
    private ModifyOperation Operation2
    {
        get { return operation2 ??= (Operation2Id.IsEmpty ? null : Service<IOperationService>().Get<ModifyOperation>(Operation2Id)); }
    }

    /// <summary>
    /// 
    /// </summary>
    public CssName Operation2CssName
    {
        get
        {
            if (operation2CssName == null)
            {
                operation2CssName = new CssName();
            }
            return operation2CssName;
        }
        set
        {
            operation2CssName = value;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [PropertyDesigner(DataType2 = typeof(BentityOperation), DataType3 = typeof(ModifyOperation))]
    public Comb Operation3Id
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public CssName Operation3CssName
    {
        get
        {
            if (operation3CssName == null)
            {
                operation3CssName = new CssName();
            }
            return operation3CssName;
        }
        set
        {
            operation3CssName = value;
        }
    }

    /// <summary>
    /// 操作
    /// </summary>
    private ModifyOperation Operation3
    {
        get { return operation3 ??= (Operation3Id.IsEmpty ? null : Service<IOperationService>().Get<ModifyOperation>(Operation3Id)); }
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override AbstractText Content
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    protected override string ExecuteCssName()
    {
        string css = base.ExecuteCssName();
        if (IsDesigningControl)
        {
            return CssUtil.JoinName(css, Operation1CssName.Execute(RunningContext, this));
        }

        Edata data = DataContext.Get<Edata>(DataName);
        ModifyOperation operation = GetOperation(data);
        if (operation == null)
        {
            return css;
        }

        if (operation.Id == OperationId)
        {
            return CssUtil.JoinName(css, Operation1CssName.Execute(RunningContext, this));
        }
        else if (operation.Id == Operation2Id)
        {
            return CssUtil.JoinName(css, Operation2CssName.Execute(RunningContext, this));
        }
        else if (operation.Id == Operation3Id)
        {
            return CssUtil.JoinName(css, Operation3CssName.Execute(RunningContext, this));
        }

        return css;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    private ModifyOperation GetOperation(Edata data)
    {
        if (Operation1 != null && Operation1.CheckDataRange(RunningContext, Principal.Current, data, true))
        {
            return Operation1;
        }
        else if (Operation2 != null && Operation2.CheckDataRange(RunningContext, Principal.Current, data, true))
        {
            return Operation2;
        }
        else if (Operation3 != null && Operation3.CheckDataRange(RunningContext, Principal.Current, data, true))
        {
            return Operation3;
        }
        return null;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnoreValue(ButtonFollowupAction.None)]
    public override ButtonFollowupAction FollowupAction
    {
        get;
        set;
    } = ButtonFollowupAction.None;

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        if (!Visible)
        {
            return;
        }

        Edata data = DataContext.Get<Edata>(DataName);
        ModifyOperation operation = GetOperation(data);
        if (operation == null)
        {
            Visible = false;
            return;
        }

        Argument = operation.Id.ToString();
        Content = operation.DisplayName.Get(RunningContext);
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void PreRenderOnDesigning()
    {
        base.PreRenderOnDesigning();

        if (Operation1 != null)
        {
            if (Operation2 != null)
            {
                if (Operation3 != null)
                {
                    Content = Formatter.String(Kernel, UsualTextTemplate.Slash0_1_2,
                        Operation1.DisplayName.Get(RunningContext),
                        Operation2.DisplayName.Get(RunningContext),
                        Operation3.DisplayName.Get(RunningContext));
                }
                else
                {
                    Content = Formatter.String(Kernel, UsualTextTemplate.Slash0_1,
                        Operation1.DisplayName.Get(RunningContext),
                        Operation2.DisplayName.Get(RunningContext));
                }
            }
            else
            {
                Content = Operation1.DisplayName.Get(RunningContext);
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="eventArgument"></param>
    /// <returns></returns>
    private ModifyOperation GetOperation(string eventArgument)
    {
        if (string.IsNullOrEmpty(eventArgument))
        {
            return null;
        }

        if (!Comb.TryParse(eventArgument, out Comb operationId))
        {
            return null;
        }

        if (operationId == OperationId)
        {
            return Operation1;
        }
        else if (operationId == Operation2Id)
        {
            return Operation2;
        }
        else if (operationId == Operation3Id)
        {
            return Operation3;
        }

        return null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="eventArgument"></param>
    /// <returns></returns>
    protected override string GetTranscatComment(string eventArgument)
    {
        return $"执行{GetString(GetType())}提交：{GetOperation(eventArgument)?.DisplayName.Get(RunningContext)}。";
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="eventArgument"></param>
    /// <param name="actSequence"></param>
    protected override void OnActSequenceExecuting(string eventArgument, ActSequence actSequence)
    {
        ModifyOperation operation = GetOperation(eventArgument);
        Edata data = DataContext.Get<Edata>(DataName);
        operation.CheckDataRange(RunningContext, Principal.Current, data, false);
        actSequence.Add(new ModifyOperationAct(operation, data.Id), ActSequenceStage.Main);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
    {
        base.Initialize4NewDesigningImpl(runningContext);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="runningContext"></param>
    protected override void Initialize(IRunningContext runningContext)
    {
        base.Initialize(runningContext);
        operation1 = runningContext.Service<IOperationService>().Get<ModifyOperation>(OperationId);
        if (!Operation2Id.IsEmpty)
        {
            operation2 = runningContext.Service<IOperationService>().Get<ModifyOperation>(Operation2Id);
        }
        if (!Operation3Id.IsEmpty)
        {
            operation3 = runningContext.Service<IOperationService>().Get<ModifyOperation>(Operation3Id);
        }
    }
}
