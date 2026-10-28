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
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using Ea.Concurrent;
using Ea.Data;
using Ea.Logging;

namespace Ea.Debugging
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ProgramDatabaseParser
    {
        private readonly IProgramDatabaseParser parser;
        private readonly ConcurrentDictionary<string, ClassNullable<AssemblyDebugInfo>> cache = new ConcurrentDictionary<string, ClassNullable<AssemblyDebugInfo>>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private ProgramDatabaseParser(Kernel kernel)
        {
            foreach (IProgramDatabaseParser instance in kernel.Extension.CreateInstances<IProgramDatabaseParser>(AddinTypes.Debug))
            {
                parser = instance;
                break;
            }
        }

        /// <summary>
        /// 分析程序集的调试信息（如源代码目录位置，命名空间根等）
        /// </summary>
        /// <param name="assembly"></param>
        /// <param name="logger">日志记录，没有写入器时可以直接采用缓存结果</param>
        /// <returns></returns>
        public AssemblyDebugInfo GetDebugInfo(Assembly assembly, ILogger logger)
        {
            ArgumentValidation.CheckNull(nameof(assembly), assembly);
            if (logger == null || logger == NullLogger.Instance)
            {
                return cache.GetOrAdd(assembly.FullName, delegate { return new ClassNullable<AssemblyDebugInfo>(InnerGetDebugInfo(assembly, NullLogger.Instance)); }).Value;
            }
            return InnerGetDebugInfo(assembly, logger);
        }

        /// <summary>
        /// 分析程序集的调试信息（如源代码目录位置，命名空间根等）
        /// </summary>
        /// <param name="assembly"></param>
        /// <param name="logger"></param>
        /// <returns></returns>
        private AssemblyDebugInfo InnerGetDebugInfo(Assembly assembly, ILogger logger)
        {
            if (parser == null)
            {
                logger.Error("Parser is null.");
                return null;
            }
            logger.InfoFormat("Parser is {0}.", parser);

            string sourceDirectory = parser.GetSourceDirectory(assembly, logger);
            if (sourceDirectory == null)
            {
                logger.Error("Parse Source Directory Failed.");
                return null;
            }
            logger.InfoFormat("Source Directory is \"{0}\".", sourceDirectory);

            // 
            Type resourceManagerProviderType = assembly.GetTypes().FirstOrDefault(type => type.Name == nameof(ResourceManagerProvider), null);
            if (resourceManagerProviderType == null)
            {
                // 无法分析
                return null;
            }

            return new AssemblyDebugInfo(sourceDirectory, resourceManagerProviderType.Namespace);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static ProgramDatabaseParser GetInstance(Kernel kernel)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            return kernel.ObjectPool.GetSingleton<ProgramDatabaseParser>(delegate { return new ProgramDatabaseParser(kernel); });
        }
    }
}