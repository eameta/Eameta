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
    public abstract class AbstractSystemParameter : IParameter
    {
        /// <summary>
        /// 
        /// </summary>
        public const string SYS_PREFIX = "Sys:";

        private readonly string name;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractSystemParameter()
        {
            name = BuildName(GetType());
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
            get => ParameterType.Sys;
        }

        /// <summary>
        /// 是否是全局参数（默认为全局参数）
        /// </summary>
        public virtual bool IsGlobal
        {
            get { return true; }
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
        public abstract object GetValue(IRunningContext runningContext, ExpressionContext expressionContext);

        /// <summary>
        /// 获取显示名
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string GetDisplayName(IRunningContext runningContext)
        {
            return runningContext.Kernel.Resource.GetString(GetType()) ?? GetType().Name;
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
        /// <param name="type"></param>
        /// <returns></returns>
        internal protected static string BuildName(Type type)
        {
            const string suffix = "Parameter";
            string name = type.Name;
            if (name.EndsWith(suffix))
            {
                name = name.Substring(0, name.Length - suffix.Length);
            }
            return SYS_PREFIX + name;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static string BuildName<T>() where T: AbstractSystemParameter
        {
            return BuildName(typeof(T));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static Expression BuildExpression<T>() where T : AbstractSystemParameter
        {
            return new ParameterExpression(BuildName(typeof(T)));
        }
    }
}
