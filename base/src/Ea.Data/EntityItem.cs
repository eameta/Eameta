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
using System.Text;
using Ea.Data.Properties;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class EntityItem
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Entity Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetFullName()
        {
            return Parent == null ? Name : $"{Parent.Name}.{Name}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public bool IsIncludeField(string fieldName)
        {
            if (string.IsNullOrEmpty(fieldName)) return false;

            return IsIncludeFieldImpl(fieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        protected abstract bool IsIncludeFieldImpl(string fieldName);

        /// <summary>
        /// 
        /// </summary>
        public abstract ICollection<EntityField> Fields
        {
            get;
        }

        /// <summary>
        /// 是否与目标兼容
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public bool IsCompatible(EntityItem target)
        {
            ArgumentValidation.CheckNull(nameof(target), target);
            return InnerIsCompatible(target);
        }

        /// <summary>
        /// 是否与目标兼容
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        protected abstract bool InnerIsCompatible(EntityItem target);

        /// <summary>
        /// 
        /// </summary>
        public virtual void Validate()
        {
            if (string.IsNullOrEmpty(Name))
            {
                throw new EntityException(Formatter.String(Resources.Ex_Ea_Data_EntityItem_NameEmpty, GetType()));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityConfigurator"></param>
        internal virtual void Initialize(IRunningContext runningContext, EntityConfigurator entityConfigurator)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityConfigurator"></param>
        internal virtual void PostInitialize(IRunningContext runningContext, EntityConfigurator entityConfigurator)
        {
        }
    }
}
