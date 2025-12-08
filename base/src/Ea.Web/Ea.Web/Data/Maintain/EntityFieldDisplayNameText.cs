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
    sealed class EntityFieldDisplayNameText : HtmlText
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

            Bentity bentity = GetBentity(EntityName);
            Bfield bfield;
            if (bentity.Fields.TryGetByEntityItem(FieldName, out bfield))
            {
                Value = string.Format("{0}({1})", bfield.DisplayName.Get(RunningContext), FieldName);
            }
            else
            {
                Value = FieldName;
            }
        }
    }
}
