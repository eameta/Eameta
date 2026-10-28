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
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.FileStoring
{
    /// <summary>
    /// 文件项基类
    /// </summary>
    public abstract class FileItem : SecondaryMetaModelWithCombIdentified
    {
        private FileSet parent;
        private bool initialized;

        /// <summary>
        /// 所属文件集
        /// </summary>
        [XmlIgnore]
        public FileSet Parent
        {
            get { return parent; }
            internal set
            {
                parent = value;
                SetParentMetaModel(value);
            }
        }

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
            InitializeSelf(runningContext);
            initialized = true;
        }

        /// <summary>
        /// 初始化自身
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void InitializeSelf(IRunningContext runningContext)
        {
        }

        #endregion

        /// <summary>
        /// 获取文件内容
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        public IReadOnlyList<FileContent> GetFiles(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            EnsureInitialized(runningContext);
            return GetFilesImpl(runningContext, expressionContext) ?? Array.Empty<FileContent>();
        }

        /// <summary>
        /// 获取文件内容（由下级实现）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <returns></returns>
        protected abstract IReadOnlyList<FileContent> GetFilesImpl(IRunningContext runningContext, ExpressionContext expressionContext);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(FileSet.Items), Plain.Serialize(Id));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return ModelComment ?? base.InnerGetDesigningDisplayName(runningContext);
        }
    }
}
