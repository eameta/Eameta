using System;
using System.Collections.Generic;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractSingletonMetaModel : PrimaryMetaModel, ISingletonMetaModel
    {
        private bool isEmpty;
        
        /// <summary>
        /// 是否为空模型
        /// </summary>
        public bool IsEmpty
        {
            get { return MetaModelSource == MetaModelSource.None || isEmpty; }
            protected set { isEmpty = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override bool IsValid()
        {
            return base.IsValid() && !IsEmpty;
        }
    }
}
