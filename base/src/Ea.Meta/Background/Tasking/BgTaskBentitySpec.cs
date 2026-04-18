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
using Ea.Data.Spec;
using Ea.Logging;
using Ea.Xml;

namespace Ea.Background.Tasking
{
    /// <summary>
    /// 后台任务规格描述
    /// </summary>
    [DmLogIgnoreAttribute]
    [BentityDescription(TokenBfield = nameof(CommentBfieldName))]
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("bb127403-5a54-41d0-9394-f81fb87dbcc1")] //037412bb545ad0419394f81fb87dbcc1
    public sealed class BgTaskBentitySpec : BentitySpec
    {
        /// <summary>
        /// 备注字段
        /// </summary>
        public string CommentBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 备注字段
        /// </summary>
        [TextBfieldDescription(100)]
        public TextBfield CommentBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 序列化字段（无本字段则为简单对象）
        /// </summary>
        public string SerializationBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 序列化字段
        /// </summary>
        [TextBfieldDescription(int.MaxValue)]
        public LongTextBfield SerializationBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 是否忽略子项错误字段
        /// </summary>
        public string IgnoreItemErrorBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 是否忽略子项错误字段
        /// </summary>
        public BooleanBfield IgnoreItemErrorBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 是否错误字段
        /// </summary>
        public string IsErrorBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 是否错误字段
        /// </summary>
        public BooleanBfield IsErrorBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 错误内容字段
        /// </summary>
        public string ErrorMsgBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 错误内容字段
        /// </summary>
        [TextBfieldDescription(Int32.MaxValue)]
        public LongTextBfield ErrorMsgBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 准备开始时间
        /// </summary>
        public string PrepareStartBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 准备开始时间字段
        /// </summary>
        [DateTimeBfieldDescription(DateTimePrecise.Second)]
        public DateTimeBfield PrepareStartBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 准备开始时间
        /// </summary>
        public string PrepareEndBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 准备开始时间字段
        /// </summary>
        [DateTimeBfieldDescription(DateTimePrecise.Second)]
        public DateTimeBfield PrepareEndBfield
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
        [DateTimeBfieldDescription(DateTimePrecise.Second)]
        public DateTimeBfield StartBfield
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
        [DateTimeBfieldDescription(DateTimePrecise.Second)]
        public DateTimeBfield EndBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 第一子项Id字段
        /// </summary>
        public string FirstItemBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 第一子项Id字段
        /// </summary>
        public CombBfield FirstItemBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 任务子项总数字段
        /// </summary>
        public string ItemTotalBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 任务子项总数字段
        /// </summary>
        public Int32Bfield ItemTotalBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 当前子项Id字段
        /// </summary>
        public string CurrentItemBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 当前子项Id字段
        /// </summary>
        public CombBfield CurrentItemBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 子项完成数字段（包括成功和失败）
        /// </summary>
        public string ItemCompletedCountBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 子项完成数字段（包括成功和失败）
        /// </summary>
        public Int32Bfield ItemCompletedCountBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 子项失败数字段
        /// </summary>
        public string ItemFailureCountBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 子项失败数字段
        /// </summary>
        public Int32Bfield ItemFailureCountBfield
        {
            get;
            private set;
        }
    }
}
