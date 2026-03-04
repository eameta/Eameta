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
        protected internal override void PreRender()
        {
            base.PreRender();

            Edata data = DataContext.Get<Edata>();
            object objectValue = data[FieldName];
            string value = Kernel.Plain.Serialize(objectValue);
            string commentValue = null;
            if (objectValue is Comb comb)
            {
                commentValue = $"{RunningContext.Actuator<IDao>().Driver.GetCombDbString(comb)} ({Formatter.DateTime(comb.GetDateTime())})";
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
}
