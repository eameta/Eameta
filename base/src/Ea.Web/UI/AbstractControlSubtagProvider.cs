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

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractControlSubtagProvider<T> : IControlSubtagProvider where T : System.Enum
    {
        /// <summary>
        /// 
        /// </summary>
        public abstract ControlTag Tag
        {
            get;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public ICollection<ControlSubtag> Get(Kernel kernel)
        {
            List<ControlSubtag> tags = new();
            foreach (T tag in Enum.GetValues(typeof(T)))
            {
                tags.Add(new ControlSubtag(Tag, tag.ToString(), kernel.Resource.GetString(tag)));
            }
            return tags;
        }
    }
}
