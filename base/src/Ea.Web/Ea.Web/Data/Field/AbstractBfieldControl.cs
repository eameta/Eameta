using Ea.Data;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBfieldControl<T> : Control, IEdataBfieldControl
        where T: Bfield
    {
        private T bfield;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractBfieldControl()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected AbstractBfieldControl(DataResourceCreatingType dataResourceCreatingType)
            : base(dataResourceCreatingType)
        {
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
        /// 数据名
        /// </summary>
        [PropertyDesigner]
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
        protected T Bfield => bfield ??= GetBentity(EntityName).Fields.Get<T>(BfieldName);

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
