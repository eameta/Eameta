using Ea.Meta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 文本枚举项集服务接口
    /// </summary>
    public interface ITextEnumItemsService: IPrimaryMetaModelService
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        TextEnumItems Get(Comb id);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        ICollection<TextEnumItems> GetAll();
    }
}
