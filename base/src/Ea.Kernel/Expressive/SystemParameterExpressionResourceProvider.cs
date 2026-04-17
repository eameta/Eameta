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
    public sealed class SystemParameterExpressionResourceProvider : AbstractExpressionResourceProvider
    {
        private SystemParameterResourceProvider parameters;

        /// <summary>
        /// 
        /// </summary>
        public SystemParameterExpressionResourceProvider()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        public SystemParameterExpressionResourceProvider(Kernel kernel)
        {
            ArgumentValidation.CheckNull("kernel", kernel);
            parameters = new SystemParameterResourceProvider(kernel);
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
            parameters = new SystemParameterResourceProvider(runningContext.Kernel);
        }

        #region 内嵌类 - 系统参数资源提供器

        /// <summary>
        /// 系统参数资源提供器
        /// </summary>
        private sealed class SystemParameterResourceProvider : IParameterResourceProvider
        {
            private readonly SystemParameterManager manager;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            public SystemParameterResourceProvider(Kernel kernel)
            {
                manager = SystemParameterManager.GetManager(kernel);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="name"></param>
            /// <param name="parameter"></param>
            /// <returns></returns>
            bool IParameterResourceProvider.TryGet(string name, out IParameter parameter)
            {
                return manager.TryGet(name, out parameter);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            System.Collections.Generic.IEnumerator<IParameter> System.Collections.Generic.IEnumerable<IParameter>.GetEnumerator()
            {
                return manager.GetEnumerator();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
            {
                return manager.GetEnumerator();
            }
        }

        #endregion
    }
}