using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Text
{
    /// <summary>
    /// 字符输入过滤接口
    /// </summary>
    public interface ICharFilter
    {
        /// <summary>
        /// 是否是非法字符
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        bool IsInvalid(char c);
    }
}
