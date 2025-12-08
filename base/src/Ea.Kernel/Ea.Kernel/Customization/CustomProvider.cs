using Ea.Extensive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Customization
{
    /// <summary>
    /// 客制化提供器
    /// </summary>
    public abstract class CustomProvider<T>: CustomProvider where T : Custom
    {
        /// <summary>
        /// 客制化提供器
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="itemRange"></param>
        protected CustomProvider(string basePath, CustomItemRange itemRange)
        {
            BasePath = basePath;
            ItemRange = itemRange;
        }

        /// <summary>
        /// 客制化类型
        /// </summary>
        public override Type Type
        {
            get { return typeof(T); }
        }

        /// <summary>
        /// 基础路径
        /// </summary>
        public override string BasePath
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public override CustomItemRange ItemRange
        {
            get;
        }
    }

    /// <summary>
    /// 客制化提供器
    /// </summary>
    public abstract class CustomProvider
    {
        /// <summary>
        /// 客制化类型
        /// </summary>
        public abstract Type Type { get; }

        /// <summary>
        /// 基础路径
        /// </summary>
        public abstract string BasePath { get; }

        /// <summary>
        /// 客制化项范围
        /// </summary>
        public abstract CustomItemRange ItemRange { get; }
    }
}
