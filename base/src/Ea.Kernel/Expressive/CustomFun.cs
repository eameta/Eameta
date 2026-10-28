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
    /// 自定义函数
    /// </summary>
    [GuidAttribute("6722a303-b377-4794-b2d7-31ae9957d94e")] //03a3226777b39447b2d731ae9957d94e
    public abstract class CustomFun : PrimaryMetaModelWithCombIdentified
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = @$"Expressive\{nameof(CustomFun)}";

        private CustomFunArgCollection args;
        private string functionName;

        /// <summary>
        /// 别名
        /// </summary>
        public string Alias
        {
            get;
            set;
        }

        /// <summary>
        /// 返回值
        /// </summary>
        public Type ReturnType
        {
            get;
            set;
        }

        /// <summary>
        /// 参数集合
        /// </summary>
        public CustomFunArgCollection Args
        {
            get { return args ??= new CustomFunArgCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        internal string FunctionName
        {
            get => functionName ??= $"F{Id}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public abstract bool IsEmpty();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public abstract object Invoke(IRunningContext runningContext, object[] args);

        #region 试运行

        /// <summary>
        /// 试运行
        /// </summary>
        /// <param name="runningContext"></param>
        public virtual void DryRun(IRunningContext runningContext)
        {
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, Id.ToString());
        }
    }
}
