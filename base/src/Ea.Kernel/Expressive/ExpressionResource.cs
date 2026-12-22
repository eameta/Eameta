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
using System.Text;
using Ea.Data;
using Ea.Properties;

namespace Ea.Expressive
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ExpressionResource
    {
        private QueriableSourceResourceCollection queriables;
        private VariableSourceResourceCollection variables;
        private ParameterResourceCollection parameters;
        private ExpressionResourceProviderCollection providers;
        private bool initialized = true;

        /// <summary>
        /// 
        /// </summary>
        internal ExpressionResource()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        public ExpressionResource(ExpressionResource parent)
        {
            Parent = parent;
        }

        /// <summary>
        /// 表达式资源，采用映射方式
        /// </summary>
        /// <param name="original"></param>
        /// <param name="mapping"></param>
        public ExpressionResource(ExpressionResource original, DataResourceMapping mapping)
        {
            Parent = original;
            Mapping = mapping;
        }

        /// <summary>
        /// 上级数据资源（也可以是映射前数据资源）
        /// </summary>
        public ExpressionResource Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        internal bool Initialized
        {
            get { return initialized; }
        }

        /// <summary>
        /// 是否正在反序列化，正在反序列化时暂不检查初始化
        /// </summary>
        internal bool IsDeserializing
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public void ToReadOnly()
        {
            ReadOnly = true;
        }

        /// <summary>
        /// 只读
        /// </summary>
        public bool ReadOnly
        {
            get;
            private set;
        }

        /// <summary>
        /// 查询量集合（声明某些变量是否为查询量）
        /// </summary>
        public QueriableSourceResourceCollection Queriables
        {
            get { return queriables ??= new QueriableSourceResourceCollection(this); }
        }

        /// <summary>
        /// 变量来源（可能是变量、也可能是查询量）
        /// </summary>
        public VariableSourceResourceCollection Variables
        {
            get { return variables ??= new VariableSourceResourceCollection(this); }
        }

        /// <summary>
        /// 表达式参数资源集合
        /// </summary>
        public ParameterResourceCollection Parameters
        {
            get { return parameters ??= new ParameterResourceCollection(this); }
        }

        /// <summary>
        /// 提供器集合
        /// </summary>
        public ExpressionResourceProviderCollection Providers
        {
            get
            {
                CheckInitialization();
                return providers ??= new ExpressionResourceProviderCollection(this);
            }
        }

        /// <summary>
        /// 获取可用别名（别名允许重复，后声明的数据源优先；无别名或已被更高优先级的数据源占用时返回null）
        /// </summary>
        /// <param name="dir"></param>
        /// <returns></returns>
        public string GetAvailableAlias(DataItemResource dir)
        {
            ArgumentValidation.CheckNull(nameof(dir), dir);
            if (!dir.HasAlias)
            {
                return null;
            }

            // 别名（包括空别名）允许重复，按变量源枚举优先级判断归属（后声明的数据源优先）。
            // 先找第一个声明了相同别名的数据项：它是 dir 时别名可用，否则已被更高优先级者占用。
            foreach (DataItemResource item in Variables)
            {
                if (item.Alias == dir.Alias)
                {
                    return item.GlobalName == dir.GlobalName ? dir.Alias : null;
                }
            }

            // 空别名可能被其他数据源占用，无法确定归属时不使用，避免错误清空数据源前缀。
            if (string.IsNullOrEmpty(dir.Alias))
            {
                return null;
            }

            // 非空别名：兼容查询量、动态变量源等不在变量源枚举器中的情况。
            if (Variables.TryGet(dir.Alias, out DataItemResource existed))
            {
                return existed.GlobalName == dir.GlobalName ? dir.Alias : null;
            }

            return dir.Alias;
        }

        /// <summary>
        /// 
        /// </summary>
        public DataResourceMapping Mapping
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefixOrAlias"></param>
        /// <returns></returns>
        public string EnsureGetSourcePrefix(string sourcePrefixOrAlias)
        {
            if (DataItemResource.IsGlobalNameInternal(sourcePrefixOrAlias))
            {
                return sourcePrefixOrAlias;
            }

            // 尝试找到别名对应的全名
            if(Variables.TryGet(sourcePrefixOrAlias, out DataItemResource dir))
            {
                return dir.GlobalName;
            }

            return sourcePrefixOrAlias;
        }

        /// <summary>
        /// 查找指定数据源前缀的数据项资源（通过别名和数据源前缀查找）
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <returns></returns>
        public DataItemResource GetBySourcePrefix(string sourcePrefix)
        {
            return Variables.Get(sourcePrefix);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefixOrAlias"></param>
        public void RemoveVariable(string sourcePrefixOrAlias)
        {
            DataItemResource dataItemResource;
            if (Variables.TryGet(sourcePrefixOrAlias, out dataItemResource))
            {
                Queriables.Remove(dataItemResource.GlobalName);
            }
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        private void CheckInitialization()
        {
            if (IsDeserializing || Initialized)
            {
                return;
            }
            throw new ExpressiveException(Resources.Ex_Ea_Expressive_ExpressionResource_MustBeInitialized);
        }

        /// <summary>
        /// 表达式初始化
        /// </summary>
        /// <param name="runningContext"></param>
        public ExpressionResource Initialize(IRunningContext runningContext)
        {
            if (providers != null)
            {
                foreach (IExpressionResourceProvider provider in providers)
                {
                    provider.Initialize(runningContext);
                }
            }
            initialized = true;
            Parent?.Initialize(runningContext);
            return this;
        }

        #endregion

        /// <summary>
        /// 将来源数据源的表达式映射为目标数据源的表达式
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public Expression ToAlias(Expression expression)
        {
            VariableExpression variable = expression as VariableExpression;
            if (variable != null)
            {
                VariableName variableName = variable.VariableName;
                DataItemResource dataItemResource;
                if (Variables.TryGet(variableName.SourcePrefix, out dataItemResource))
                {
                    if (GetAvailableAlias(dataItemResource) != null)
                    {
                        return new VariableExpression(variableName.ChangeSourcePrefix(dataItemResource.Alias));
                    }
                }
            }
            return expression;
        }

        #region 数据检视

        /// <summary>
        /// 
        /// </summary>
        public string Inspect()
        {
            IndentStringWriter writer = new IndentStringWriter(new StringBuilder(), "    ");
            Inspect(null, writer);
            return writer.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public string Inspect(IRunningContext runningContext)
        {
            IndentStringWriter writer = new IndentStringWriter(new StringBuilder(), "    ");
            Inspect(runningContext, writer);
            return writer.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        private void Inspect(IRunningContext runningContext, IndentStringWriter writer)
        {
            writer.WriteLine("# ExpressionResource");
            writer.Indent();
            try
            {
                // 查询量
                foreach (DataItemResource dir in Queriables)
                {
                    writer.Write("查询量 ");
                    dir.Inspect(runningContext, writer);
                }

                // 变量
                foreach (DataItemResource dir in Variables)
                {
                    writer.Write("变量 ");
                    dir.Inspect(runningContext, writer);
                }

                // 参数
                foreach (IParameter parameter in Parameters)
                {
                    if (runningContext == null)
                    {
                        writer.WriteLine("参数 @{0} [{1}]", parameter.Name, parameter.Type.Name);
                    }
                    else
                    {
                        writer.WriteLine("参数 @{0} [{1}] {2}", parameter.Name, parameter.Type.Name, parameter.GetDisplayName(runningContext));
                    }
                }
            }
            finally
            {
                writer.Unindent();
            }
        }

        #endregion

        /// <summary>
        /// 创建带基本参数提供器的表达式资源（包括动态资源）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static ExpressionResource Create(IRunningContext runningContext)
        {
            Kernel kernel = runningContext.Kernel;
            // 内核发生致命异常时不加载动态数据，尽量让系统保持可访问状态
            bool includeDynamic = kernel.Status != KernelStatus.Fatal;
            return Create(runningContext, includeDynamic);
        }

        /// <summary>
        /// 创建带基本参数提供器的表达式资源
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="includeDynamic"></param>
        /// <returns></returns>
        public static ExpressionResource Create(IRunningContext runningContext, bool includeDynamic)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ExpressionResource expressionResource = new ExpressionResource();
            foreach (IExpressionResourceProvider provider in ExpressionResourceAndContextProviderFactory.GetInstance(runningContext.Kernel).CreateResources(runningContext, includeDynamic))
            {
                expressionResource.Providers.Add(provider);
            }
            return expressionResource;
        }
    }
}