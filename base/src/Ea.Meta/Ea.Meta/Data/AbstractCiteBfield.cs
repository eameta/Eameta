using System;
using System.Collections.Generic;
using System.Text;
using Ea.Expressive;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractCiteBfield : AbstractNativeBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public string EntityCiteName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public abstract EntityCite EntityCite
        {
            get;
        }

        /// <summary>
        /// 引用删除模式
        /// </summary>
        [XmlIgnoreValue(CiteDeletingMode.Auto)]
        public CiteDeletingMode DeletingMode
        {
            get;
            set;
        } = CiteDeletingMode.Auto;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="segments"></param>
        protected override void AppendDesignPrompt(IRunningContext runningContext, List<string> segments)
        {
            base.AppendDesignPrompt(runningContext, segments);
            segments.Add(runningContext.GetString(DeletingMode) ?? DeletingMode.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetSampleText(IRunningContext runningContext)
        {
            return new string('#', 10);
        }

        /// <summary>
        /// 
        /// </summary>
        public override void ValidateMetaModel()
        {
            base.ValidateMetaModel();

            if (string.IsNullOrEmpty(EntityCiteName))
            {
                throw new BentityException(Formatter.String(Resources.Ex_Ea_Data_AbstractCiteBfield_NullEntityCiteName, Name));
            }
        }
    }
}
