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
using Ea.Globalization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 简单变量（即数据表）提供器
    /// </summary>
    public class VariableExpressionResourceProvider: AbstractExpressionResourceProvider
    {
        VariableSourceResourceProvider variableSourceResourceProvider;
        EmptyParameterResourceProvider parameters;
        string displayName;

        /// <summary>
        /// 
        /// </summary>
        public VariableExpressionResourceProvider()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ownerId"></param>
        /// <param name="key"></param>
        /// <param name="bentity"></param>
        public VariableExpressionResourceProvider(Comb ownerId, string key, Bentity bentity)
            : this(ownerId, key, bentity.EntityName, null, bentity.ToSpecs())
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ownerId"></param>
        /// <param name="key"></param>
        /// <param name="bentity"></param>
        /// <param name="alias"></param>
        public VariableExpressionResourceProvider(Comb ownerId, string key, Bentity bentity, string alias)
            : this(ownerId, key, bentity.EntityName, alias, bentity.ToSpecs())
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ownerId"></param>
        /// <param name="key"></param>
        /// <param name="entity"></param>
        public VariableExpressionResourceProvider(Comb ownerId, string key, Entity entity) :
            this(ownerId, key, entity.Name, null, new object[] { entity })
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ownerId"></param>
        /// <param name="key"></param>
        /// <param name="entity"></param>
        public VariableExpressionResourceProvider(Comb ownerId, string key, Entity entity, string alias) :
            this(ownerId, key, entity.Name, alias, new object[] { entity })
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataItemResource"></param>
        /// <param name="displayName"></param>
        public VariableExpressionResourceProvider(DataItemResource dataItemResource, string displayName)
        {
            OwnerId = dataItemResource.OwnerId;
            Key = dataItemResource.ItemKey;
            Entity entity = dataItemResource.GetSpec<Entity>();
            EntityName = entity.Name;
            Alias = dataItemResource.Alias;
            DisplayName = displayName;

            VariableSourceGlobalName = dataItemResource.GlobalName;
            variableSourceResourceProvider = new VariableSourceResourceProvider(dataItemResource, displayName);
            parameters = new EmptyParameterResourceProvider();
            SetInitialized();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ownerId"></param>
        /// <param name="key"></param>
        /// <param name="entityName"></param>
        /// <param name="specs"></param>
        /// <param name="alias"></param>
        private VariableExpressionResourceProvider(Comb ownerId, string key, string entityName, string alias, object[] specs)
        {
            OwnerId = ownerId;
            Key = key;
            EntityName = entityName;
            Alias = alias;

            DataItemResource dataItemResource = DataItemResource.Create<Edata>(false, OwnerId, Key, alias).AddSpecs(specs);
            VariableSourceGlobalName = dataItemResource.GlobalName;
            variableSourceResourceProvider = new VariableSourceResourceProvider(dataItemResource, null);
            parameters = new EmptyParameterResourceProvider();
            SetInitialized();
        }

        /// <summary>
        /// 
        /// </summary>
        public Comb OwnerId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Key
        {
            get;
            set;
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
        public string Alias
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DisplayName
        {
            get => displayName;
            set
            {
                displayName = value;
                if (variableSourceResourceProvider != null)
                {
                    variableSourceResourceProvider.DataItemResource.AddDisplayName(new PlainMultilingualText(value));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public string VariableSourceGlobalName
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        public override IVariableSourceResourceProvider VariableSources => variableSourceResourceProvider;

        /// <summary>
        /// 
        /// </summary>
        public override IParameterResourceProvider Parameters => parameters;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InnerInitialize(IRunningContext runningContext)
        {
            base.InnerInitialize(runningContext);

            Bentity bentity = runningContext.Service<IBentityService>().Get(EntityName);
            variableSourceResourceProvider = new VariableSourceResourceProvider(DataItemResource.Create<Edata>(false, OwnerId, Key, Alias).AddSpecs(bentity.ToSpecs()), DisplayName);
            parameters = new EmptyParameterResourceProvider();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="arguments"></param>
        protected override void AppendArguments(Kernel kernel, List<string> arguments)
        {
            base.AppendArguments(kernel, arguments);
            arguments.Add(OwnerId.ToString());
            arguments.Add(Key);
            arguments.Add(Alias);
            arguments.Add(EntityName);
            arguments.Add(DisplayName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="arguments"></param>
        protected override void PostDeserialize(Kernel kernel, string[] arguments)
        {
            base.PostDeserialize(kernel, arguments);
            OwnerId = Plain.DeserializeComb(arguments[1]);
            Key = arguments[2];
            Alias = arguments[3];
            EntityName = arguments[4];
            DisplayName = arguments[5];
        }

        /// <summary>
        /// 
        /// </summary>
        private class VariableSourceResourceProvider : IVariableSourceResourceProvider
        {
            private readonly DataItemResource dataItemResource;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="dataItemResource"></param>
            /// <param name="displayName"></param>
            public VariableSourceResourceProvider(DataItemResource dataItemResource, string displayName)
            {
                this.dataItemResource = dataItemResource;
                if (displayName != null)
                {
                    this.dataItemResource.AddDisplayName(new PlainMultilingualText(displayName));
                }
            }

            /// <summary>
            /// 
            /// </summary>
            public DataItemResource DataItemResource
            {
                get => dataItemResource;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="sourcePrefix"></param>
            /// <param name="dataItemResource"></param>
            /// <returns></returns>
            public bool TryGet(string sourcePrefix, out DataItemResource dataItemResource)
            {
                return this.dataItemResource.IsEquals(sourcePrefix, out dataItemResource);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public IEnumerator<DataItemResource> GetEnumerator()
            {
                return dataItemResource.CreateEnumerator();
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            IEnumerator IEnumerable.GetEnumerator()
            {
                return dataItemResource.CreateEnumerator();
            }
        }
    }
}
