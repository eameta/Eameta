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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Json;
using Ea.Deployment;
using Ea.Api;

namespace Ea.Web.Deployment
{
    /// <summary>
    /// 导入应用包
    /// </summary>
    [DesignIgnore]
    [QueryString(PARAM_IMPORT, typeof(Comb), true)]
    [QueryString(PARAM_INCLUDE_LOSS, typeof(bool), false)]
    [GuidAttribute("bdd37403-26b4-43ae-b158-87bd44c2e7f9")] //0374d3bdb426ae43b15887bd44c2e7f9
    public sealed class ApplicationPackageImport: AbstractApiHandler<ApiStringReturn, string>
    {
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_IMPORT = "import";
        /// <summary>
        /// 
        /// </summary>
        public const string PARAM_INCLUDE_LOSS = "IncludeLoss";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string Process()
        {
            Comb importId = QueryString.Get<Comb>(PARAM_IMPORT);
            bool includeLoss = QueryString.Get<bool>(PARAM_INCLUDE_LOSS, false);

            ApplicationPackage applicationPackage = new ApplicationPackage(Kernel.TempDir.GetDirectoryPath(importId));
            ApplicationPackageImporter importer = ApplicationPackageImporterManager.GetInstance(Kernel)
                .Create(RunningContext, delegate
                {
                    return new ApplicationPackageImporter(importId) { IsIncludSchemaLoss = includeLoss };
                });

            ParallelCommand.Normal(new Command(applicationPackage, importer));

            return String.Empty;
        }

        /// <summary>
        /// 执行导入
        /// </summary>
        private sealed class Command : AbstractCommand
        {
            private readonly ApplicationPackage applicationPackage;
            private readonly ApplicationPackageImporter importer;

            public Command(ApplicationPackage applicationPackage, ApplicationPackageImporter importer)
            {
                this.applicationPackage = applicationPackage;
                this.importer = importer;
            }

            /// <summary>
            /// 
            /// </summary>
            protected override void Execute()
            {
                // 内核重启由 ApplicationPackageImporter.Execute 在进度落盘之后统一执行，
                // 这里不能再释放一次，否则会连续触发两次平台重建。
                importer.Execute(RunningContext, applicationPackage);
            }
        }
    }
}
