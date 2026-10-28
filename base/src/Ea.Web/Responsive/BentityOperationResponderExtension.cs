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
using Ea.Data;
using Ea.Data.Operational;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Web.Responsive
{
    /// <summary>
    /// 
    /// </summary>
    [OperationResponderExtension(typeof(BentityOperation))]
    [MetaModelRequires(typeof (Bentity), typeof (BentityOperation))]
    public abstract class BentityOperationResponderExtension : OperationResponderExtension, IBentityOperationResponderExtension
    {
        private Bentity bentity;

        /// <summary>
        /// 
        /// </summary>
        protected BentityOperationResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="moldType"></param>
        /// <param name="entity"></param>
        /// <param name="operation"></param>
        /// <param name="responderId"></param>
        protected BentityOperationResponderExtension(Kernel kernel, Type moldType, Entity entity, BentityOperation operation, Comb responderId)
            : base(kernel, moldType, operation, responderId)
        {
            EntityName = entity.Name;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual string EntityName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity Bentity
        {
            get { return bentity; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public BentityOperation BentityOperation
        {
            get { return (BentityOperation)Operation; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            bentity = GetBentity(runningContext);
            base.Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected virtual Bentity GetBentity(IRunningContext runningContext)
        {
            return runningContext.Service<IBentityService>().Get(EntityName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="models"></param>
        protected override void InnerRegisterMetaModel(IRunningContext runningContext, ICollection<IMetaModel> models)
        {
            base.InnerRegisterMetaModel(runningContext, models);

            models.Add(Bentity);
            models.Add(Operation);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetModel"></param>
        /// <returns></returns>
        protected override (MetaModelDependentLevel Level, IMetaModel Model) ParsePrimaryDependantLevel(IRunningContext runningContext, IMetaModel targetModel)
        {
            (MetaModelDependentLevel level, IMetaModel model) = base.ParsePrimaryDependantLevel(runningContext, targetModel);
            if (level == MetaModelDependentLevel.Strong)
            {
                return (level, model);
            }

            if(MetaUtil.IsSameKey(targetModel, Bentity) || MetaUtil.IsSameKey(targetModel, Operation))
            {
                return (MetaModelDependentLevel.Strong, this);
            }
            return (MaxDependentLevel(level, MetaUtil.IsSameKey(targetModel, Module) ? MetaModelDependentLevel.Breakable : MetaModelDependentLevel.None), this);
        }
    }
}