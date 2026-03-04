using Ea.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authentication
{
    /// <summary>
    /// 修正登录账号
    /// </summary>
    [GuidAttribute("c10a7503-cc9b-4f0c-a505-4843736e83c5")] //03750ac19bcc0c4fa5054843736e83c5
    sealed class LoginableDataGlobalCorrector : IDataGlobalCorrector
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        public void Correct(IRunningContext runningContext, string entityName)
        {
            LoginableBentitySpec bentitySpec = BentitySpec.Get<LoginableBentitySpec>(runningContext);
            if (bentitySpec.EntityName != entityName)
            {
                return;
            }
            bentitySpec.CreateFirstDesigner(runningContext, "designer", String.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        public bool IsMatch(IRunningContext runningContext, string entityName)
        {
            LoginableBentitySpec bentitySpec = BentitySpec.Get<LoginableBentitySpec>(runningContext);
            if (bentitySpec.EntityName != entityName)
            {
                return false;
            }
            return runningContext.Actuator<IDao>().Count(entityName) == 0;
        }
    }
}
