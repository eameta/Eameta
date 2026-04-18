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

using System.Collections.Generic;
using Ea.Meta;

namespace Ea.Web.Data.Appearance.Bentitial
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBentityAppearanceItemCollection<T> : AbstractCombIdentifiedReorderableSecondaryMetaModelEnumerable<T> where T: ISecondaryMetaModel, ICombIdentified
    {
        private readonly IMetaModel ownerModel;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ownerModel"></param>
        protected AbstractBentityAppearanceItemCollection(IMetaModel ownerModel)
        {
            this.ownerModel = ownerModel;
        }

        /// <summary>
        /// 
        /// </summary>
        public IMetaModel OwnerModel
        {
            get { return ownerModel; }
        }

        /// <summary>
        /// 获取所有候选
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ICollection<T> GetAllCandidates(IRunningContext runningContext)
        {
            List<T> candidates = new List<T>();
            AddCandidates(runningContext, candidates);
            return candidates;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="candidates"></param>
        protected virtual void AddCandidates(IRunningContext runningContext, List<T> candidates)
        {
        }
    }
}
