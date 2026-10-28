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
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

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
        /// 编译缓存方案的版本号。生成代码模板或缓存键计算方式变化时递增,使旧缓存自动失效。
        /// </summary>
        private const string CompileCacheSchema = "CustomFuns.v1";

        /// <summary>
        /// 按程序集文件路径缓存编译引用,避免同一进程内多次编译时重复解析程序集元数据。
        /// 缓存键附带文件的最后写入时间,程序集文件被替换后可自动重建引用。
        /// </summary>
        private static readonly ConcurrentDictionary<string, MetadataReference> ReferenceCache =
            new ConcurrentDictionary<string, MetadataReference>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// 编译代码
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        internal static byte[] CompileCode(string code)
        {
            return CompileCodeCore(code, CollectCompilationReferences().References);
        }

        /// <summary>
        /// 编译代码,并优先复用缓存目录中与输入(代码 + 引用集合)匹配的编译产物,避免每次启动都重新编译。
        /// </summary>
        /// <param name="cacheDirectory">编译产物缓存目录</param>
        /// <param name="code"></param>
        /// <returns></returns>
        internal static byte[] CompileCodeWithCache(string cacheDirectory, string code)
        {
            ArgumentValidation.CheckEmpty(nameof(cacheDirectory), cacheDirectory);

            CompilationReferenceSet referenceSet = CollectCompilationReferences();
            string cacheFile = Path.Combine(cacheDirectory, ComputeCacheFileName(code, referenceSet.Fingerprint));

            // 命中缓存:直接返回已编译程序集,跳过 Roslyn 解析与编译
            try
            {
                if (File.Exists(cacheFile))
                {
                    return File.ReadAllBytes(cacheFile);
                }
            }
            catch (Exception ex) when (IsCacheIoException(ex))
            {
                Logger.Warn($"读取自定义函数编译缓存失败,将重新编译：{cacheFile}", ex);
            }

            byte[] compiled = CompileCodeCore(code, referenceSet.References);

            // 保存编译产物;失败不影响本次启动(下次重新编译即可)
            try
            {
                // 先写临时文件再原子替换,避免多个进程同时写同一缓存文件导致内容损坏
                string tempFile = cacheFile + "." + Guid.NewGuid().ToString("N") + ".tmp";
                File.WriteAllBytes(tempFile, compiled);
                File.Move(tempFile, cacheFile, true);
            }
            catch (Exception ex) when (IsCacheIoException(ex))
            {
                Logger.Warn($"保存自定义函数编译缓存失败：{cacheFile}", ex);
            }

            return compiled;
        }

        /// <summary>
        /// 编译产物文件名,由代码内容与引用程序集集合共同决定;两者任一变化都会产生新的缓存文件。
        /// </summary>
        private static string ComputeCacheFileName(string code, string referenceFingerprint)
        {
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(code + "\n" + CompileCacheSchema + "\n" + referenceFingerprint));
            return "CustomFuns-" + Convert.ToHexString(hash).ToLowerInvariant() + ".dll";
        }

        /// <summary>
        /// 收集编译所需的程序集引用(去重、剔除卫星程序集)并计算引用指纹。
        /// </summary>
        private static CompilationReferenceSet CollectCompilationReferences()
        {
            var references = new List<MetadataReference>();
            var fingerprints = new List<string>();
            var seenLocations = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.IsDynamic)
                {
                    continue;
                }

                string location = assembly.Location;
                if (string.IsNullOrEmpty(location))
                {
                    continue;
                }

                // 同一文件可能被加载出多个 Assembly 实例(如按路径重复加载),只引用一次
                if (!seenLocations.Add(location))
                {
                    continue;
                }

                // 卫星(资源)程序集不包含可引用的类型,无需参与编译
                if (Path.GetFileName(location).EndsWith(".resources.dll", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                // 文件可能已被清理(如 shadow copy),已不存在的程序集无法创建引用
                if (!File.Exists(location))
                {
                    continue;
                }

                string referenceCacheKey = location + "|" + File.GetLastWriteTimeUtc(location).Ticks;
                references.Add(ReferenceCache.GetOrAdd(referenceCacheKey, key => MetadataReference.CreateFromFile(location)));

                AssemblyName assemblyName = assembly.GetName();
                fingerprints.Add(assemblyName.Name + "|" + assembly.ManifestModule.ModuleVersionId);
            }

            // GetAssemblies 的返回顺序不稳定,排序后再计算指纹,避免无意义的缓存失效
            fingerprints.Sort(StringComparer.Ordinal);

            return new CompilationReferenceSet
            {
                References = references,
                Fingerprint = string.Join("\n", fingerprints)
            };
        }

        /// <summary>
        /// 缓存读写的 IO 异常。缓存只是优化手段,任何 IO 失败都应回退到直接编译。
        /// </summary>
        private static bool IsCacheIoException(Exception ex)
        {
            return ex is IOException || ex is UnauthorizedAccessException;
        }

        /// <summary>
        /// 编译代码主体
        /// </summary>
        /// <param name="code"></param>
        /// <param name="references"></param>
        /// <returns></returns>
        private static byte[] CompileCodeCore(string code, List<MetadataReference> references)
        {
            // 创建语法树
            SyntaxTree syntaxTree = CSharpSyntaxTree.ParseText(code);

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

        /// <summary>
        /// 编译引用集合
        /// </summary>
        private sealed class CompilationReferenceSet
        {
            public List<MetadataReference> References
            {
                get;
                set;
            }

            public string Fingerprint
            {
                get;
                set;
            }
        }

        #endregion
    }
}
