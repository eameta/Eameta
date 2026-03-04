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
                importer.Execute(RunningContext, applicationPackage);
                Kernel.Release(true);
            }
        }
    }
}
