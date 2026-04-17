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
using Ea.Meta;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    [Service(typeof(ICustomFunService))]
    internal sealed class CustomFunService : AbstractPrimaryMetaModelService, ICustomFunService
    {
        private Dictionary<Comb, CustomFun> idMap;
        private Dictionary<string, CustomFun> aliasMap;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public CustomFun Get(Comb id)
        {
            ArgumentValidation.CheckEmpty(nameof(id), id);
            return idMap[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="alias"></param>
        /// <returns></returns>
        public CustomFun Get(string alias)
        {
            ArgumentValidation.CheckEmpty(nameof(alias), alias);
            return aliasMap[alias];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<CustomFun> GetAll()
        {
            return idMap.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override IEnumerable GetModels(IRunningContext runningContext)
        {
            return idMap.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        internal ClassEmitCache ClassEmitCache
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string OnStartWithResult(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            idMap = new Dictionary<Comb, CustomFun>();
            aliasMap = new Dictionary<string, CustomFun>();

            foreach (MetaItem metaItem in MetaUtil.GetAllEvery(runningContext, CustomFun.META_PATH_ROOT, MetaSearchDepth.Children, true, false))
            {
                CustomFun customFun = metaItem.Deserialize<CustomFun>(kernel);
                idMap.Add(customFun.Id, customFun);
                if (!string.IsNullOrEmpty(customFun.Alias))
                {
                    aliasMap.Add(customFun.Alias, customFun);
                }
            }

            // 编译

            // 生成代码
            StringBuilder codeBuilder = new StringBuilder();
            CodedFun.AppendBeforeFuns(codeBuilder);
            foreach (CustomFun customFun in idMap.Values)
            {
                if (customFun is CodedFun codedFun)
                {
                    codedFun.AppendFunctionStatment(codeBuilder);
                }
            }
            CodedFun.AppendAfterFuns(codeBuilder);

            //kernel.Addin.EnsureCacheDirectory

            Assembly assembly = Assembly.Load(CodedFun.CompileCode(codeBuilder.ToString()));
            if (assembly == null)
            {
                return "编译代码发生错误";
            }
            Type dynamicType = assembly.GetType(CodedFun.TYPE_NAME);
            if (dynamicType == null)
            {
                return "在动态编译的程序集中找不到指定类型。";
            }
            ClassEmitCache = new ClassEmitCache(dynamicType);

            string errMsg = null;
            foreach (CustomFun customFun in idMap.Values)
            {
                try
                {
                    ((IPrimaryMetaModel)customFun).Initialize(runningContext);
                }
                catch (Exception ex)
                {
                    errMsg = $"初始化自定义函数{customFun.Alias}({customFun.Id})时发生异常：{ex.Message}";
                }
            }

            return errMsg;
        }
    }
}
