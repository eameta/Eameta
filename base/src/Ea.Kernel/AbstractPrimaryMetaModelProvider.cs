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
using System.Collections;
using System.Collections.Generic;
using Ea.Meta;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractPrimaryMetaModelProvider<T> : AbstractPrimaryMetaModelProvider, IPrimaryMetaModelProvider where T : IPrimaryMetaModel
    {
        private readonly string rootPath;
        private readonly bool excludeSelf;
        private readonly MetaSearchDepth metaSearchDepth;
        private readonly int pathSegmentCount;
        private readonly Type rootType;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="rootPath"></param>
        /// <param name="excludeSelf"></param>
        /// <param name="metaSearchDepth"></param>
        /// <param name="pathSegmentCount"></param>
        protected AbstractPrimaryMetaModelProvider(string rootPath, bool excludeSelf, MetaSearchDepth metaSearchDepth, int pathSegmentCount)
        {
            this.rootPath = rootPath;
            this.excludeSelf = excludeSelf;
            this.metaSearchDepth = metaSearchDepth;
            this.pathSegmentCount = pathSegmentCount;
            rootType = typeof (T);
        }

        /// <summary>
        /// 路径
        /// </summary>
        public string RootPath
        {
            get { return rootPath; }
        }

        /// <summary>
        /// 
        /// </summary>
        public bool ExcludeSelf
        {
            get { return excludeSelf; }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual bool IsSingleton
        {
            get => false;
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaSearchDepth MetaSearchDepth
        {
            get { return metaSearchDepth; }
        }

        /// <summary>
        /// 模型的路径片段数量，为0表示不限定
        /// </summary>
        public int PathSegmentCount
        {
            get { return pathSegmentCount; }
        }

        /// <summary>
        /// 模型类型
        /// </summary>
        public Type RootType
        {
            get { return rootType; }
        }

        /// <summary>
        /// 模型依赖的服务类型
        /// </summary>
        public abstract Type ServiceType { get; }

        #region 获取全部模型

        /// <summary>
        /// 获取全部模型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        IEnumerable IPrimaryMetaModelProvider.GetModels(IRunningContext runningContext)
        {
            return ((IPrimaryMetaModelService)runningContext.Kernel.Services.EnsureGet(runningContext, ServiceType)).GetModels(runningContext);
        }

        #endregion

        #region 尝试获取指定路径的主要元模型

        /// <summary>
        /// 尝试获取指定路径的主要元模型
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="path"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        bool IPrimaryMetaModelProvider.TryGet(IRunningContext runningContext, string path, out IPrimaryMetaModel model)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(path), path);
            return ((IPrimaryMetaModelService)runningContext.Kernel.Services.EnsureGet(runningContext, ServiceType)).TryGet(runningContext, path, out model);
        }

        #endregion

        #region 获取级联模型（级联模型应执行级联删除）

        /// <summary>
        /// 获取级联模型（级联模型应执行级联删除）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        IMetaModel[] IPrimaryMetaModelProvider.GetCascadingModels(IRunningContext runningContext, IPrimaryMetaModel model)
        {
            return GetCascadingModels(runningContext, (T) model);
        }

        /// <summary>
        /// 获取级联模型（级联模型应执行级联删除）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        protected virtual IMetaModel[] GetCascadingModels(IRunningContext runningContext, T model)
        {
            return new IMetaModel[0];
        }

        #endregion

        #region 克隆

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        IPrimaryMetaModel IPrimaryMetaModelProvider.Clone(IRunningContext runningContext, IPrimaryMetaModel model)
        {
            IPrimaryMetaModelClone cloneInterface = model as IPrimaryMetaModelClone;
            if (cloneInterface != null)
            {
                return cloneInterface.Clone(runningContext);
            }

            IPrimaryMetaModel clone = XmlUtil.Clone(runningContext.Kernel, model);
            clone.Initialize(runningContext);
            return clone;
        }

        #endregion
    }

    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractPrimaryMetaModelProvider
    {
        private readonly List<Type> implementTypes = new List<Type>();

        /// <summary>
        /// 模型的实现类型集合
        /// </summary>
        public ICollection<Type> ImplementTypes
        {
            get { return implementTypes.AsReadOnly(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        internal void RegisterImplementType(Type type)
        {
            implementTypes.Add(type);
        }
    }
}
