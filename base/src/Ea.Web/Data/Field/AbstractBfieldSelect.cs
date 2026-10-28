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
using System.IO;
using System.Text;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Net;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBfieldSelect<TData, TField> : AbstractHtmlSelect<TData>, IEdataBfieldControl where TField : Bfield
    {
        private TField bfield;
        private BfieldRuntimeAccess runtimeAccess;

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(Entity))]
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(Bfield))]
        public string BfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 数据名称（可以是数据项标识，也可以是全局名称）
        /// </summary>
        [PropertyDesigner]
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
        protected TField Bfield
        {
            get { return bfield ??= GetBentity(EntityName).Fields.Get<TField>(BfieldName); }
        }

        /// <summary>
        /// 
        /// </summary>
        protected BfieldRuntimeAccess RuntimeAccess
        {
            get { return runtimeAccess; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override sealed TData InitialValue
        {
            get { return base.InitialValue; }
            set { base.InitialValue = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContext"></param>
        /// <returns></returns>
        protected Edata GetEdata(DataContext dataContext)
        {
            return dataContext.Get<Edata>(DataName).GetJoin(RunningContext, JoinPrefix);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override sealed void PreRender()
        {
            base.PreRender();

            Edata data = GetEdata(DataContext);
            runtimeAccess = DataContext.Get<BentityRuntimeAccess>(DataName).EnsureGet(RunningContext, Bfield.Name, data);

            if (runtimeAccess.IsNone())
            {
                Visible = false;
            }
            else
            {
                Attributes.Add(HtmlAttribute.DataEntity, Plain.Serialize(data.EntitySn));
                Attributes.Add(HtmlAttribute.DataId, Plain.Serialize(data.Id));
                if (bfield.EntityFields.Count > 0)
                {
                    Attributes.Add(HtmlAttribute.DataField, bfield.EntityFields[0].Name);
                    if (bfield.EntityFields.Count > 1)
                    {
                        Attributes.Add(HtmlAttribute.DataField2, bfield.EntityFields[1].Name);
                    }
                }
                Attributes.Add(HtmlAttribute.DataBfield, bfield.Name);
                Attributes.Add(HtmlAttribute.DataValue, Plain.Serialize(data.Id));

                if (runtimeAccess.IsReadOnly())
                {
                    PreRenderWhenReadOnly();
                }
                else
                {
                    PreRenderWhenReadWrite(runtimeAccess);
                }
            }
        }

        /// <summary>
        /// 预呈现（只读）
        /// </summary>
        protected virtual void PreRenderWhenReadOnly()
        {
            Attributes.Add(HtmlAttribute.Disabled, HtmlAttributeValue.ON);
        }

        /// <summary>
        /// 预呈现（读写）
        /// </summary>
        /// <param name="runtimeAccess"></param>
        protected virtual void PreRenderWhenReadWrite(BfieldRuntimeAccess runtimeAccess)
        {
            if (runtimeAccess.Current == BfieldAccess.Readable)
            {
                Attributes.Add(HtmlAttribute.Disabled, null);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Edata data = GetEdata(DataContext);
            TData value;
            if (TryGetPostBackValue(out value))
            {
                SetValue(data, value);
            }
            else
            {
                SetNonselectValue(data);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="value"></param>
        protected virtual void SetValue(Edata data, TData value)
        {
        }

        /// <summary>
        /// 未选择时设置值
        /// </summary>
        /// <param name="data"></param>
        protected virtual void SetNonselectValue(Edata data)
        {
        }
    }
}
