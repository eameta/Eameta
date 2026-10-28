// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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
