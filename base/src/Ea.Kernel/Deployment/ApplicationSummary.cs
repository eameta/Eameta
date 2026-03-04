using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Meta;
using Ea.Text;
using Ea.Xml;

namespace Ea.Deployment
{
    /// <summary>
    /// 应用包描述
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c0d37403-33bd-49fc-b441-07368e592fa0")] //0374d3c0bd33fc49b44107368e592fa0
    public sealed class ApplicationSummary
    {
        /// <summary>
        /// 
        /// </summary>
        public const string FILE_NAME = DeploymentPackage.FILE_NAME + "Summary.xml";

        private ApplicationPackage package;

        /// <summary>
        /// 
        /// </summary>
        public ApplicationSummary()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="package"></param>
        internal ApplicationSummary(ApplicationPackage package)
        {
            Package = package;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public ApplicationPackage Package
        {
            get { return package; }
            internal set { package = value; }
        }

        /// <summary>
        /// 应用标识
        /// </summary>
        public Comb ApplicationId
        {
            get;
            set;
        }

        /// <summary>
        /// 显示名
        /// </summary>
        public string DisplayName
        {
            get;
            set;
        }

        /// <summary>
        /// 运行库版本
        /// </summary>
        public Version RuntimeVersion
        {
            get;
            set;
        }

        /// <summary>
        /// 元模型来源
        /// </summary>
        public MetaModelSource MetaModelSource
        {
            get;
            set;
        }

        /// <summary>
        /// 基础级元数据
        /// </summary>
        public ApplicationMetaSummary BasicMeta
        {
            get;
            set;
        }

        /// <summary>
        /// 行业级元数据
        /// </summary>
        public ApplicationMetaSummary SpecialMeta
        {
            get;
            set;
        }

        /// <summary>
        /// 实施级元数据
        /// </summary>
        public ApplicationMetaSummary ImplementMeta
        {
            get;
            set;
        }

        /// <summary>
        /// 常量数据表数量
        /// </summary>
        public int ConstEntityCount
        {
            get;
            set;
        }

        /// <summary>
        /// 常量数据记录数量
        /// </summary>
        public int ConstRecorderCount
        {
            get;
            set;
        }

        /// <summary>
        /// 初始数据表数量
        /// </summary>
        public int InitialEntityCount
        {
            get;
            set;
        }

        /// <summary>
        /// 初始数据记录数量
        /// </summary>
        public int InitialRecorderCount
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsValid()
        {
            if (BasicMeta == null)
            {
                return false;
            }

            if (SpecialMeta == null)
            {
                return ImplementMeta == null;
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Save(IRunningContext runningContext)
        {
            string xml = XmlUtil.Serialize(runningContext.Kernel, this);
            File.WriteAllText(Path.Combine(Package.BaseDirectory, FILE_NAME), xml, EncodingWithoutBom.Utf8);
        }
    }
}
