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

using Ea.Data.Primitive;
using Ea.Expressive;
using System.Collections.Generic;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class EntityIdCite : EntityCite
    {
        /// <summary>
        /// 
        /// </summary>
        public string LocalIdFieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public EntityField LocalIdField
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        internal bool HasSameTarget(EntityIdCite other)
        {
            Debug.Assert(other != null);
            return HasSameTargetImpl(other);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        protected abstract bool HasSameTargetImpl(EntityIdCite other);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="tagName"></param>
        /// <returns></returns>
        public bool HasIntersection(IRunningContext runningContext, string tagName)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckEmpty(nameof(tagName), tagName);
            return HasIntersectionImpl(runningContext.Service<IEntityService>().Configurator, tagName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityConfigurator"></param>
        /// <param name="tagName"></param>
        /// <returns></returns>
        protected abstract bool HasIntersectionImpl(EntityConfigurator entityConfigurator, string tagName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        internal DataKey InternalGetDataKey(Edata data)
        {
#if DEBUG
            Debug.AssertIsNotNull(data);
            Debug.Assert(data.EntityName == Parent.Name);
#endif
            return new DataKey(GetTargetEntitySn(data), data.GetComb(LocalIdField));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        protected abstract int GetTargetEntitySn(Edata data);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityConfigurator"></param>
        internal override void Initialize(IRunningContext runningContext, EntityConfigurator entityConfigurator)
        {
            base.Initialize(runningContext, entityConfigurator);
            LocalIdField = Parent.Fields[LocalIdFieldName];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public abstract Expression BuildEq(string sourcePrefix, string joinPrefix, DataKey dataKey);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public abstract Expression BuildNe(string sourcePrefix, string joinPrefix, DataKey dataKey);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="citeName"></param>
        /// <returns></returns>
        public static EntityField CreateIdField(string citeName)
        {
            return EntityField.Create(citeName + "Id", CombType.Default);
        }
    }
}