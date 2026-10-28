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

using Ea.Expressive;
using System;
using System.Collections.Generic;

namespace Ea.Acting
{
    /// <summary>
    /// 
    /// </summary>
    [Obsolete("可能没用了，以后记得删除")]
    public sealed class RequestActionAfterExpressionResourceProvider : AbstractExpressionResourceProvider
    {
        private MetaModelKey modelKey;
        private RequestAction requestAction;
        private ParameterResourceProvider parameters;

        /// <summary>
        /// 
        /// </summary>
        public RequestActionAfterExpressionResourceProvider()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="requestAction"></param>
        public RequestActionAfterExpressionResourceProvider(RequestAction requestAction)
        {
            ArgumentValidation.CheckNull(nameof(requestAction), requestAction);
            this.requestAction = requestAction;
            modelKey = MetaUtil.BuildKey(requestAction);
            parameters = new ParameterResourceProvider(this);
            SetInitialized();
        }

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

            requestAction = (RequestAction)MetaUtil.GetModelManager(runningContext.Kernel).Get(runningContext, modelKey);
            parameters = new ParameterResourceProvider(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="arguments"></param>
        protected override void AppendArguments(Kernel kernel, List<string> arguments)
        {
            base.AppendArguments(kernel, arguments);
            arguments.Add(modelKey.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="arguments"></param>
        protected override void PostDeserialize(Kernel kernel, string[] arguments)
        {
            base.PostDeserialize(kernel, arguments);
            modelKey = kernel.Plain.Deserialize<MetaModelKey>(arguments[1]);
        }

        #region 内嵌类 - 参数资源提供器

        /// <summary>
        /// 参数资源提供器
        /// </summary>
        private sealed class ParameterResourceProvider : IParameterResourceProvider
        {
            private readonly RequestActionAfterExpressionResourceProvider owner;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="owner"></param>
            public ParameterResourceProvider(RequestActionAfterExpressionResourceProvider owner)
            {
                this.owner = owner;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="name"></param>
            /// <param name="parameter"></param>
            /// <returns></returns>
            bool IParameterResourceProvider.TryGet(string name, out IParameter parameter)
            {
                return owner.requestAction.responseParameters.TryGetValue(name, out parameter);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            System.Collections.Generic.IEnumerator<IParameter> System.Collections.Generic.IEnumerable<IParameter>.GetEnumerator()
            {
                return owner.requestAction.responseParameters.Values.GetEnumerator();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
            {
                return owner.requestAction.responseParameters.Values.GetEnumerator();
            }
        }

        #endregion
    }
}