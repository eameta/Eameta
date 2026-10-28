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
using Ea.Data;
using Ea.Data.Primitive;
using Ea.Text;
using Ea.Xml;

namespace Ea.Expressive.MetaParameters
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("9bd77403-7ed3-4eea-b1bd-5ed42dc518d0")] //0374d79bd37eea4eb1bd5ed42dc518d0
    public sealed class StringMetaParameter: AbstractMetaParameter<string>
    {
        private StringType dataType;

        /// <summary>
        /// 字符串最大长度
        /// </summary>
        public int MaxLength
        {
            get;
            set;
        } = StringType.Default.Length;

        /// <summary>
        /// 文本格式
        /// </summary>
        [XmlIgnoreValue(TextFormatting.Plain)]
        public TextFormatting Formatting
        {
            get;
            set;
        }

        /// <summary>
        /// 是否是多行文本
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool IsMultiple
        {
            get;
            set;
        }

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override DataType GetDataType(IRunningContext runningContext)
        {
            return dataType ?? (dataType = new StringType(Math.Max(MaxLength, 1)));
        }
    }
}
