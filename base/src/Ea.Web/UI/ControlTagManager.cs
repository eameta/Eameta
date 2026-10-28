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

using System.Collections.Generic;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ControlTagManager
    {
        private readonly Dictionary<ControlTag, List<ControlSubtag>> dictionary = new Dictionary<ControlTag, List<ControlSubtag>>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        private ControlTagManager(Kernel kernel)
        {
            foreach(IControlSubtagProvider provider in kernel.Extension.ConcreteClass(AddinTypes.Web, typeof(IControlSubtagProvider)).CreateInstances<IControlSubtagProvider>(kernel))
            {
                foreach(ControlSubtag subtag in provider.Get(kernel))
                {
                    CUtil.EnsureList(dictionary, subtag.Tag).Add(subtag);
                }
            }
        }

        /// <summary>
        /// 获取标签对应的子标签
        /// </summary>
        /// <param name="tag"></param>
        /// <returns></returns>
        public IList<ControlSubtag> GetSubtags(ControlTag tag)
        {
            List<ControlSubtag> list;
            if (dictionary.TryGetValue(tag, out list))
            {
                return list.AsReadOnly();
            }
            return new List<ControlSubtag>().AsReadOnly();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public string GetDisplayName(Kernel kernel, string tag)
        {
            ArgumentValidation.CheckNull(nameof(kernel), kernel);
            ArgumentValidation.CheckEmpty(nameof(tag), tag);

            string[] tagParts = tag.Split('.');
            if (tagParts.Length == 1)
            {
                ControlTag controlTag = Plain.DeserializeEnum<ControlTag>(tagParts[0]);
                return kernel.Resource.GetString(controlTag);
            }
            else if (tagParts.Length == 2)
            {
                ControlTag controlTag = Plain.DeserializeEnum<ControlTag>(tagParts[0]);
                string subtag = tagParts[1];
                foreach(ControlSubtag controlSubtag in GetSubtags(controlTag))
                {
                    if (controlSubtag.Name == subtag)
                    {
                        return $"{kernel.Resource.GetString(controlTag)}.{controlSubtag.DisplayName}";
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <returns></returns>
        public static ControlTagManager GetInstance(Kernel kernel)
        {
            return kernel.ObjectPool.GetSingleton<ControlTagManager>(() => new ControlTagManager(kernel));
        }
    }
}
