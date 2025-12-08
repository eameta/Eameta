using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Expressive
{
    /// <summary>
    /// 新表达式资源接口，表明该表达式内部有新的表达式资源，不能在当前表达式资源下执行化简、替换等动作
    /// </summary>
    public interface INewExpressionResource
    {
    }
}
