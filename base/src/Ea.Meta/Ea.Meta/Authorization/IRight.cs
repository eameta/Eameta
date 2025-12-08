using Ea.Authorization.Field;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public interface IRight
    {
        /// <summary>
        /// 检查权限项的值（权限项包括：权限点、操作）
        /// </summary>
        /// <param name="itemId"></param>
        /// <returns></returns>
        bool Check(Comb itemId);

        /// <summary>
        /// 检查字段权限范围
        /// </summary>
        /// <param name="entityName">表名</param>
        /// <param name="fieldName">字段名</param>
        /// <returns></returns>
        BfieldPurviewTypes Check(string entityName, string fieldName);
    }
}
