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

using Ea.Data;
using Ea.Properties;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ParameterAccessObject
    {
        private readonly ExpressionContext owner;
        private readonly Dictionary<string, object> dictionary = new Dictionary<string, object>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal ParameterAccessObject(ExpressionContext owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 设置参数值
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public void Set(string name, object value)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            dictionary[name] = value;
        }

        /// <summary>
        /// 原位设置参数值（即在参数声明的地方设置）
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public void SetOriginal(string name, object value)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            SetOriginalImpl(name, value);
        }

        /// <summary>
        /// 原位设置参数值（即在参数声明的地方设置）
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        private void SetOriginalImpl(string name, object value)
        {
            if (owner.Resource.Parameters.IsSourceFrom(name))
            {
                dictionary[name] = value;
                return;
            }

            var parent = owner.Parent?.Parameters;
            parent?.SetOriginalImpl(name, value);
        }

        /// <summary>
        /// 替换参数值，找到参数值的源，替换源值
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        public void Replace(string name, object value)
        {
            ArgumentValidation.CheckNull(nameof(name), name);
            ReplaceImpl(name, value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        private void ReplaceImpl(string name, object value)
        {
            if (dictionary.ContainsKey(name))
            {
                dictionary[name] = value;
                return;
            }

            if (owner != null && owner.Parent != null)
            {
                owner.Parent.Parameters.ReplaceImpl(name, value);
            }
        }

        #region 获取参数值

        /// <summary>
        /// 获取参数值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public object Get(IRunningContext runningContext, string name)
        {
            ArgumentValidation.CheckNull(nameof(name), name);

            if (owner.Original != null)
            {
                DataItemResourceMapping dirm;
                if (owner.Resource.Mapping.Items.TryGetByMappedGlobalName(name, out dirm))
                {
                    if (dirm.IsExpression)
                    {
                        // 计算表达式
                        return dirm.Expression.Evaluate(runningContext, owner.Original, dirm.MappedType);
                    }
                    else
                    {
                        return owner.Original.Parameters.Get(runningContext, dirm.GlobalName);
                    }
                }
                else
                {
                    return owner.Original.Parameters.Get(runningContext, name);
                }
            }

            object value;
            if (dictionary.TryGetValue(name, out value))
            {
                return value;
            }

            foreach(IExpressionContextProvider provider in owner.Providers)
            {
                if (provider.Parameters != null && provider.Parameters.TryGet(runningContext, name, out value))
                {
                    return value;
                }
            }

            if (owner.Parent != null)
            {
                return owner.Parent.Parameters.Get(runningContext, name);
            }

            // 检查参数是否未声明
            _ = owner.Resource.Parameters.Get(runningContext, name);

            throw new ExpressiveException(Formatter.String(Resources.Ex_Ea_Expressive_ParameterAccessObject_NotFound, name));
        }

        #endregion

        #region 尝试获取参数值

        /// <summary>
        /// 尝试获取参数值
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, string name, out object value)
        {
            ArgumentValidation.CheckNull(nameof(name), name);

            if (owner.Original != null)
            {
                DataItemResourceMapping dirm;
                if (owner.Resource.Mapping.Items.TryGetByMappedGlobalName(name, out dirm))
                {
                    if (dirm.IsExpression)
                    {
                        // 计算表达式
                        value = dirm.Expression.Evaluate(runningContext, owner.Original, dirm.MappedType);
                        return true;
                    }
                    else
                    {
                        return owner.Original.Parameters.TryGet(runningContext, dirm.GlobalName, out value);
                    }
                }
                else
                {
                    return owner.Original.Parameters.TryGet(runningContext, name, out value);
                }
            }

            if (dictionary.TryGetValue(name, out value))
            {
                return true;
            }

            foreach (IExpressionContextProvider provider in owner.Providers)
            {
                if (provider.Parameters != null && provider.Parameters.TryGet(runningContext, name, out value))
                {
                    return true;
                }
            }

            if (owner.Parent != null)
            {
                return owner.Parent.Parameters.TryGet(runningContext, name, out value);
            }

            return false;
        }

        #endregion


        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        internal void CopyTo(ParameterAccessObject target)
        {
            foreach(KeyValuePair<string, object> pair in dictionary)
            {
                target.dictionary.Add(pair.Key, pair.Value);
            }
        }
    }
}
