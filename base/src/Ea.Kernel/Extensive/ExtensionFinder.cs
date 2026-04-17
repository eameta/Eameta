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
using System.Diagnostics;
using System.Reflection;
using System.Text;
using Ea.Expressive;
using Ea.Properties;

namespace Ea.Extensive
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class ExtensionFinder
    {
        private readonly AddinManager addinManager;
        private readonly AddinTypes addinTypes;
        private readonly Addin[] addins;

        /// <summary>
        /// 扩展查找器
        /// </summary>
        /// <param name="addinManager"></param>
        /// <param name="addinTypes"></param>
        internal ExtensionFinder(AddinManager addinManager, AddinTypes addinTypes)
        {
            Debug.Assert(addinManager != null);
            this.addinManager = addinManager;
            this.addinTypes = addinTypes;
        }

        /// <summary>
        /// 扩展查找器
        /// </summary>
        /// <param name="addins"></param>
        internal ExtensionFinder(params Addin[] addins)
        {
            this.addins = addins;
        }

        /// <summary>
        /// 扩展点查找器
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public List<Type> Find(Expression expression)
        {
#if DEBUG
            Debug.AssertIsNotNull(expression);
#endif
            List<Type> results = new List<Type>();
            if (addins != null)
            {
                foreach (Addin addin in addins)
                {
                    FindImpl(addin, expression, results);
                }
            }
            else
            {
                foreach (Addin addin in addinManager.Addins)
                {
                    if (addinTypes == AddinTypes.None)
                    {
                        // “无类型”仅匹配“无类型”
                        if (addinTypes != AddinTypes.None)
                        {
                            continue;
                        }
                    }
                    else
                    {
                        // 指定类型时，按类型匹配任一
                        if (addinTypes != AddinTypes.All && (addin.AddinTypes & addinTypes) == 0)
                        {
                            continue;
                        }
                    }

                    FindImpl(addin, expression, results);
                }
            }
            return results;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="addin"></param>
        /// <param name="expression"></param>
        /// <param name="results"></param>
        private static void FindImpl(Addin addin, Expression expression, List<Type> results)
        {
            Assembly assembly = addin.Assembly;

            try
            {
                foreach (Type type in assembly.GetTypes())
                {
                    if (expression.Evaluate<bool>(ExtensionExpressionContextProvider.CreateExpressionContext(type)))
                    {
                        results.Add(type);
                    }
                }
            }
            catch (ReflectionTypeLoadException ex)
            {
                StringBuilder builder = new StringBuilder();
                foreach (Exception loadException in ex.LoaderExceptions)
                {
                    builder.AppendLine(EaException.MessageAndStack(loadException));
                }

                throw new AddinLoadException(String.Format(Resources.Ex_Ea_Extensive_ExtensionFinder_AddinReflectionTypeLoadException, assembly, builder.ToString()), ex);
            }
        }
    }
}