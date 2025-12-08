using Ea.Authorization;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Web.Operational;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Data.Operational
{
    /// <summary>
    /// 操作按钮基类
    /// </summary>
    public abstract class BentityOperationHyperlink : OperationHyperlink, IBentityOperationControl, IEntityReadonlyControl, IDataControl
    {
        /// <summary>
        /// 
        /// </summary>
        public BentityOperationHyperlink()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected BentityOperationHyperlink(DataResourceCreatingType dataResourceCreatingType) : base(dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 表操作
        /// </summary>
        protected BentityOperation BentityOperation
        {
            get { return (BentityOperation)Operation; }
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName
        {
            get { return BentityOperation?.EntityName; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal protected Bentity Bentity
        {
            get { return BentityOperation?.Bentity; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override void PreRendering()
        {
            base.PreRendering();

            if (!Visible)
            {
                return;
            }

            if (DataContext.Contains<Edata>(DataName))
            {
                Edata data = DataContext.Get<Edata>(DataName);
                Visible = BentityOperation.CheckDataRange(RunningContext, Principal.Current, data, true);
            }
        }
    }
}
