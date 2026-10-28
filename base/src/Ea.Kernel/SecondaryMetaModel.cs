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

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class SecondaryMetaModel : MetaModel, ISecondaryMetaModel
    {
        private IMetaModel parentModel;
        private SecondaryMetaModelPathSegment pathSegment;

        /// <summary>
        /// 
        /// </summary>
        public SecondaryMetaModelPathSegment PathSegment
        {
            get { return pathSegment ??= CreatePathSegment(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected abstract SecondaryMetaModelPathSegment CreatePathSegment();

        /// <summary>
        /// 上级元模型（可能是主要元模型，也可能是二级元模型），
        /// 一般不需要重载本属性，直接调用设置上级元模型的方法即可。
        /// </summary>
        [XmlIgnore]
        public override IMetaModel ParentModel
        {
            get { return parentModel; }
        }

        /// <summary>
        /// 设置上级元模型
        /// </summary>
        /// <param name="value"></param>
        public void SetParentMetaModel(IMetaModel value)
        {
            parentModel = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICollection<SecondaryMetaModelPathSegment> GetSecondaryPath()
        {
            List<SecondaryMetaModelPathSegment> segments = new List<SecondaryMetaModelPathSegment>();
            AppendSecondaryPathSegment(segments);
            return segments.AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="segments"></param>
        private void AppendSecondaryPathSegment(ICollection<SecondaryMetaModelPathSegment> segments)
        {
            if (ParentModel != null)
            {
                if (ParentModel != PrimaryModel)
                {
                    ((SecondaryMetaModel) ParentModel).AppendSecondaryPathSegment(segments);
                }
            }
            segments.Add(PathSegment);
        }

        /// <summary>
        /// 模型是否处于设计中
        /// </summary>
        public override bool IsDesigning
        {
            get { return ParentModel != null ? ParentModel.IsDesigning : base.IsDesigning; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public override IMetaModel ToDesigning(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            IPrimaryMetaModel designing = (IPrimaryMetaModel) PrimaryModel.ToDesigning(runningContext);
            ISecondaryMetaModel target;
            if (MetaModelManager.TryGetSecondaryMetaModel(runningContext, designing, GetSecondaryPath(), out target))
            {
                return target;
            }
            throw new MetaException(string.Format("Not found secondary meta model by path({0}).", MetaUtil.BuildPath(this)));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        public override void ClearDesigning(IRunningContext runningContext)
        {
            PrimaryModel.ClearDesigning(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        public override ExpressionResource ExpressionResource => ParentModel?.ExpressionResource;

        #region 分析模型的依赖情况

        /// <summary>
        /// 分析模型的依赖情况
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        (MetaModelDependentLevel Level, IMetaModel Model) ISecondaryMetaModel.ParseDependant(IRunningContext runningContext, IMetaModel targetModel)
        {
            ArgumentNullException.ThrowIfNull(runningContext, nameof(runningContext));
            ArgumentNullException.ThrowIfNull(targetModel, nameof(targetModel));
            return ParseDependantImpl(runningContext, targetModel);
        }

        /// <summary>
        /// 分析模型的依赖情况
        /// <para>
        /// 返回依赖程度，以及实际持有该依赖的模型：默认是当前模型本身，也可能是当前模型的下级模型。
        /// </para>
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected virtual (MetaModelDependentLevel Level, IMetaModel Model) ParseDependantImpl(IRunningContext runningContext, IMetaModel targetModel)
        {
            return (MetaModelDependentLevel.None, this);
        }

        #endregion
    }
}