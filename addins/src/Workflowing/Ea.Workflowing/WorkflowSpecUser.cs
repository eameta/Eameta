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

using Ea.Authorization;
using Ea.Data;
using Ea.Data.Expressive;
using Ea.Data.Operational;
using Ea.Expressive;
using Ea.Json;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("2a989603-eebc-4bea-b4be-74ef546571ba")] //0396982abceeea4bb4be74ef546571ba
    public sealed class WorkflowSpecUser: SecondaryMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public WorkflowSpec Parent
        {
            get => (WorkflowSpec)ParentModel;
        }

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
        /// 停用
        /// </summary>
        [XmlIgnoreValue(false)]
        public bool Disabled
        {
            get;
            set;
        }

        /// <summary>
        /// 补充查询字段（支持字典、引用树和引用表）
        /// </summary>
        [XmlIgnoreValue("")]
        public string QueryBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public AbstractNativeBfield QueryBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="queryBfieldValue"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public List<Edata> Inquire(IRunningContext runningContext, string queryBfieldValue, string keyword)
        {
            ICriteria critiera = runningContext.Actuator<IDao>().CreateCriteria(EntityName);

            if (!string.IsNullOrEmpty(queryBfieldValue))
            {
                if (QueryBfield is IntIdBfield intIdBfield)
                {
                    critiera.Add(intIdBfield.EntityField.BuildEq(Plain.DeserializeInt32(queryBfieldValue)));
                }
                else if (QueryBfield is AbstractSiciteBfield siciteBfield)
                {
                    Comb idValue = Plain.DeserializeComb(queryBfieldValue);
                    if (siciteBfield.IsTree())
                    {
                        // 树形数据
                        critiera.Add(siciteBfield.EntitySicite.BuildTreeInclude(runningContext, null, null, idValue));
                    }
                    else
                    {
                        critiera.Add(siciteBfield.EntitySicite.LocalIdField.BuildEq(idValue));
                    }
                }
            }

            if (!string.IsNullOrEmpty(keyword) && Bentity.Entity.HasTokenField)
            {
                critiera.Add(new LikeExpression(Bentity.Entity.TokenFieldName, LikeMatchMode.Any, keyword));
            }

            return critiera.List();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        internal JsonObject GetJson(IRunningContext runningContext)
        {
            JsonObject json = new JsonObject()
                .AddValue(nameof(EntityName), EntityName)
                .AddValue(nameof(Entity.Sn), Bentity.Entity.Sn)
                .AddValue(nameof(Bentity.DisplayName), Bentity.DisplayName.Get(runningContext));
            if (QueryBfield != null)
            {
                JsonObject queryOptions = new JsonObject();
                json.Add(nameof(QueryBfield), queryOptions
                        .AddValue(nameof(Bfield.Name), QueryBfield.Name)
                        .AddValue(nameof(Bfield.DisplayName), QueryBfield.DisplayName.Get(runningContext))
                        .AddValue(nameof(Type), QueryBfield.GetType().Name));
                JsonArray items = new JsonArray();
                if (QueryBfield is IntCiteBfield intCiteBfield)
                {
                    // 字典
                    foreach(Edata data in intCiteBfield.GetAll(runningContext))
                    {
                        items.Add(new IntIdToken(data.IntId, data.GetToken(runningContext.Kernel)).ToJson());
                    }
                }
                else if (QueryBfield is AbstractSiciteBfield siciteBfield)
                {
                    // 引用单表
                    QueryOperation queryOperation = BentityOperation.NullSafeGetDefault<QueryOperation>(runningContext, siciteBfield.TargetBentity.EntityName);
                    if (queryOperation != null)
                    {
                        if (queryOperation.Bentity.Entity.IsTree())
                        {
                            EdataForest forest = new EdataForest(queryOperation.Bentity.Entity, siciteBfield.GetAll(runningContext, queryOperation));
                            foreach (IdToken idToken in IdToken.ToIdTokens(runningContext, forest))
                            {
                                items.Add(idToken.ToJson());
                            }
                        }
                        else
                        {
                            foreach (Edata data in siciteBfield.GetAll(runningContext, queryOperation))
                            {
                                items.Add(new IdToken(data.Id, data.GetToken(runningContext.Kernel)).ToJson());
                            }
                        }
                    }
                }
                queryOptions.Add("Items", items);
            }
            return json;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            Bentity = runningContext.Service<IBentityService>().Get(EntityName);
            if (!string.IsNullOrEmpty(QueryBfieldName))
            {
                QueryBfield = Bentity.Fields.Get<AbstractNativeBfield>(QueryBfieldName);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return Bentity?.DisplayName.Get(runningContext) ?? EntityName;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(WorkflowSpec.Users), EntityName);
        }
    }
}
