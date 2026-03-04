using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 元模型异常
    /// </summary>
    [Serializable]
    public class MetaModelException : EaException
    {
        private MetaModelSource metaModelSource;
        private MetaModelKey metaModelKey;

        /// <summary>
        /// 
        /// </summary>
        private MetaModelException()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaModel"></param>
        /// <param name="message"></param>
        public MetaModelException(IMetaModel metaModel, string message) : base(message)
        {
            SetMetaModel(metaModel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaModel"></param>
        /// <param name="message"></param>
        /// <param name="innerException"></param>
        public MetaModelException(IMetaModel metaModel, string message, Exception innerException) : base(message, innerException)
        {
            SetMetaModel(metaModel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="context"></param>
        protected MetaModelException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        private void SetMetaModel(IMetaModel model)
        {
            metaModelKey = MetaUtil.BuildKey(model);
            metaModelSource = MetaUtil.GetPrimary(model).MetaModelSource;
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaModelSource MetaModelSource
        {
            get { return metaModelSource; }
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaModelKey MetaModelKey
        {
            get { return metaModelKey; }
        }
    }
}
