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
    /// 操作多次按钮基类
    /// </summary>
    public abstract class BentityOperationMultipleButton<T>: OperationMultipleButton<T>, IBentityOperationControl, IEntityReadonlyControl where T: BentityOperation
    {
        /// <summary>
        /// 
        /// </summary>
        public BentityOperationMultipleButton()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected BentityOperationMultipleButton(DataResourceCreatingType dataResourceCreatingType) : base(dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName
        {
            get
            {
                if (OperationId.IsEmpty || !HasRunningContext())
                {
                    return null;
                }
                return Operation.EntityName;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        internal protected Bentity Bentity
        {
            get { return Operation.Bentity; }
        }
    }
}
