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
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Globalization;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Deployment
{
    /// <summary>
    /// 应用配置
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("bfd37403-adeb-46e0-ab44-4ef7f58a60a2")] //0374d3bfebade046ab444ef7f58a60a2
    public sealed class ApplicationSpecification : AbstractSingletonMetaModel, IMetaModelDisplayName
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH = "Application";

        private MetaMultilingualText displayName;
        private ApplicationSpInitialDataSet initialDataSet;

        /// <summary>
        /// 应用标识
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public MetaMultilingualText DisplayName
        {
            get { return displayName ??= new MetaMultilingualText(this); }
        }

        /// <summary>
        /// 应用包数字证书
        /// </summary>
        [XmlIgnore]
        public DigitalIdentityCredentialSlim Credential
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public ApplicationSpInitialDataSet InitialDataSet
        {
            get => initialDataSet ??= new ApplicationSpInitialDataSet(this);
            set
            {
                if (value != null)
                {
                    value.Parent = this;
                }
                initialDataSet = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public ApplicationSummary CreateSummary(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);

            ApplicationSummary summary = new ApplicationSummary();
            summary.ApplicationId = Id;
            summary.RuntimeVersion = Kernel.Version;
            summary.DisplayName = DisplayName.Get(runningContext);
            summary.BasicMeta = GetMetaSummary(runningContext, MetaStoreType.Basic);
            summary.MetaModelSource = MetaModelSource.Basic;

            if ((summary.MetaModelSource & MetaModelSource.Special) > 0)
            {
                summary.SpecialMeta = GetMetaSummary(runningContext, MetaStoreType.Special);
                summary.MetaModelSource |= MetaModelSource.Special;
            }
            if ((summary.MetaModelSource & MetaModelSource.Implement) > 0)
            {
                summary.ImplementMeta = GetMetaSummary(runningContext, MetaStoreType.Implement);
                summary.MetaModelSource |= MetaModelSource.Implement;
            }

            // 常量型数据
            int constEntityCount = 0;
            int constRecorderCount = 0;
            foreach (Bentity bentity in runningContext.Service<IBentityService>().GetModels(runningContext))
            {
                if (bentity.IsConstant && bentity.Entity.HasIdField)
                {
                    constEntityCount++;
                    constRecorderCount += runningContext.Actuator<IDao>().Count(bentity.EntityName);
                }
            }

            // 初始数据
            int initialEntityCount = 0;
            int initialRecorderCount = 0;
            foreach (ApplicationSpInitialDataTable initialDataTable in InitialDataSet.Includes)
            {
                initialEntityCount++;
                initialRecorderCount += runningContext.Actuator<IDao>().Count(initialDataTable.EntityName);
            }
            // 初始连带数据
            foreach (ApplicationSpRelatedDataTable relatedDataTable in InitialDataSet.Relateds)
            {
                initialEntityCount++;
                initialRecorderCount += runningContext.Actuator<IDao>().Count(relatedDataTable.Bentity.EntityName);
            }

            summary.ConstEntityCount = constEntityCount;
            summary.ConstRecorderCount = constRecorderCount;
            summary.InitialEntityCount = initialEntityCount;
            summary.InitialRecorderCount = initialRecorderCount;

            return summary;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaStoreType"></param>
        /// <returns></returns>
        private static ApplicationMetaSummary GetMetaSummary(IRunningContext runningContext, MetaStoreType metaStoreType)
        {
            ApplicationMetaSummary metaSummary = new ApplicationMetaSummary();
            IMetaStorage metaStorage = MetaUtil.GetStorage(runningContext.Kernel, metaStoreType);
            metaSummary.Version = metaStorage.GetMaxVersion(runningContext);
            metaSummary.Count = metaStorage.GetTotal(runningContext);
            return metaSummary;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            InitialDataSet.Initialize(runningContext);

            // 加载数字证书
            if (MetaUtil.TryGet(runningContext, MetaStoreType.Basic, ApplicationPackage.DIC_META_PATH, out MetaItem metaItem))
            {
                try
                {
                    Credential = DigitalIdentityCredentialSlim.CreateSlim(metaItem.Content);
                }
                catch
                {
                    Credential = DigitalIdentityCredentialSlim.CreateFreeSlim();
                }
            }
            else
            {
                Credential = DigitalIdentityCredentialSlim.CreateFreeSlim();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return META_PATH;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static ApplicationSpecification GetInstance(IRunningContext runningContext)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            return MetaUtil.GetSingleton<ApplicationSpecification>(runningContext);
        }
    }
}
