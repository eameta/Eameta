using Ea.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public static class SystemRolesUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public static void Check(string name)
        {
            foreach (SystemRoles systemRole in EnumUtil.Split(SystemRoles.All))
            {
                if (string.Equals(name, systemRole.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException($"名称{name}与系统角色名冲突，请调整！");
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="systemRoleName"></param>
        /// <param name="systemRole"></param>
        /// <returns></returns>
        public static bool TryGet(string systemRoleName, out SystemRoles systemRole)
        {
            foreach (SystemRoles sr in EnumUtil.Split(SystemRoles.All))
            {
                if (string.Equals(systemRoleName, sr.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    systemRole = sr;
                    return true;
                }
            }

            systemRole = SystemRoles.None;
            return false;
        }
    }
}
