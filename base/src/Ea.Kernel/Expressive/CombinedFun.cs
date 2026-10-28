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

using Antlr.Runtime;
using Ea.Data;
using Ea.Data.Graphic;
using Ea.Emit;
using Ea.Globalization;
using Ea.Xml;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 组合型函数，即多条表达式组合
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("45609c03-d136-432e-908b-fb37d492d73d")] //039c604536d12e43908bfb37d492d73d
    public class CombinedFun : CustomFun, IMetaModelEasyExpressionResource
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private ExpressionResource expressionResource;
        internal Dictionary<string, IParameter> responseParameters;

        internal Dictionary<string, DataItemResource> dataItemResources;
        internal (string Name, Expression Expression)[] _codes;

        /// <summary>
        /// 
        /// </summary>
        [XmlElement(true)]
        public string Content
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override bool IsEmpty()
        {
            return string.IsNullOrWhiteSpace(Content);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public override object Invoke(IRunningContext runningContext, object[] args)
        {
            ExpressionContext expressionContext = ExpressionContext.Create(runningContext, ExpressionResource);
            for (int argIndex = 0; argIndex < args.Length; argIndex++)
            {
                expressionContext.Parameters.Set(Args[argIndex].Name, args[argIndex]);
            }

            foreach(var nameExpression in _codes)
            {
                object result = nameExpression.Expression.Evaluate(runningContext, expressionContext, typeof(object));
                if (string.IsNullOrEmpty(nameExpression.Name))
                {
                    return result;
                }
                else
                {
                    expressionContext.Parameters.Set(nameExpression.Name, result);
                }
            }

            throw new EaException("格式错误，没有返回值");
        }

        #region 试运行

        /// <summary>
        /// 试运行
        /// </summary>
        /// <param name="runningContext"></param>
        public override void DryRun(IRunningContext runningContext)
        {
            List<(string Name, Expression Expression)> codes = new();
            StringReader reader = new StringReader(Content);
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                Parse(runningContext.Kernel, line, codes);
            }
            CheckCodes(codes); 
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            expressionResource = new ExpressionResource(base.ExpressionResource);
            expressionResource.Providers.Add(CreateMetaModelExpressionResourceProvider(runningContext));

            dataItemResources = new Dictionary<string, DataItemResource>();

            foreach (CustomFunArg arg in Args)
            {
                Add(DataItemResource.Create(arg.DataNetType, false, Id, arg.Name, arg.Name)
                        .AddDisplayName(new PlainMultilingualText(arg.GetDesigningDisplayName(runningContext))));
            }

            // 分析每一行代码
            List<(string Name, Expression Expression)> codes = new();
            StringReader reader = new StringReader(Content);
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                Parse(runningContext.Kernel, line, codes);
            }
            CheckCodes(codes);

            foreach (var nameExpression in codes)
            {
                Add(DataItemResource.Create(typeof(object), false, Id, nameExpression.Name, nameExpression.Name)
                        .AddDisplayName(new PlainMultilingualText(nameExpression.Name)));
            }
            _codes = codes.ToArray();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataItemResource"></param>
        private void Add(DataItemResource dataItemResource)
        {
            dataItemResources.Add(dataItemResource.GlobalName, dataItemResource);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="line"></param>
        /// <param name="codes"></param>
        private static void Parse(Kernel kernel, string line , List<(string Name, Expression Expression)> codes)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                return;
            }

            line = line.Trim();
            if (line.StartsWith("//"))
            {
                // 忽略注释行
                return;
            }

            string parameterName, expressionString;
            if (line.StartsWith("@"))
            {
                int equalIndex = line.IndexOf('=');
                if (equalIndex < 0)
                {
                    throw new EaException("格式错误，正确的格式：@ParameterName = 表达式");
                }
                parameterName = line.Substring(1, equalIndex - 1).Trim();
                expressionString = line.Substring(equalIndex + 1).Trim();
            }
            else
            {
                parameterName = null;
                expressionString = line;
            }
            Expression expression = ExpressionParser.Parse(kernel, expressionString);
            codes.Add((parameterName, expression));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="codes"></param>
        private static void CheckCodes(List<(string Name, Expression Expression)> codes)
        {
            for(int i = 0; i < codes.Count; i++)
            {
                var code = codes[i];
                if (i == codes.Count - 1)
                {
                    // 最后一句
                    if (!string.IsNullOrEmpty(code.Name))
                    {
                        throw new EaException("最后一句格式错误，不能有赋值语句");
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(code.Name))
                    {
                        throw new EaException("格式错误，缺少赋值语句");
                    }
                }
            }
        }

        #region IMetaModelEasyExpressionResource

        /// <summary>
        /// 
        /// </summary>
        /// <param name="aliasOrGlobalName"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        bool IMetaModelEasyExpressionResource.TryGetDataItemResource(string aliasOrGlobalName, out DataItemResource value)
        {
            return dataItemResources.TryGetValue(aliasOrGlobalName, out value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        IEnumerator<DataItemResource> IMetaModelEasyExpressionResource.GetDataItemResourceEnumerator()
        {
            return dataItemResources.Values.GetEnumerator();
        }

        #endregion
    }
}
