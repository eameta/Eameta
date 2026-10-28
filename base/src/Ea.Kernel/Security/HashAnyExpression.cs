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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Security
{
    /// <summary>
    /// 计算多种类型参数的Hash值
    /// </summary>
    [FunctionExpression(TOKEN, typeof(byte[]), Category = FunctionCategory.Security, ArgCount = -2)]
    public sealed class HashAnyExpression : FunctionExpression
    {
        /// <summary>
        /// 
        /// </summary>
        public const string TOKEN = "HashAny";

        /// <summary>
        /// 
        /// </summary>
        public HashAnyExpression()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="args"></param>
        public HashAnyExpression(params Expression[] args) : base(args)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression HashType
        {
            get { return Children[0]; }
        }

        /// <summary>
        /// 
        /// </summary>
        protected override string Token
        {
            get { return TOKEN; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override Expression Create()
        {
            return new HashAnyExpression();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="resultType"></param>
        /// <returns></returns>
        protected override object EvaluateImpl(IRunningContext runningContext, ExpressionContext expressionContext, Type resultType)
        {
            string hashType = HashType.EvaluateInternal<string>(runningContext, expressionContext);
            Hasher hasher = new Hasher(Plain.DeserializeEnum<HashType>(hashType));
            foreach (Expression arg in Children.Skip(1))
            {
                object data = arg.EvaluateInternal(runningContext, expressionContext, typeof(object));
                if (data == null)
                {
                    continue;
                }

                if (data is byte[] bytes)
                {
                    hasher.Write(bytes);
                }
                else if (data is string str)
                {
                    hasher.Write(str);
                }
                else if (BaseTypeUtil.IsBaseType(data.GetType()))
                {
                    hasher.Write(BaseTypeUtil.GetBytes(data));
                }
                else
                {
                    throw new ArgumentException($"Unsupported data type for hashing: {data.GetType().FullName}");
                }
            }
            hasher.End();
            return hasher.GetHash();
        }
    }
}
