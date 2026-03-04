using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    sealed class SimpleTableRowFieldText : HtmlText
    {
        /// <summary>
        /// 
        /// </summary>
        public SimpleTableRowFieldText()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="fieldName"></param>
        public SimpleTableRowFieldText(string tableName, string fieldName): this(tableName, fieldName, String.Empty)
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="fieldName"></param>
        /// <param name="dataName"></param>
        public SimpleTableRowFieldText(string tableName, string fieldName, string dataName)
        {
            TableName = tableName;
            FieldName = fieldName;
            DataName = dataName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string TableName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string FieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Func<object, object> ValueHandler
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Func<object, string> FormatHandler
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public int MaxLength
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

            SimpleTableRow row = DataContext.Get<SimpleTableRow>(DataName);
            object objectValue = row[FieldName];
            if (ValueHandler != null)
            {
                objectValue = ValueHandler(objectValue);
            }

            string value;
            if (FormatHandler != null)
            {
                value = FormatHandler(objectValue);
            }
            else
            {
                value = Kernel.Plain.Serialize(objectValue);
            }

            if (MaxLength > 0 && value.Length > MaxLength)
            {
                value = value[..MaxLength];
            }
            Value = value;
        }
    }
}
