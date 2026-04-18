// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class MetaParameterExpressionResourceProvider : AbstractExpressionResourceProvider
    {
        private MetaParameterResourceProvider parameters;

        /// <summary>
        /// 
        /// </summary>
        public override IParameterResourceProvider Parameters
        {
            get { return parameters; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InnerInitialize(IRunningContext runningContext)
        {
            base.InnerInitialize(runningContext);
            parameters = new MetaParameterResourceProvider(runningContext);
        }

        #region 内嵌类 - 参数资源提供器

        /// <summary>
        /// 系统参数资源提供器
        /// </summary>
        private sealed class MetaParameterResourceProvider : IParameterResourceProvider
        {
            private readonly IMetaParameterService service;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            public MetaParameterResourceProvider(IRunningContext runningContext)
            {
                service = runningContext.Service<IMetaParameterService>();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="name"></param>
            /// <param name="parameter"></param>
            /// <returns></returns>
            bool IParameterResourceProvider.TryGet(string name, out IParameter parameter)
            {
                if (name.StartsWith(AbstractMetaParameter.META_PREFIX))
                {
                    Comb id = Plain.DeserializeComb(name.Substring(AbstractMetaParameter.META_PREFIX.Length));
                    if (service.TryGet(id, out AbstractMetaParameter metaParameter))
                    {
                        parameter = metaParameter;
                        return true;
                    }
                }

                parameter = null;
                return false;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            System.Collections.Generic.IEnumerator<IParameter> System.Collections.Generic.IEnumerable<IParameter>.GetEnumerator()
            {
                return service.Parameters.GetEnumerator();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
            {
                return service.Parameters.GetEnumerator();
            }
        }

        #endregion
    }
}