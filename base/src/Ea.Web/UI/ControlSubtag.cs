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

namespace Ea.Web.UI
{
    /// <summary>
    /// 控件子标签
    /// </summary>
    public sealed class ControlSubtag
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        /// <param name="name"></param>
        /// <param name="displayName"></param>
        public ControlSubtag(ControlTag tag, string name, string displayName)
        {
            Tag = tag;
            Name = name;
            DisplayName = displayName;
        }

        /// <summary>
        /// 所属标签
        /// </summary>
        public ControlTag Tag
        {
            get;
        }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name
        {
            get;
        }

        /// <summary>
        /// 显示名
        /// </summary>
        public string DisplayName
        {
            get;
        }
    }
}
