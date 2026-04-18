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
using System.Text;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class TagNameType
    {
        private readonly string tagName;
        private readonly string type;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="type"></param>
        internal TagNameType(string tagName, string type)
        {
            this.tagName = StringPool.Intern(tagName);
            this.type = StringPool.Intern(type);
        }

        /// <summary>
        /// 
        /// </summary>
        public string TagName
        {
            get { return tagName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Type
        {
            get { return type; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return type == null ? tagName.GetHashCode() : tagName.GetHashCode() ^ type.GetHashCode();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object obj)
        {
            TagNameType target = obj as TagNameType;
            return target != null && (target.tagName == tagName && target.type == type);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return type == null ? string.Concat("<", tagName, ">") : string.Concat("<", tagName, " type=\"", type, "\">");
        }
    }
}
