using Ea.Data;
using Ea.Net;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [HtmlTag(HtmlTag.Div)]
    [SpecialParent(typeof(Sheet), true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Generic))]
    [GuidAttribute("f4ef6f03-e133-46bb-a5dc-b38d17651b6b")] //036feff433e1bb46a5dcb38d17651b6b
    public sealed class BfieldFormGroup: FormGroup, IBfieldControl, IDataControl
    {
        private Bfield bfield;

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(Data1 = typeof(Edata), DataType2 = typeof(DataItemResource))]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string BfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        private Bfield Bfield
        {
            get { return bfield ??= GetBentity(EntityName).Get(BfieldName); }
        }

        /// <summary>
        /// 确保计算可见性
        /// </summary>
        public override void EnsureVisible()
        {
            if (IsDesigningControl || string.IsNullOrEmpty(EntityName) || string.IsNullOrEmpty(BfieldName))
            {
                return;
            }

            Visible = DataContext.Get<BentityRuntimeAccess>(string.Empty).EnsureGet(BfieldName).IsReadable();
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string LabelCssName
        {
            get
            {
                if (Bfield.IsEmptiable)
                {
                    return base.LabelCssName;
                }

                // 可编辑时，才显示
                if (IsDesigningControl)
                {
                    return "required";
                }

                if (DataContext.Contains<BentityRuntimeAccess>())
                {
                    BentityRuntimeAccess bentityRuntimeAccess = DataContext.Get<BentityRuntimeAccess>();
                    if (!bentityRuntimeAccess.WritableIsNull)
                    {
                        return "required";
                    }
                }

                return base.LabelCssName;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void OnRenderingLabelSpanTag(HtmlWriter writer)
        {
            string editTip = Bfield.GetEditTip(RunningContext);
            if (!string.IsNullOrEmpty(editTip))
            {
                writer.AddAttribute("data-bs-toggle", "tooltip");
                writer.AddAttribute("data-bs-title", editTip);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="writer"></param>
        protected override void RenderWhenLabelEmpty(HtmlWriter writer)
        {
            HttpUtil.HtmlEncode(Bfield.DisplayName.Get(RunningContext) ?? BfieldName, writer);
        }
    }
}
