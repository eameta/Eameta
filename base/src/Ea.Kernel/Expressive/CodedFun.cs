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

using Ea.Emit;
using Ea.Xml;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Ea.Expressive
{
    /// <summary>
    /// 编码型自定义函数
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c7ef9603-4551-4750-af3a-b9af00a59f93")] //0396efc751455047af3ab9af00a59f93
    public sealed class CodedFun : CustomFun
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        internal const string TYPE_NAME = "CustomFuns";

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
        /// <param name="codeBuilder"></param>
        internal static void AppendBeforeFuns(StringBuilder codeBuilder)
        {
            codeBuilder.AppendLine("using System;")
                .AppendLine("using Ea;")
                .AppendLine("public static class CustomFuns").AppendLine("{");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="codeBuilder"></param>
        internal static void AppendAfterFuns(StringBuilder codeBuilder)
        {
            codeBuilder.AppendLine("}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="codeBuilder"></param>
        internal void AppendFunctionStatment(StringBuilder codeBuilder)
        {
            if(IsEmpty()) return;

            codeBuilder.AppendLine($"public static object {FunctionName}(params object[] args){{");
            codeBuilder.AppendLine(Content);
            codeBuilder.AppendLine("}");
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public MethodHandler MethodHandler
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public override object Invoke(IRunningContext runningContext, object[] args)
        {
            if (MethodHandler == null)
            {
                throw new NotImplementedException("编码型自定义函数内容为空，不支持调用，请补全内容后使用。");
            }

            return MethodHandler.Invoke(null, new object[] { args });
        }

        #region 试运行

        /// <summary>
        /// 试运行
        /// </summary>
        /// <param name="runningContext"></param>
        public override void DryRun(IRunningContext runningContext)
        {
            // 生成代码
            StringBuilder codeBuilder = new StringBuilder();
            AppendBeforeFuns(codeBuilder);
            AppendFunctionStatment (codeBuilder);
            AppendAfterFuns(codeBuilder);

            byte[] compiledAssembly = CompileCode(codeBuilder.ToString());
            var loadContext = new CustomAssemblyLoadContext();
            using (var ms = new MemoryStream(compiledAssembly))
            {
                Assembly assembly = loadContext.LoadFromStream(ms);

                // 获取编译后的类型
                Type dynamicType = assembly.GetType(TYPE_NAME);
                if (dynamicType == null)
                {
                    throw new EaException("找不到编译类型");
                }

                if (dynamicType != null)
                {
                    // 获取编译后的方法
                    MethodInfo funMethod = dynamicType.GetMethod(FunctionName);

                    if (funMethod == null)
                    {
                        throw new EaException($"找不到方法{FunctionName}");
                    }

                    // 调用编译后的方法
                    object[] sampleArgs = Args.GetSamples(runningContext);
                    object _ = funMethod.Invoke(null, new object[] { sampleArgs });
                }
            }

            // 卸载 AssemblyLoadContext（从而卸载程序集）
            loadContext.Unload();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            string funName = $"F{Id}";
            if (!IsEmpty())
            {
                MethodHandler = ((CustomFunService)(runningContext.Service<ICustomFunService>())).ClassEmitCache.GetMethodHandler(funName);
            }
        }

        #region 工具方法 - 编译代码

        /// <summary>
        /// 编译代码
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        internal static byte[] CompileCode(string code)
        {
            // 创建语法树
            SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(code);

            // 引用必要的程序集
            var references = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location))
                .Select(a => MetadataReference.CreateFromFile(a.Location))
                .Cast<MetadataReference>()
                .ToList();

            // 创建编译选项
            CSharpCompilationOptions options = new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary);

            // 创建编译对象
            CSharpCompilation compilation = CSharpCompilation.Create(
                "DynamicAssembly",
                new[] { syntaxTree },
                references,
                options
            );

            // 编译代码
            using (var ms = new MemoryStream())
            {
                EmitResult result = compilation.Emit(ms);

                if (!result.Success)
                {
                    // 处理编译错误
                    StringBuilder errorBuilder = new StringBuilder();
                    errorBuilder.AppendLine("编译代码发生错误，代码：")
                        .AppendLine(code)
                        .AppendLine("编译错误为：");
                    foreach (var diagnostic in result.Diagnostics)
                    {
                        errorBuilder.AppendLine(diagnostic.ToString());
                    }
                    Logger.Error(errorBuilder.ToString());

                    throw new EaException(errorBuilder.ToString());
                }

                ms.Seek(0, SeekOrigin.Begin);
                return ms.ToArray();
            }
        }

        #endregion
    }
}
