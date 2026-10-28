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

using Ea.PlainSerialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 压缩表达式，用于不方便明文传输表达式<see cref="Expression"/>的地方，比如用querystring传递，明文会被安全攻防检测为风险
    /// </summary>
    public sealed class ExpressionCompressed
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        public ExpressionCompressed(Expression expression)
        {
            ArgumentValidation.CheckNull(nameof(expression), expression);
            Value = expression;
        }

        /// <summary>
        /// 
        /// </summary>
        public Expression Value
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return Util.ZipBase64Url(Value.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        internal sealed class PlainSerializer : AbstractPlainSerializer<ExpressionCompressed>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, ExpressionCompressed value)
            {
                return Util.ZipBase64Url(kernel.Plain.Serialize(value.Value));
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override ExpressionCompressed Deserialize(Kernel kernel, string text)
            {
                return new ExpressionCompressed(kernel.Plain.Deserialize<Expression>(Util.UnzipBase64Url(text)));
            }
        }
    }
}
