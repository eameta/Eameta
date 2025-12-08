using Ea.Data;
using Ea.Expressive;
using System.Collections;
using System.Collections.Generic;

namespace Ea.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class IdentityExpressionResourceProvider : AbstractExpressionResourceProvider
    {
        private IdentityResourceProvider variables;

        /// <summary>
        /// 
        /// </summary>
        public override IVariableSourceResourceProvider VariableSources
        {
            get { return variables; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InnerInitialize(IRunningContext runningContext)
        {
            base.InnerInitialize(runningContext);
            variables = new IdentityResourceProvider(runningContext);
        }

        #region 内嵌类 - 身份证明资源提供器

        /// <summary>
        /// 身份证明资源提供器
        /// </summary>
        private sealed class IdentityResourceProvider : IVariableSourceResourceProvider
        {
            readonly DataItemResource current;
            private readonly List<DataItemResource> list;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            public IdentityResourceProvider(IRunningContext runningContext)
            {
                list = new List<DataItemResource>();
                IdentityBentitySpec bentitySpec;
                if (BentitySpec.TryGetValid<IdentityBentitySpec>(runningContext, out bentitySpec))
                {
                    current = bentitySpec.RunningDataItemResource;
                    list.Add(current);
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="sourcePrefix"></param>
            /// <param name="dataItemResource"></param>
            /// <returns></returns>
            bool IVariableSourceResourceProvider.TryGet(string sourcePrefix, out DataItemResource dataItemResource)
            {
                if (current == null)
                {
                    dataItemResource = null;
                    return false;
                }

                if (sourcePrefix == current.GlobalName || sourcePrefix == current.Alias)
                {
                    dataItemResource = current;
                    return true;
                }

                dataItemResource = null;
                return false;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            IEnumerator<DataItemResource> IEnumerable<DataItemResource>.GetEnumerator()
            {
                return list.GetEnumerator();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public IEnumerator GetEnumerator()
            {
                return list.GetEnumerator();
            }
        }

        #endregion
    }
}