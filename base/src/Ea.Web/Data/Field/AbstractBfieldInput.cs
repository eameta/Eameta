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
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBfieldInput<TData, TField> : AbstractHtmlInputValue<TData>, IEdataBfieldControl
        where TField : AbstractFieldBfield
    {
        private TField bfield;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractBfieldInput()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="inputType"></param>
        protected AbstractBfieldInput(HtmlInputType inputType): base(inputType)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(Entity))]
        public string EntityName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(Bfield))]
        public string BfieldName { get; set; }

        /// <summary>
        /// 数据名（可以是数据项标识，也可以是全局名称）
        /// </summary>
        [PropertyDesigner]
        [XmlIgnoreValue("")]
        public string DataName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string JoinPrefix { get; set; }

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
        [XmlIgnore]
        public override sealed TData InitialValue
        {
            get { return base.InitialValue; }
            set { base.InitialValue = value; }
        }

        /// <summary>
        /// 启用数据绑定
        /// </summary>
        [XmlIgnoreValue(true)]
        public bool DataBindEnable
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        [AdvancedProperty]
        [XmlIgnoreValue("")]
        public string FormatString
        {
            get;
            set;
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
        protected BfieldRuntimeAccess BfieldRuntimeAccess
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            Edata data = GetEdata(DataContext);

            Attributes.Add(HtmlAttribute.DataEntity, Plain.Serialize(data.EntitySn));
            Attributes.Add(HtmlAttribute.DataId, Plain.Serialize(data.Id));
            Attributes.Add(HtmlAttribute.DataBfield, Bfield.Name);
            Attributes.Add(HtmlAttribute.DataField, Bfield.EntityField.Name);

            BfieldRuntimeAccess = DataContext.Get<BentityRuntimeAccess>(DataName).EnsureGet(RunningContext, Bfield.Name, data);

            if (BfieldRuntimeAccess.IsReadOnly())
            {
                Attributes.Add(HtmlAttribute.ReadOnly, HtmlAttributeValue.ON);
            }

            if (DataBindEnable)
            {
                InitialValue = (TData)data[Bfield.EntityFieldName];
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string SerializeValue(TData value)
        {
            return Bfield.Format(RunningContext, value, FormatString);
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
                data[Bfield.EntityFieldName] = value;
            }
        }
    }
}