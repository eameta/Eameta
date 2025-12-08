using Ea.Globalization;
using Ea.Text;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("99439003-90d5-4ddc-be0f-7dcea545a20c")] //03904399d590dc4dbe0f7dcea545a20c
    [ControlTag(ControlTag.Nav)]
    public sealed class HeadMetaResetting: Control
    {
        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool NameEvaluable
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractText Content
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool ContentEvaluable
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

            // Name
            string name = Name;
            if (!string.IsNullOrEmpty(name))
            {
                if (NameEvaluable && !IsDesigningControl)
                {
                    name = new DynamicText(name).Evaluate(RunningContext, CreateExpressionContext());
                }
            }

            // Content
            string content = Content?.Get(RunningContext);
            if (!string.IsNullOrEmpty(content))
            {
                if (ContentEvaluable && !IsDesigningControl)
                {
                    content = new DynamicText(content).Evaluate(RunningContext, CreateExpressionContext());
                }
            }

            if (!string.IsNullOrEmpty(name))
            {
                Page.HeadMetaItems.Set(name, content);
            }
        }
    }
}
