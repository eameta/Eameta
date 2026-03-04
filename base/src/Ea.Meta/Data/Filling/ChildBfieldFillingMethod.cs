using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 子表装填方式
    /// </summary>
    public enum ChildBfieldFillingMethod
    {
        /// <summary>
        /// 新增/修改/删除方式
        /// </summary>
        Amd,
        /// <summary>
        /// 仅修改
        /// </summary>
        Modify
    }
}
