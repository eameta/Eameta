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
using System.IO;
using System.Reflection;
using System.Text;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExpressionDisplayTextPlain
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly Dictionary<Type, IExpressionDisplayTextPlainAdapter> adapters = new Dictionary<Type, IExpressionDisplayTextPlainAdapter>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private ExpressionDisplayTextPlain(Kernel kernel)
        {
            foreach(IExpressionDisplayTextPlainAdapter adapter in kernel.Extension.CreateInstances<IExpressionDisplayTextPlainAdapter>())
            {
                adapters.Add(adapter.Type, adapter);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="displayTextType"></param>
        /// <returns></returns>
        private IExpressionDisplayTextPlainAdapter GetAdapter(Type displayTextType)
        {
            try
            {
                return adapters[displayTextType];
            }
            catch(KeyNotFoundException ex)
            {
                throw new ExpressiveException(string.Format("找不到类型为“{0}”的表达式显示文本对应的适配器。", displayTextType), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <param name="writer"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public void Write(IRunningContext runningContext, ExpressionResource resource, Expression expression, StringBuilder writer, ExpressionDisplayOptions options)
        {
            ExpressionDisplayTextBuilder builder = new ExpressionDisplayTextBuilder();
            expression.WriteDisplayText(builder, options ?? ExpressionDisplayOptions.Default);

            options ??= ExpressionDisplayOptions.Default;
            foreach (ExpressionDisplayText displayText in builder)
            {
                IExpressionDisplayTextPlainAdapter adapter = GetAdapter(displayText.GetType());
                adapter.Write(runningContext, resource, displayText, writer, options);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <param name="writer"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public void Write(IRunningContext runningContext, ExpressionResource resource, Expression expression, TextWriter writer, ExpressionDisplayOptions options)
        {
            options ??= ExpressionDisplayOptions.Default;

            ExpressionDisplayTextBuilder builder = new ExpressionDisplayTextBuilder();
            expression.WriteDisplayText(builder, options);

            StringBuilder stringBuilder = new StringBuilder();
            foreach (ExpressionDisplayText displayText in builder)
            {
                IExpressionDisplayTextPlainAdapter adapter = GetAdapter(displayText.GetType());
                adapter.Write(runningContext, resource, displayText, stringBuilder, options);
            }
            writer.Write(stringBuilder);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="expression"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static string Get(IRunningContext runningContext, ExpressionResource resource, Expression expression, ExpressionDisplayOptions options)
        {
            StringBuilder writer = new StringBuilder();
            GetInstance(runningContext.Kernel).Write(runningContext, resource, expression, writer, options);
            return writer.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="resource"></param>
        /// <param name="orders"></param>
        /// <param name="options"></param>
        /// <returns></returns>
        public static string Get(IRunningContext runningContext, ExpressionResource resource, OrderCollection orders, ExpressionDisplayOptions options)
        {
            if (orders == null || orders.Count == 0)
            {
                return string.Empty;
            }

            StringBuilder writer = new StringBuilder();
            ExpressionDisplayTextPlain plain = GetInstance(runningContext.Kernel);
            foreach(Order order in orders)
            {
                plain.Write(runningContext, resource, order.Expression, writer, options);
                writer.Append(Formatter.SPACE);
                writer.Append(runningContext.Kernel.Resource.GetString(order.Direction));
                writer.Append(Formatter.COMMA_SPACE);
            }
            if (writer.Length > 0)
            {
                writer.Length = writer.Length - Formatter.COMMA_SPACE.Length;
            }
            return writer.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static ExpressionDisplayTextPlain GetInstance(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<ExpressionDisplayTextPlain>(delegate { return new ExpressionDisplayTextPlain(kernel); });
        }
    }
}
