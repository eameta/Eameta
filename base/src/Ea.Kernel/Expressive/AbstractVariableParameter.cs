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

using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractVariableParameter: IParameter
    {
        /// <summary>
        /// 
        /// </summary>
        public const string VAR_PREFIX = "Var:";

        private readonly string name;
        private readonly string displayName;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="localName"></param>
        /// <param name="displayName"></param>
        protected AbstractVariableParameter(string localName, string displayName)
        {
            name = VAR_PREFIX + localName;
            this.displayName = displayName;
        }

        /// <summary>
        /// 参数名（作用域内唯一）
        /// </summary>
        public virtual string Name
        {
            get => name;
        }

        /// <summary>
        /// 参数分类
        /// </summary>
        public ParameterType ParameterType
        {
            get => ParameterType.Var;
        }

        /// <summary>
        /// 是否是全局参数（默认为全局参数）
        /// </summary>
        public virtual bool IsGlobal
        {
            get { return false; }
        }

        /// <summary>
        /// 友好参数名，系统参数都为空
        /// </summary>
        public string FriendlyName { get => null; }

        /// <summary>
        /// 数据类型
        /// </summary>
        public abstract Type Type { get; }

        /// <summary>
        /// 获取数据类型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public abstract DataType GetDataType(IRunningContext runningContext);

        /// <summary>
        /// 获取参数值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public virtual object GetValue(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            return expressionContext.Parameters.Get(runningContext, Name);
        }

        /// <summary>
        /// 获取显示名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDisplayName(IRunningContext runningContext)
        {
            return displayName ?? Name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="localName"></param>
        /// <returns></returns>
        public static string GetName(string localName)
        {
            return VAR_PREFIX + localName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        internal void InternalInitialize(Kernel kernel)
        {
            Initialize(kernel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        protected virtual void Initialize(Kernel kernel)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dict"></param>
        public void AddTo(IDictionary<string, IParameter> dict)
        {
            dict.Add(Name, this);
        }
    }
}
