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
    [GuidAttribute("7f439003-91f1-4394-b870-413013ff827b")] //0390437ff1919443b870413013ff827b
    [ControlTag(ControlTag.Nav)]
    public sealed class PageTitleResetting: Control
    {
        /// <summary>
        /// 
        /// </summary>
        public AbstractText Title
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool TitleEvaluable
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractText Subtitle
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool SubtitleEvaluable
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

            // 标题
            if (Title != null)
            {
                string title = Title.Get(RunningContext);
                if (!string.IsNullOrEmpty(title))
                {
                    if (TitleEvaluable && !IsDesigningControl)
                    {
                        title = new DynamicText(title).Evaluate(RunningContext, CreateExpressionContext());
                    }
                    Page.Title = title;
                }
            }

            // 子标题
            if (Subtitle != null)
            {
                string subtitle = Subtitle.Get(RunningContext);
                if (!string.IsNullOrEmpty(subtitle))
                {
                    if (SubtitleEvaluable && !IsDesigningControl)
                    {
                        subtitle = new DynamicText(subtitle).Evaluate(RunningContext, CreateExpressionContext());
                    }
                    Page.Subtitle = subtitle;
                }
            }
        }
    }
}
