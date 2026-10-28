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
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Text;
using Ea.UI;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [UsualMetaModelAttribute]
    [XmlSerializable]
    [GuidAttribute("a8d37403-47e7-4e0d-a26b-1d6b5ebef0e6")] //0374d3a8e7470d4ea26b1d6b5ebef0e6
    public abstract class AbstractLongTextBfield : AbstractTextBfield, IMultipleBfield
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 多行文本
        /// </summary>
        public override bool IsMultiple
        {
            get => true;
        }

        /// <summary>
        /// 文本格式
        /// </summary>
        public TextFormatting Formatting
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override Grid12Colspan DefaultWidth
        {
            get { return Grid12Colspan.Full; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string ImageListBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string VideoListBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string FileListBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 长度字段
        /// </summary>
        public string LengthBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 长度字段
        /// </summary>
        [XmlIgnore]
        public AbstractInt32Bfield LengthBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public override void PostInitialize(IRunningContext runningContext, BentityConfigurator configurator)
        {
            base.PostInitialize(runningContext, configurator);

            if (!string.IsNullOrEmpty(LengthBfieldName))
            {
                if (Parent.Fields.Contains<AbstractInt32Bfield>(LengthBfieldName))
                {
                    LengthBfield = Parent.Fields.Get<AbstractInt32Bfield>(LengthBfieldName);
                }
                else
                {
                    Logger.Error(this, $"字段{GetFullName()}的{nameof(LengthBfieldName)}获取异常。");
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="value"></param>
        protected override void SetValueImpl(Edata data, object value)
        {
            base.SetValueImpl(data, value);
            if (LengthBfield != null)
            {
                data[LengthBfield.EntityFieldName] = value == null ? 0 : ((string)value).Length;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void FillOnAdd(IRunningContext runningContext, Edata data)
        {
            base.FillOnAdd(runningContext, data);
            if (LengthBfield != null)
            {
                data[LengthBfield.EntityFieldName] = data.GetString(EntityFieldName).Length;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        protected override void FillOnModify(IRunningContext runningContext, Edata data)
        {
            base.FillOnModify(runningContext, data);
            if (LengthBfield != null)
            {
                data[LengthBfield.EntityFieldName] = data.GetString(EntityFieldName).Length;
            }
        }
    }
}
