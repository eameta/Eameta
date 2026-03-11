using System;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace Ea.Web.Script
{
    /// <summary>
    /// 控件脚本特征
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class ScriptAttribute : Attribute
    {
        /// <summary>
        /// 控件脚本特征
        /// </summary>
        public ScriptAttribute()
        {
        }

        /// <summary>
        /// 标签式嵌入脚本
        /// </summary>
        public string[] Tags
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool HasTag
        {
            get => Tags != null && Tags.Length > 0;
        }

        /// <summary>
        /// 控件前脚本采用模块方式
        /// </summary>
        [Obsolete]
        public bool BeforeIsModule
        {
            get;
            set;
        }

        /// <summary>
        /// 控件前模块方式脚本引入项
        /// </summary>
        public string[] BeforeImports
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> GetBeforeImports()
        {
            if (BeforeImports == null || BeforeImports.Length == 0)
            {
                return CUtil.EmptyStrings;
            }
            return BeforeImports.ToImmutableArray();
        }

        /// <summary>
        /// 
        /// </summary>
        public bool HasBeforeImport
        {
            get => BeforeImports != null && BeforeImports.Length > 0;
        }

        /// <summary>
        /// 控件后脚本采用模块方式
        /// </summary>
        [Obsolete]
        public bool AfterIsModule
        {
            get;
            set;
        }

        /// <summary>
        /// 控件后脚本引入项
        /// </summary>
        public string[] AfterImports
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool HasAfterImport
        {
            get => AfterImports != null && AfterImports.Length > 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IEnumerable<string> GetAfterImports()
        {
            if (AfterImports == null || AfterImports.Length == 0)
            {
                return CUtil.EmptyStrings;
            }
            return AfterImports.ToImmutableArray();
        }
    }
}