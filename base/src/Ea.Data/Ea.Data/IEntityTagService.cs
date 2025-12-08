using Ea.Data.Expressive;
using Ea.Meta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public interface IEntityTagService: IPrimaryMetaModelService
    {
        /// <summary>
        /// 获取指定名称的实体标签
        /// </summary>
        /// <param name="tagName"></param>
        /// <returns></returns>
        EntityTag Get(string tagName);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="entityTag"></param>
        /// <returns></returns>
        bool TryGet(string tagName, out EntityTag entityTag);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        ICollection<EntityTag> GetAll();
    }
}
