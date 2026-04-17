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

using System.Collections.Generic;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractExpressionResourceProvider : IExpressionResourceProvider
    {
        private bool initialized;

        /// <summary>
        /// 变量来源资源提供器
        /// </summary>
        public virtual IVariableSourceResourceProvider VariableSources
        {
            get { return null; }
        }

        /// <summary>
        /// 参数资源提供器
        /// </summary>
        public virtual IParameterResourceProvider Parameters
        {
            get { return null; }
        }

        #region 序列化和反序列化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="arguments"></param>
        internal void InternalPostDeserialize(Kernel kernel, string[] arguments)
        {
            PostDeserialize(kernel, arguments);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="arguments"></param>
        protected virtual void PostDeserialize(Kernel kernel, string[] arguments)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="arguments"></param>
        internal void InternalAppendArguments(Kernel kernel, List<string> arguments)
        {
            arguments.Add(Plain.Serialize(GetType()));
            AppendArguments(kernel, arguments);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="arguments"></param>
        protected virtual void AppendArguments(Kernel kernel, List<string> arguments)
        {
        }

        #endregion

        /// <summary>
        /// 是否已初始化
        /// </summary>
        public bool Initialized
        {
            get { return initialized; }
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public IExpressionResourceProvider Initialize(IRunningContext runningContext)
        {
            InnerInitialize(runningContext);
            SetInitialized();
            return this;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void InnerInitialize(IRunningContext runningContext)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected void SetInitialized()
        {
            initialized = true;
        }

        #endregion
    }
}
