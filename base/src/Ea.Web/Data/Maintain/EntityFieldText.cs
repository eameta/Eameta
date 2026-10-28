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
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Data.Maintain;

/// <summary>
/// 
/// </summary>
sealed class EntityFieldText : Control
{
    readonly HtmlText text;
    readonly HtmlDiv comment;

    /// <summary>
    /// 
    /// </summary>
    public EntityFieldText()
    {
        Controls.Add(text = new HtmlText());
        Controls.Add(comment = new HtmlDiv());
        comment.AddCss(FormCssName.FormText, ColorCssName.TextBodyTertiary, TextCssName.FontItalic);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="entityName"></param>
    /// <param name="fieldName"></param>
    public EntityFieldText(string entityName, string fieldName): this()
    {
        EntityName = entityName;
        FieldName = fieldName;
    }

    /// <summary>
    /// 
    /// </summary>
    public string EntityName { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public string FieldName { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public int MaxLength { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public bool EnableComment
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    public bool EnableCrLf
    {
        get => text.EnableCrLf;
        set => text.EnableCrLf = value;
    }

    /// <summary>
    /// 
    /// </summary>
    private Bfield Bfield
    {
        get;
        set;
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void PreRender()
    {
        base.PreRender();

        // 
        if (Service<IBentityService>().TryGet(EntityName, out Bentity bentity))
        {
            if (bentity.Fields.TryGetByEntityItem(FieldName, out Bfield bfield))
            {
                Bfield = bfield;
            }
        }

        Edata data = DataContext.Get<Edata>();
        object objectValue = data[FieldName];
        string value = Kernel.Plain.Serialize(objectValue);
        string commentValue = null;

        if (objectValue is Comb comb)
        {
            commentValue = $"{RunningContext.Actuator<IDao>().Driver.GetCombDbString(comb)} ({Formatter.DateTime(comb.GetLocalDateTime())})";
        }
        else if (objectValue is DateTime dateTime)
        {
            if (Bfield != null && Bfield is AbstractDateTimeBfield dateTimeBfield)
            {
                value = dateTimeBfield.Format(RunningContext, dateTime, null);
                commentValue = Formatter.DateTime(dateTime.ToLocalTime(), DateTimePrecise.Second);
            }
        }
        else if (objectValue is DateTimeOffset dateTimeOffset)
        {
            if (Bfield != null && Bfield is AbstractDateTimeOffsetHighBfield offsetBfield)
            {
                value = offsetBfield.Format(RunningContext, dateTimeOffset, null);
                commentValue = Formatter.DateTime(dateTimeOffset.LocalDateTime, DateTimePrecise.Second);
            }
        }

        if (MaxLength > 0 && value.Length > MaxLength)
        {
            commentValue = $"共{value.Length}字符";
            value = value[..MaxLength];
        }
        text.Value = value;

        if (!EnableComment || string.IsNullOrEmpty(commentValue))
        {
            comment.SetVisible(false);
        }
        else
        {
            comment.SetContent(commentValue);
        }
    }
}
