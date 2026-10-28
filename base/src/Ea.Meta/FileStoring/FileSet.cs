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
using System.Runtime.InteropServices;
using Ea.Expressive;
using Ea.Meta;
using Ea.Properties;
using Ea.Xml;

namespace Ea.FileStoring
{
    /// <summary>
    /// 文件集
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("1f4c8a03-2d5e-4b71-9c46-7a0d2b8e5f31")] //038a4c1f5e2d714b9c467a0d2b8e5f31
    public sealed class FileSet : SecondaryMetaModel, IXmlIgnoreDynamic
    {
        private FileItemCollection items;
        private bool initialized;

        /// <summary>
        /// 
        /// </summary>
        public FileSet()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        public FileSet(IMetaModel parent)
        {
            SetParentMetaModel(parent);
        }

        /// <summary>
        /// 文件项集合
        /// </summary>
        public FileItemCollection Items
        {
            get { return items ??= new FileItemCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public string PropertyName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public IMetaModel Parent
        {
            set => SetParentMetaModel(value);
        }

        /// <summary>
        /// 是否为空
        /// </summary>
        [XmlIgnore]
        public bool IsEmpty
        {
            get => Items.Count == 0;
        }

        /// <summary>
        /// 
        /// </summary>
        bool IXmlIgnoreDynamic.IsXmlIgnore
        {
            get => IsEmpty;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Func<ExpressionResource> ParentExpressionResourceHandler
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => ParentExpressionResourceHandler?.Invoke() ?? ParentModel?.ExpressionResource;

        #region 初始化

        /// <summary>
        /// 确保已初始化
        /// </summary>
        /// <param name="runningContext"></param>
        public void EnsureInitialized(IRunningContext runningContext)
        {
            if (!initialized)
            {
                Initialize(runningContext);
            }
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="runningContext"></param>
        public void Initialize(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            Items.InternalInitialize(runningContext);
            initialized = true;
        }

        #endregion

        #region 获取文件内容

        /// <summary>
        /// 获取单个文件内容（有多个文件时仅获取第一个）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns>没有文件时返回空引用</returns>
        public FileContent GetContent(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (IsEmpty)
            {
                return null;
            }

            EnsureInitialized(runningContext);
            foreach (FileItem item in Items)
            {
                foreach (FileContent content in item.GetFiles(runningContext, expressionContext))
                {
                    if (content != null)
                    {
                        return content;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// 获取多个文件内容
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public IReadOnlyList<FileContent> GetContents(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            if (IsEmpty)
            {
                return Array.Empty<FileContent>();
            }

            EnsureInitialized(runningContext);
            List<FileContent> contents = new List<FileContent>();
            foreach (FileItem item in Items)
            {
                foreach (FileContent content in item.GetFiles(runningContext, expressionContext))
                {
                    if (content != null)
                    {
                        contents.Add(content);
                    }
                }
            }
            return contents;
        }

        #endregion

        #region 分析模型的依赖情况

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParseDependantImpl(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParseDependantImpl(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            (MetaModelDependentLevel, IMetaModel) breakable = default;
            foreach (FileItem item in Items)
            {
                (level, model) = ((ISecondaryMetaModel)item).ParseDependant(runningContext, targetModel);
                if (level == MetaModelDependentLevel.Strong)
                {
                    return (level, model);
                }
                else if (breakable != default && level == MetaModelDependentLevel.Breakable)
                {
                    breakable = (level, model);
                }
            }

            if (breakable != default)
            {
                return breakable;
            }

            return (MetaModelDependentLevel.None, this);
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(PropertyName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            if (IsEmpty)
            {
                return runningContext.Resource.GetString(UsualText.Empty);
            }
            return $"{Items.Count}个文件";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="handler"></param>
        public void Recurse(Action<FileItem> handler)
        {
            foreach (FileItem item in Items)
            {
                handler(item);
            }
        }

        /// <summary>
        /// 获取全部文件项
        /// </summary>
        /// <returns></returns>
        public List<FileItem> GetDescendants()
        {
            List<FileItem> descendants = new List<FileItem>();
            foreach (FileItem item in Items)
            {
                descendants.Add(item);
            }
            return descendants;
        }
    }
}
