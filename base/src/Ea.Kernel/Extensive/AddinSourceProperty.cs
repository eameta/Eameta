using System;
using System.IO;
using System.Xml;

namespace Ea.Extensive
{
    /// <summary>
    /// 插件源属性
    /// </summary>
    [Serializable]
    public sealed class AddinSourceProperty
    {
        private string directoryFullPath;
        private bool initialized;

        /// <summary>
        /// 
        /// </summary>
        public AddinSourceProperty()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="directory"></param>
        internal AddinSourceProperty(string directory)
        {
            Directory = directory;
        }

        /// <summary>
        /// 插件属性
        /// </summary>
        /// <param name="section"></param>
        internal AddinSourceProperty(XmlNode section)
        {
            Directory = XmlUtil.ReadAttr(section, nameof(Directory));
        }

        /// <summary>
        /// 插件目录
        /// </summary>
        public string Directory
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runDirectoryFullPath"></param>
        internal void Initialize(string runDirectoryFullPath)
        {
            if (initialized) return;

            directoryFullPath = Path.Combine(runDirectoryFullPath, Directory);
            initialized = true;
        }

        /// <summary>
        /// 
        /// </summary>
        private void CheckInitializd()
        {
            if (!initialized)
            {
                throw new EaException(ExceptionLevel.Fatal, "请先调用配置的初始化！");
            }
        }

        /// <summary>
        /// 获取完全路径
        /// </summary>
        /// <returns></returns>
        public string GetDirectoryFullPath()
        {
            CheckInitializd();
            return directoryFullPath;
        }

    }
}