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
using Ea.Web.Resource;

namespace Ea.Web.Script
{
    /// <summary>
    /// 脚本资源描述
    /// </summary>
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public sealed class ScriptResourceAttribute : WebResourceAttribute
    {
        private const string CONTENT_TYPE = "text/javascript";

        /// <summary>
        /// 模块脚本资源描述
        /// </summary>
        /// <param name="resourceName"></param>
        public ScriptResourceAttribute(string resourceName)
            : base(resourceName, CONTENT_TYPE, typeof(ScriptResourceReader), false)
        {
             Type = ScriptType.NecessaryNormal;
        }

        /// <summary>
        /// 全局脚本资源描述
        /// </summary>
        /// <param name="resourceName"></param>
        /// <param name="important"></param>
        public ScriptResourceAttribute(string resourceName, bool important)
            : base(resourceName, CONTENT_TYPE, typeof(ScriptResourceReader), false)
        {
            Type = important ? ScriptType.NecessaryImportant : ScriptType.NecessaryNormal;
        }

        /// <summary>
        /// 全局脚本资源描述
        /// </summary>
        /// <param name="resourceName"></param>
        /// <param name="scriptType"></param>
        public ScriptResourceAttribute(string resourceName, ScriptType scriptType)
            : base(resourceName, CONTENT_TYPE, typeof(ScriptResourceReader), false)
        {
            Type = scriptType;
        }

        /// <summary>
        /// 模块动态脚本资源描述
        /// </summary>
        /// <param name="readerType"></param>
        public ScriptResourceAttribute(Type readerType)
            : base(readerType.FullName, CONTENT_TYPE, readerType, true)
        {
             Type = ScriptType.NecessaryNormal;
        }

        /// <summary>
        /// 脚本类型
        /// </summary>
        public ScriptType Type
        {
            get;
        }

        /// <summary>
        /// 依赖脚本
        /// </summary>
        public string[] Requires
        {
            get;
            set;
        }

        /// <summary>
        /// 依赖脚本资源的类型集合（直接以类名为资源名称）
        /// </summary>
        public Type[] RequireTypes
        {
            get;
            set;
        }

        /// <summary>
        /// 子脚本名称集合
        /// </summary>
        public string[] Children
        {
            get;
            set;
        }
    }
}