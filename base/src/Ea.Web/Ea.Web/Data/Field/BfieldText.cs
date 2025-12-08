using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.View, typeof(Bfield), IsDefault = false)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Generic))]
    [XmlSerializable(IgnoreProperties = new string[] { UsualProperty.VALUE })]
    [GuidAttribute("c9d57403-5145-487e-a25d-b9d3c4d61fab")] //0374d5c945517e48a25db9d3c4d61fab
    public sealed class BfieldText : Control, IEdataBfieldControl
    {
        private string text;

        /// <summary>
        /// 
        /// </summary>
        public BfieldText()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="bfieldName"></param>
        public BfieldText(string entityName, string bfieldName)
        {
            EntityName = entityName;
            BfieldName = bfieldName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        public BfieldText(Bfield bfield)
        {
            EntityName = bfield.Parent.EntityName;
            BfieldName = bfield.Name;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string BfieldName { get; set; }

        /// <summary>
        /// 数据项标识（可以是数据项标识，也可以是全局名称）
        /// </summary>
        [PropertyDesigner]
        public string DataName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string JoinPrefix { get; set; }

        /// <summary>
        /// 
        /// </summary>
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
        private Edata GetEdata(DataContext dataContext)
        {
            return dataContext.Get<Edata>(DataName).GetJoin(RunningContext, JoinPrefix);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Edata data = GetEdata(DataContext);

            if (data == null)
            {
                Visible = false;
                return;
            }

            Bentity bentity = GetBentity(EntityName);
            Bfield bfield = bentity.Get(BfieldName);

            BrowserMedia media = Request.Media;
            IBfieldFormatter formatter;
            if (BfieldFormatterRegister.GetCurrent(Kernel).TryGet(media.GetType(), bfield.GetType(), out formatter))
            {
                text = formatter.Format(RunningContext, media, bfield, data);
            }
            else
            {
                text = bfield.Format(RunningContext, data, FormatString);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void Render(HtmlWriter writer)
        {
            writer.Write(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected internal override void RenderOnDesigning(HtmlWriter writer)
        {
            Bentity bentity = GetBentity(EntityName);
            writer.AddAttribute(HtmlAttribute.Id, ClientId);
            writer.RenderBeginTag(HtmlTag.Bdo);
            text = bentity.Get(BfieldName).DisplayName.Get(RunningContext) ?? BfieldName;
            writer.Write(text);
            writer.RenderEndTag();
        }
    }
}
