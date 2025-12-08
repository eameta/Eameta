using Ea.Data;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBfieldHtmlContainerElementControl<T> : AbstractHtmlContainerElementControl, IEdataBfieldControl
        where T: Bfield
    {
        private T bfield;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        protected AbstractBfieldHtmlContainerElementControl(HtmlTag tag) : base(tag)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        /// <param name="dataResourceCreatingType"></param>
        protected AbstractBfieldHtmlContainerElementControl(HtmlTag tag, DataResourceCreatingType dataResourceCreatingType)
            : base(tag, dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 数据名
        /// </summary>
        [XmlIgnoreValue("")]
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
        [PropertyDesigner(DataType2 = typeof(Entity))]
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(DataType2 = typeof(Bfield))]
        public string BfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected T Bfield
        {
            get { return bfield ??= GetBentity(EntityName).Fields.Get<T>(BfieldName); }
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
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            bfield = runningContext.Service<IBentityService>().Get(EntityName).Fields.Get<T>(BfieldName);
        }
    }
}
