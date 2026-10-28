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

using Ea.Data;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Deployment
{
    /// <summary>
    /// 应用包规格初始数据表
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("42289403-6e13-49f1-9b44-88743d97d6c2")] //03942842136ef1499b4488743d97d6c2
    public sealed class ApplicationSpInitialDataTable: SecondaryMetaModel
    {
        HashSet<string> excludeBfieldNameHashSet;
        List<EntityField> entityFields;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        internal ApplicationSpInitialDataTableCollection Container
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override IMetaModel ParentModel => Container.Parent;

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Bentity Bentity
        {
            get;
            private set;
        }

        /// <summary>
        /// 排除字段名
        /// </summary>
        public string[] ExcludeBfieldNames
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfieldName"></param>
        /// <returns></returns>
        internal bool ContainsExcludeBfield(string bfieldName)
        {
            return excludeBfieldNameHashSet.Contains(bfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public List<Edata> GetAll(IRunningContext runningContext)
        {
            List<Edata> list = runningContext.Actuator<IDao>()
                .CreateCriteria(Bentity.EntityName)
                .List();
            if (entityFields == null || entityFields.Count == 0)
            {
                return list;
            }

            foreach(Edata data in list)
            {
                foreach(EntityField entityField in entityFields)
                {
                    data[entityField.Index] = entityField.InitialObjectValue;
                }
            }
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            Bentity = runningContext.Service<IBentityService>().Get(EntityName);

            excludeBfieldNameHashSet = new HashSet<string>();
            entityFields = new List<EntityField>();
            if (ExcludeBfieldNames != null)
            {
                foreach (string excludeBfieldName in ExcludeBfieldNames)
                {
                    excludeBfieldNameHashSet.Add(excludeBfieldName);
                    Bfield bfield = Bentity.Get(excludeBfieldName);
                    entityFields.AddRange(bfield.EntityFields);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(Container.PropertyName, EntityName);
        }
    }
}
