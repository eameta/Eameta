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
using Ea.Data;
using Ea.Properties;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class VariableSourceAccessObject
    {
        private readonly ExpressionContext owner;
        private readonly Dictionary<string, IVariableSource> dictionary = new Dictionary<string, IVariableSource>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal VariableSourceAccessObject(ExpressionContext owner)
        {
            this.owner = owner;
        }

        #region 获取指定名称的变量

        /// <summary>
        /// 获取指定名称的变量
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="runningContext"></param>
        /// <param name="sourcePrefixOrAlias"></param>
        /// <returns></returns>
        public T Get<T>(IRunningContext runningContext, string sourcePrefixOrAlias) where T : IVariableSource
        {
            ArgumentValidation.CheckNull(nameof(sourcePrefixOrAlias), sourcePrefixOrAlias);

            if (owner.Original != null)
            {
                DataItemResourceMapping dirm;
                if (owner.Resource.Mapping.Items.TryGetByMappedGlobalName(sourcePrefixOrAlias, out dirm))
                {
                    if (dirm.IsExpression)
                    {
                        // 计算表达式
                        return dirm.Expression.Evaluate<T>(runningContext, owner.Original);
                    }
                    else
                    {
                        return owner.Original.VariableSources.Get<T>(runningContext, dirm.GlobalName);
                    }
                }
                else
                {
                    return owner.Original.VariableSources.Get<T>(runningContext, sourcePrefixOrAlias);
                }
            }

            // 将别名换成全局名
            string sourcePrefix = owner.Resource.EnsureGetSourcePrefix(sourcePrefixOrAlias);

            IVariableSource value;
            if (dictionary.TryGetValue(sourcePrefix, out value))
            {
                return (T) value;
            }

            foreach (IExpressionContextProvider provider in owner.Providers)
            {
                if (provider.VariableSources != null && provider.VariableSources.TryGet(runningContext, sourcePrefix, out value))
                {
                    return (T) value;
                }
            }

            if (owner.Parent != null)
            {
                return owner.Parent.VariableSources.Get<T>(runningContext, sourcePrefixOrAlias);
            }

            throw new ExpressiveException(Formatter.String(Resources.Ex_Ea_Expressive_VariableSourceAccessObject_NotFound, sourcePrefixOrAlias));
        }

        #endregion

        #region 尝试获取指定名称的变量

        /// <summary>
        /// 尝试获取指定名称的变量
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourcePrefixOrAlias"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryGet(IRunningContext runningContext, string sourcePrefixOrAlias, out IVariableSource value)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(sourcePrefixOrAlias), sourcePrefixOrAlias);

            if (owner.Original != null)
            {
                DataItemResourceMapping dirm;
                if (owner.Resource.Mapping.Items.TryGetByMappedGlobalName(sourcePrefixOrAlias, out dirm))
                {
                    if (dirm.IsExpression)
                    {
                        // 计算表达式
                        object valueObject = dirm.Expression.Evaluate<object>(runningContext, owner.Original);
                        if (valueObject is IVariableSource variableSource)
                        {
                            value = variableSource;
                            return true;
                        }
                        value = null;
                        return false;
                    }
                    else
                    {
                        return owner.Original.VariableSources.TryGet(runningContext, dirm.GlobalName, out value);
                    }
                }
                else
                {
                    return owner.Original.VariableSources.TryGet(runningContext, sourcePrefixOrAlias, out value);
                }
            }

            // 将别名换成全局名
            string sourcePrefix = owner.Resource.EnsureGetSourcePrefix(sourcePrefixOrAlias);

            if (dictionary.TryGetValue(sourcePrefix, out IVariableSource vs))
            {
                value = vs;
                return true;
            }

            foreach (IExpressionContextProvider provider in owner.Providers)
            {
                if (provider.VariableSources != null && provider.VariableSources.TryGet(runningContext, sourcePrefix, out value))
                {
                    return true;
                }
            }

            if (owner.Parent != null)
            {
                // 继续用全局名向下查询，因为再别名就不符合当前别名覆盖的原则
                return owner.Parent.VariableSources.TryGet(runningContext, sourcePrefix, out value);
            }

            value = null;
            return false;
        }

        #endregion

        /// <summary>
        /// 设置指定名称的变量
        /// </summary>
        /// <param name="sourcePrefixOrAlias"></param>
        /// <param name="value"></param>
        public void Set(string sourcePrefixOrAlias, IVariableSource value)
        {
            ArgumentValidation.CheckNull(nameof(sourcePrefixOrAlias), sourcePrefixOrAlias);
            string sourcePrefix = owner.Resource.EnsureGetSourcePrefix(sourcePrefixOrAlias);
            dictionary[sourcePrefix] = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefixOrAlias"></param>
        public void Remove(string sourcePrefixOrAlias)
        {
            ArgumentValidation.CheckNull(nameof(sourcePrefixOrAlias), sourcePrefixOrAlias);
            string sourcePrefix = owner.Resource.EnsureGetSourcePrefix(sourcePrefixOrAlias);
            dictionary.Remove(sourcePrefix);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        [Obsolete]
        internal void CopyTo(VariableSourceAccessObject target)
        {
            foreach(KeyValuePair<string, IVariableSource> pair in dictionary)
            {
                target.dictionary.Add(pair.Key, pair.Value);
            }
        }
    }
}