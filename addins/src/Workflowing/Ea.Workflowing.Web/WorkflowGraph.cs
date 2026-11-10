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

using Ea.Data;
using Ea.Data.Primitive;
using Ea.Json;
using Ea.Net;
using Ea.Web;
using Ea.Web.Css;
using Ea.Web.Data;
using Ea.Web.Data.Field;
using Ea.Web.UI;
using Ea.Workflowing.Persistent;
using Ea.Workflowing.Runtime;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Web;

/// <summary>
/// 流程图
/// </summary>
[XmlSerializable]
[ControlTag(ControlTag.Other)]
[GuidAttribute("072d9d03-ca4a-41f7-b1a3-deb993b90eaf")] //039d2d074acaf741b1a3deb993b90eaf
public sealed class WorkflowGraph : AbstractHtmlElementControl, IEdataControl
{
    /// <summary>
    /// 
    /// </summary>
    public WorkflowGraph() : base(HtmlTag.Div)
    {
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnore]
    public override bool IsShowClientId { get => true; set => base.IsShowClientId = value; }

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
    [XmlIgnoreValue("")]
    public string DataName
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    [XmlIgnoreValue("")]
    public string JoinPrefix
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dataContext"></param>
    /// <returns></returns>
    private Edata GetEdata(DataContext dataContext)
    {
        return dataContext.Get<Edata>(DataName).GetJoin(RunningContext, JoinPrefix);
    }

    /// <summary>
    /// 
    /// </summary>
    protected override void PreRender()
    {
        base.PreRender();

        Edata data = GetEdata(DataContext);
        WorkflowBentitySpec bentitySpec = BentitySpec.Get<WorkflowBentitySpec>(RunningContext);
        if (bentitySpec.EntityName != data.EntityName)
        {
            Visible = false;
            return;
        }

        WorkflowInstance workflowInstance = WorkflowPersistence.Get(RunningContext, data);
        Workflow workflow = workflowInstance.Workflow;

        JsonObject graphOptions = new JsonObject();
        (JsonArray graphData, string graphDataHash) = workflow.GetGraph(RunningContext);
        var canvasJs = new JavascriptBuilder("Ea.Workflowing.Graph").LeftBracket()
            // container
            .JQuery(this)
            // instanceOptions
            .Comma(GetInstanceJson(workflowInstance))
            // graphOptions
            .Comma(graphOptions)
            // graphData
            .Comma(graphData)
            // graphDataHash
            .CommaString(graphDataHash)
            .RightBracket().Semicolon();
        Script.RegisterAfterJs(canvasJs);

        CssName.Add(WorkflowCssName.Graph);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="workflowInstance"></param>
    /// <returns></returns>
    private JsonObject GetInstanceJson(WorkflowInstance workflowInstance)
    {
        JsonObject json = new JsonObject();
        foreach (Activity activity in workflowInstance.Workflow.Activities)
        {
            json.AddValue(activity.Id.ToString(), GetInstances(workflowInstance, activity.Id));
        }
        return json;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="workflowInstance"></param>
    /// <param name="activityId"></param>
    /// <returns></returns>
    private string GetInstances(WorkflowInstance workflowInstance, Comb activityId)
    {
        EncodingStringWriter stringWriter = new EncodingStringWriter();
        HtmlWriter writer = new HtmlWriter(stringWriter);
        foreach (ActivityInstance activityInstance in workflowInstance.Activities)
        {
            if (activityInstance.ActivityId == activityId)
            {
                Process(writer, activityInstance);
            }
        }
        return stringWriter.ToString();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    /// <param name="activityInstance"></param>
    private void Process(HtmlWriter writer, ActivityInstance activityInstance)
    {
        writer.RenderBeginTag(HtmlTag.Fieldset);

        writer.RenderBeginTag(HtmlTag.Legend);
        HttpUtil.HtmlEncode(Plain.Serialize(activityInstance.StartingAt), writer);
        writer.RenderEndTag();

        foreach (ActivityWorkItem workItem in activityInstance.WorkItems)
        {
            Process(writer, workItem);
        }

        // </fieldset>
        writer.RenderEndTag();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    /// <param name="workItem"></param>
    private void Process(HtmlWriter writer, ActivityWorkItem workItem)
    {
        writer.AddAttribute(HtmlAttribute.Class, "work-item");
        writer.RenderBeginTag(HtmlTag.Div);

        writer.AddAttribute(HtmlAttribute.Class, "user");
        writer.RenderBeginTag(HtmlTag.Span);
        HttpUtil.HtmlEncode(workItem.UserName, writer);
        writer.RenderEndTag();

        if (workItem is ActivityExecutor executor)
        {
            string css = null, text = null;
            if (!executor.IsActive)
            {
                css = "inactive";
                text = BooleanUtil.GetDisplayName(Kernel, BooleanMeaning.ActiveInactive, false);
            }
            else
            {
                if (executor.IsInvalid)
                {
                    css = "invalid";
                    text = BooleanUtil.GetDisplayName(Kernel, BooleanMeaning.InvalidValid, true);
                }
                else if (!executor.IsCompleted)
                {
                    css = "uncompleted";
                    text = "未办结";
                }
                else if (executor.Result == ActivityWorkItemResult.None)
                {
                    css = "completed";
                    text = "已办结";
                }
                else
                {
                    css = executor.Result.ToString().ToLower();
                    text = GetString(executor.Result);
                }
            }

            writer.AddAttribute(HtmlAttribute.Class, "result " + css);
            writer.RenderBeginTag(HtmlTag.Span);
            HttpUtil.HtmlEncode(text, writer);
            writer.RenderEndTag();
        }

        writer.AddAttribute(HtmlAttribute.Class, "completed-at");
        writer.RenderBeginTag(HtmlTag.Span);
        if (DateTimeType.Default.IsActual(workItem.CompletedAt))
        {
            HttpUtil.HtmlEncode(Plain.Serialize(workItem.CompletedAt), writer);
        }
        writer.RenderEndTag();

        writer.RenderEndTag();
    }
}
