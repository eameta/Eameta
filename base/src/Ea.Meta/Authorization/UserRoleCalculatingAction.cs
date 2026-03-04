using Ea.Expressive;
using Ea.Json;
using Ea.Xml;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Ea.Acting;

namespace Ea.Authorization
{
    /// <summary>
    /// 重算用户与角色
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("ac908303-1f14-4ca4-809d-f99cab032291")] //038390ac141fa44c809df99cab032291
    public sealed class UserRoleCalculatingAction : Action
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        protected override void ExecuteImpl(IRunningContext runningContext, ExpressionContext expressionContext)
        {
            new UserRoleCalculator().Calculate(runningContext);
        }
    }
}
