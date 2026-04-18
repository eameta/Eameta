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