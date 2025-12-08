using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Iconic
{
    /// <summary>
    /// 
    /// </summary>
    public interface IIconService: IService
    {
        /// <summary>
        /// 获取图标
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        Icon Get(IconKey key);

        /// <summary>
        /// 尝试获取图标
        /// </summary>
        /// <param name="key"></param>
        /// <param name="icon"></param>
        /// <returns></returns>
        bool TryGet(IconKey key, out Icon icon);

        /// <summary>
        /// 获取全部分组
        /// </summary>
        /// <returns></returns>
        ICollection<string> GetGroups();

        /// <summary>
        /// 获取指定组的全部图标
        /// </summary>
        /// <param name="groupName"></param>
        /// <returns></returns>
        ICollection<Icon> GetIcons(string groupName);

        /// <summary>
        /// 获取全部图标
        /// </summary>
        /// <returns></returns>
        ICollection<Icon> GetAll();

        /// <summary>
        /// 
        /// </summary>
        string Hash
        {
            get;
        }
    }
}
