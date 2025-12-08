using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data.Interactive
{
    /// <summary>
    /// 暂不实现，引用多表比较复杂且用处不大
    /// </summary>
    [XmlSerializable]
    [Guid("d0d57403-c9a3-427f-a869-d0757c79c30f")] //0374d5d0a3c97f42a869d0757c79c30f
    public sealed class BicitefieldIntercomputationSource : SecondaryMetaModel, IBfieldIntercomputationSource
    {
        /// <summary>
        /// 来源数据源前缀
        /// </summary>
        public string SourceSourcePrefix
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// 来源表
        /// </summary>
        public Bentity SourceBentity
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// 
        /// </summary>
        public ExpressionResource SourceExpressionResource
        {
            get;
            private set;
        }

        /// <summary>
        /// 尝试获取来源数据
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <param name="source"></param>
        /// <returns></returns>
        public bool TryGetSource(IRunningContext runningContext, Edata current, out Edata source)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="current"></param>
        /// <param name="criteria"></param>
        public void ProcessSourceCriteria(IRunningContext runningContext, Edata current, ICriteria criteria)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public BfieldIntercomputation Intercomputation
        {
            get { throw new NotImplementedException(); }
        }

        public BfieldIntercomputationItemCollection Items => throw new NotImplementedException();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Meta.SecondaryMetaModelPathSegment CreatePathSegment()
        {
            throw new NotImplementedException();
        }
    }
}
