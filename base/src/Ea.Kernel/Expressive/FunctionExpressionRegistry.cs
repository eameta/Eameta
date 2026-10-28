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
using System.Collections.Specialized;
using System.Text;
using Antlr.Runtime.Tree;
using Ea.Extensive;
using Ea.Properties;

namespace Ea.Expressive
{
    /// <summary>
    /// 函数表达式注册管理器
    /// </summary>
    public sealed class FunctionExpressionRegistry
    {
        private readonly Dictionary<string, FunctionInfo> dictionary = new(StringComparer.CurrentCultureIgnoreCase);

        /// <summary>
        /// 函数表达式注册管理器
        /// </summary>
        /// <param name="kernel"></param>
        internal FunctionExpressionRegistry(Kernel kernel)
        {
#if DEBUG
            Debug.AssertIsNotNull(kernel);
#endif
            Expression filterCondition = ExtensionExpression.AttributeSimpleClass(typeof (FunctionExpression), typeof (FunctionExpressionAttribute), false);
            foreach(Type functionType in kernel.Extension.Get(filterCondition).Types)
            {
                FunctionExpressionAttribute attr = (FunctionExpressionAttribute) functionType.GetCustomAttributes(typeof (FunctionExpressionAttribute), false)[0];
                dictionary.Add(attr.Token, new FunctionInfo(functionType, attr));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<string> FunctionTokens
        {
            get => dictionary.Keys;
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<FunctionInfo> Infos
        {
            get => dictionary.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<FunctionInfo> GetSortedInfos()
        {
            List<FunctionInfo> list = new List<FunctionInfo>(Infos);
            list.Sort((info1, info2) =>
            {
                if (info1.Category != info2.Category)
                {
                    return Comparer<int>.Default.Compare((int)info1.Category, (int)info2.Category);
                }
                return string.Compare(info1.Token, info2.Token);
            });
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public Type Get(string token)
        {
            try
            {
                return dictionary[token].Type;
            }
            catch(KeyNotFoundException ex)
            {
                throw new ExpressiveException(Formatter.String(Resources.Ex_Ea_Expressive_FunctionExpressionRegistry_NotFoundByToken, token), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="tree"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public Expression Create(Kernel kernel, CommonTree tree, string token)
        {
            try
            {
                FunctionInfo functionInfo = dictionary[token];
                FunctionExpression expression = kernel.CreateInstance<FunctionExpression>(functionInfo.Type);
                expression.Info = functionInfo;
                return expression;
            }
            catch (Exception ex)
            {
                string message = Formatter.String(Resources.Ex_Ea_Expressive_FunctionExpressionRegistry_NotFoundByToken, token);
                Expression.ExpressionParsePositionException eppe;
                if (ExpressionParser.TrySyntaxError(tree, message, ex, out eppe))
                {
                    // 可以分析细节信息，则封装后抛出
                    throw eppe;
                }
                throw new ExpressiveParseException(message, ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public FunctionInfo GetInfo(string token)
        {
            try
            {
                return dictionary[token];
            }
            catch (KeyNotFoundException ex)
            {
                throw new ExpressiveException(Formatter.String(Resources.Ex_Ea_Expressive_FunctionExpressionRegistry_NotFoundByToken, token), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static FunctionExpressionRegistry Get(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<FunctionExpressionRegistry>(delegate { return new FunctionExpressionRegistry(kernel); });
        }
    }
}
