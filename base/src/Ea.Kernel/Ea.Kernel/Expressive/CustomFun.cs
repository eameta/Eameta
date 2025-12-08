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
