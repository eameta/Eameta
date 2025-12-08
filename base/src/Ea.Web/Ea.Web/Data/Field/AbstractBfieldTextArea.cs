using Ea.Data;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBfieldTextArea<TField> : HtmlTextArea, IEdataBfieldControl where TField : Bfield
    {
        private TField bfield;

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
        /// 数据项标识（可以是数据项标识，也可以是全局名称）
        /// </summary>
        [PropertyDesigner]
        [XmlIgnoreValue("")]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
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
        protected TField Bfield
        {
            get { return bfield ??= GetBentity(EntityName).Fields.Get<TField>(BfieldName); }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override sealed string InitialValue
        {
            get { return base.InitialValue; }
            set { base.InitialValue = value; }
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
    }
}