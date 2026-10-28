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

using Ea.Meta;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ea.Deployment
{
    /// <summary>
    /// 应用包
    /// </summary>
    public sealed class ApplicationPackage : DeploymentPackage
    {
        /// <summary>
        /// 扩展名
        /// </summary>
        internal const string EXTENSION = ".eap";
        /// <summary>
        /// 数字证书
        /// </summary>
        public const string DIC_META_PATH = "__DIC__";


        private ApplicationSummary summary;

        /// <summary>
        /// 应用包
        /// </summary>
        /// <param name="baseDirectory">根路径</param>
        public ApplicationPackage(string baseDirectory): base(baseDirectory)
        {
            if (!Directory.Exists(baseDirectory))
            {
                Directory.CreateDirectory(baseDirectory);
                return;
            }
        }

        /// <summary>
        /// 应用包摘要
        /// </summary>
        public ApplicationSummary Summary
        {
            get { return summary ??= new ApplicationSummary(this); }
            set
            {
                summary = value;
                if (summary != null)
                {
                    summary.Package = this;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void InitializeImpl(IRunningContext runningContext)
        {
            base.InitializeImpl(runningContext);

            string summaryFilePath = Path.Combine(BaseDirectory, ApplicationSummary.FILE_NAME);
            if (File.Exists(summaryFilePath))
            {
                Summary = XmlUtil.Deserialize<ApplicationSummary>(runningContext.Kernel, File.ReadAllText(summaryFilePath));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void SaveImpl(IRunningContext runningContext)
        {
            base.SaveImpl(runningContext);
            Summary.Save(runningContext);
        }

        /// <summary>
        /// 升级是否安全，即应用包版本是否大于等于当前应用版本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="summary"></param>
        /// <returns></returns>
        public static bool IsSafe(IRunningContext runningContext, ApplicationSummary summary)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(summary), summary);
            return summary.IsValid()
                && IsSafe(runningContext, summary.BasicMeta, MetaStoreType.Basic)
                && IsSafe(runningContext, summary.SpecialMeta, MetaStoreType.Special)
                && IsSafe(runningContext, summary.ImplementMeta, MetaStoreType.Implement);
        }

        /// <summary>
        /// 升级是否安全，即应用包版本是否大于等于当前应用版本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="metaSummary"></param>
        /// <param name="metaStoreType"></param>
        /// <returns></returns>
        private static bool IsSafe(IRunningContext runningContext, ApplicationMetaSummary metaSummary, MetaStoreType metaStoreType)
        {
            if (metaSummary == null)
            {
                return true;
            }

            IMetaStorage metaStorage = MetaUtil.GetStorage(runningContext.Kernel, metaStoreType);
            return metaSummary.Version >= metaStorage.GetMaxVersion(runningContext);
        }
    }
}
