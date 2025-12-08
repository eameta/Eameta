using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 字段可输入属性服务，收集影响字段可输入的属性的各种因素，快速判断。
    /// 注意区别可输入和可编辑，可编辑时指是否允许用户进行对字段内容进行编辑，受用户权限、表单内容等影响
    /// </summary>
    public interface IBfieldInputableService: IService
    {
        /// <summary>
        /// 字段是否可输入
        /// </summary>
        /// <param name="bfield"></param>
        /// <returns></returns>
        bool GetIsInputable(Bfield bfield);
    }
}
