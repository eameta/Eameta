using Ea.Collections;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;

namespace Ea.Concurrent
{
    /// <summary>
    /// 可并发目录管理器
    /// </summary>
    /// <remarks>
    /// 要确保根目录以及根目录之下的文件操作都由当前目录管理器管理。
    /// </remarks>
    public sealed class ConcurrentDirectoryManager
    {
        private readonly string rootDirectory;
        private readonly CowDictionary<string, ConcurrentFileManager> fileManagers = new CowDictionary<string, ConcurrentFileManager>();

        /// <summary>
        /// 可并发目录管理器
        /// </summary>
        /// <param name="rootDirectory"></param>
        public ConcurrentDirectoryManager(string rootDirectory)
        {
            this.rootDirectory = rootDirectory;
        }

        /// <summary>
        /// 根目录
        /// </summary>
        public string RootDirectory
        {
            get { return rootDirectory; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="directoryName"></param>
        /// <returns></returns>
        public ConcurrentFileManager Get(string directoryName)
        {
            ArgumentValidation.CheckEmpty(nameof(directoryName), directoryName);

            return fileManagers.GetOrAdd(directoryName, delegate (string dn)
            {
                string directoryPath = Path.Combine(RootDirectory, directoryName);
                Util.EnsureDirectory(directoryPath, false);
                return new ConcurrentFileManager(directoryPath);
            });
        }
    }
}
