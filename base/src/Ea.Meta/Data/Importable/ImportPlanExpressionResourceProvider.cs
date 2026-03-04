using Ea.Expressive;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Importable
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ImportPlanExpressionResourceProvider : AbstractMetaModelExpressionResourceProvider<ImportPlan>
    {
        /// <summary>
        /// 
        /// </summary>
        public ImportPlanExpressionResourceProvider()
        {
        }

        /// <summary>
        /// 提高效率的初始化方法，同时也可以避免服务启动时调用导致的服务循环启动错误。
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModel"></param>
        public ImportPlanExpressionResourceProvider(IRunningContext runningContext, ImportPlan metaModel) : base(runningContext, metaModel)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="metaModel"></param>
        /// <returns></returns>
        protected override IVariableSourceResourceProvider CreateVariableSource(IRunningContext runningContext, ImportPlan metaModel)
        {
            return new VariableSourceResourceProvider(metaModel.GetDataItemResources());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaModel"></param>
        /// <returns></returns>
        protected override IParameterResourceProvider CreateParameter(IRunningContext runningContext, ImportPlan metaModel)
        {
            return new ParameterResourceProvider(metaModel.GetDataItemResources());
        }

        #region 变量源提供器

        /// <summary>
        /// 
        /// </summary>
        private sealed class VariableSourceResourceProvider : IVariableSourceResourceProvider
        {
            private readonly Dictionary<string, DataItemResource> map;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="map"></param>
            public VariableSourceResourceProvider(Dictionary<string, DataItemResource> map)
            {
                this.map = map;
            }

            /// <summary>
            /// 获取指定数据源前缀的数据项资源
            /// </summary>
            /// <param name="sourcePrefix"></param>
            /// <param name="dataItemResource"></param>
            /// <returns></returns>
            public bool TryGet(string sourcePrefix, out DataItemResource dataItemResource)
            {
                DataItemResource value;
                if (map.TryGetValue(sourcePrefix, out value))
                {
                    if (value.IsVariableSource)
                    {
                        dataItemResource = value;
                        return true;
                    }
                }

                dataItemResource = null;
                return false;
            }

            /// <summary>
            ///
            /// </summary>
            /// <returns></returns>
            public IEnumerator<DataItemResource> GetEnumerator()
            {
                return new DataItemResourceVariableSourceEnumerator(map.Values.GetEnumerator());
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            IEnumerator IEnumerable.GetEnumerator()
            {
                return new DataItemResourceVariableSourceEnumerator(map.Values.GetEnumerator());
            }
        }

        #endregion

        #region 参数源提供器

        /// <summary>
        /// 
        /// </summary>
        private sealed class ParameterResourceProvider : IParameterResourceProvider
        {
            private readonly Dictionary<string, DataItemResource> map;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="map"></param>
            public ParameterResourceProvider(Dictionary<string, DataItemResource> map)
            {
                this.map = map;
            }

            /// <summary>
            /// 获取指定名称的参数
            /// </summary>
            /// <param name="sourcePrefix"></param>
            /// <param name="parameter"></param>
            /// <returns></returns>
            public bool TryGet(string sourcePrefix, out IParameter parameter)
            {
                DataItemResource dataItemResource;
                if (map.TryGetValue(sourcePrefix, out dataItemResource))
                {
                    parameter = new DataItemResourceParameterWrapper(dataItemResource);
                    return true;
                }

                parameter = null;
                return false;
            }

            /// <summary>
            ///
            /// </summary>
            /// <returns></returns>
            public IEnumerator<IParameter> GetEnumerator()
            {
                return new DataItemResourceParameterEnumerator(map.Values.GetEnumerator());
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            IEnumerator IEnumerable.GetEnumerator()
            {
                return new DataItemResourceParameterEnumerator(map.Values.GetEnumerator());
            }
        }

        #endregion
    }
}
