using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data
{
    /// <summary>
    /// Edata链接（链接到Edata数据页面）
    /// </summary>
    [ControlTag(ControlTag.Entity, nameof(EntityControlTag.General))]
    [XmlSerializable]
    [Children]
    [HtmlTag(HtmlTag.A)]
    [GuidAttribute("8f056d03-aee3-4cad-a8f5-fdf66fe40e5d")] //036d058fe3aead4ca8f5fdf66fe40e5d
    public sealed class EdataHyperlink : AbstractHtmlA, IEntityControl, IEdataControl
    {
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
        /// 数据项名
        /// </summary>
        [XmlIgnoreValue("")]
        [PropertyDesigner]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 连接前缀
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
        [PropertyDesigner(Data1 = typeof(ResponderFilter))]
        public override ResponderKey ResponderKey
        {
            get { return base.ResponderKey; }
            set { base.ResponderKey = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContext"></param>
        /// <returns></returns>
        private Edata GetEdata(DataContext dataContext)
        {
            return dataContext.Get<Edata>(DataName);
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRendering()
        {
            base.PreRendering();

            if (!Visible || ResponderKey.IsEmpty)
            {
                return;
            }

            Edata data = GetEdata(DataContext);
            Responder responder = Responder.Get(RunningContext, ResponderKey);

            // 此处应考虑数据范围权限

            ((IEdataLocalizer) responder.GetExtension(RunningContext)).AddParametersTo(RunningContext, data.DataKey, Parameters);
        }

        #region 设计时加入新控件后初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void SetContent(IRunningContext runningContext)
        {
            base.SetContent(runningContext);
            if (!ResponderKey.IsEmpty)
            {
                Responder responder = Responder.Get(RunningContext, ResponderKey);
                SetContent(responder.GetPageTitle(runningContext));
            }
        }

        #endregion

        #region 内嵌类 - 响应者过滤

        /// <summary>
        /// 
        /// </summary>
        private sealed class ResponderFilter: IResponderFilter
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="mold"></param>
            /// <returns></returns>
            public bool Filter(Kernel kernel, ResponderMold mold)
            {
                return typeof (IEdataLocalizer).IsAssignableFrom(mold.ExtensionType);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="control"></param>
            /// <param name="responder"></param>
            /// <returns></returns>
            public bool Filter(IRunningContext runningContext, Control control, Responder responder)
            {
                string entityName = control.As<EdataHyperlink>().EntityName;
                IEntityResponderExtension extension = responder.GetExtension(runningContext) as IEntityResponderExtension;
                return extension != null && extension.EntityName == entityName;
            }
        }

        #endregion
    }
}