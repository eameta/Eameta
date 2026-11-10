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
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Data.Field;
using Ea.Logging;
using Ea.Xml;

namespace Ea.Batch;

/// <summary>
/// 批处理子项规格描述
/// </summary>
[AuditIgnoreAttribute]
[MetaModelRequires(typeof(Bentity))]
[XmlSerializable]
[GuidAttribute("e5127403-31b4-4bfa-830f-c8526c36339b")] //037412e5b431fa4b830fc8526c36339b
public sealed class BatchProcessingItemBentitySpec : BentitySpec
{
    /// <summary>
    /// 所属任务字段
    /// </summary>
    public string BatchProcessingBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 所属批处理字段
    /// </summary>
    public CombBfield BatchProcessingBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 任务内容字段
    /// </summary>
    public string ContentBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 任务内容字段
    /// </summary>
    [TextBfieldDescription(Int32.MaxValue)]
    public LongTextBfield ContentBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 开始时间
    /// </summary>
    public string StartBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 开始时间字段
    /// </summary>
    [DateTimeOffsetHighBfieldDescription(InitialUsualValue = FieldUsualValue.Max)]
    public DateTimeOffsetHighBfield StartBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 结束时间
    /// </summary>
    public string EndBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 结束时间字段
    /// </summary>
    [DateTimeOffsetHighBfieldDescription(InitialUsualValue = FieldUsualValue.Max)]
    public DateTimeOffsetHighBfield EndBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 耗时
    /// </summary>
    public string TimeconsumingBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 耗时
    /// </summary>
    [MillisecondSpanBfieldDescription]
    public MillisecondSpanBfield TimeconsumingBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 是否完成字段
    /// </summary>
    public string IsCompletedBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 是否完成字段
    /// </summary>
    public BooleanBfield IsCompletedBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 是否发生错误字段
    /// </summary>
    public string IsErrorBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 是否发生错误字段
    /// </summary>
    public BooleanBfield IsErrorBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 错误描述字段
    /// </summary>
    public string ErrorMsgBfieldName
    {
        get;
        set;
    }

    /// <summary>
    ///错误描述字段
    /// </summary>
    [TextBfieldDescription(490)]
    public TextBfield ErrorMsgBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 序数字段
    /// </summary>
    public string OrdinalBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 序数字段
    /// </summary>
    public Int32Bfield OrdinalBfield
    {
        get;
        private set;
    }

    /// <summary>
    /// 下一子项字段
    /// </summary>
    public string NextBfieldName
    {
        get;
        set;
    }

    /// <summary>
    /// 下一子项字段
    /// </summary>
    public CombBfield NextBfield
    {
        get;
        private set;
    }
}
