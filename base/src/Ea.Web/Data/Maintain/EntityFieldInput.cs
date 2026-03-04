using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Data.Maintain
{
    /// <summary>
    /// 
    /// </summary>
    sealed class EntityFieldInput: AbstractHtmlInputValue<string>
    {
        private string entityName;
        private string fieldName;

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get { return entityName; }
            set { entityName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string FieldName
        {
            get { return fieldName; }
            set { fieldName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Edata data = DataContext.Get<Edata>();
            InitialValue = Kernel.Plain.Serialize(data[FieldName]);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Edata data = DataContext.Get<Edata>();
            EntityField field = data.Entity.Fields[FieldName];
            data[FieldName] = Kernel.Plain.Deserialize(field.DataType.NetType, GetPostBackValue());
        }
    }
}
