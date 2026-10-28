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

using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data
{
    /// <summary>
    /// 文本元枚举项集
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("58510088-8aec-43ae-92f4-53f63b40a984")] //88005158ec8aae4392f453f63b40a984
    public sealed class MetaTextEnumItems: PrimaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = @$"Data\{nameof(MetaTextEnumItems)}";

        private MetaTextEnumItemCollection items;

        /// <summary>
        /// 项集
        /// </summary>
        public MetaTextEnumItemCollection Items
        {
            get => items ??= new MetaTextEnumItemCollection(this);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            const int MAX_LEN = 7;
            const int BEGIN_LEN = 4;
            List<string> list = new List<string>(MAX_LEN);

            bool overflow = Items.Count > MAX_LEN;
            int endIndex = Items.Count - (MAX_LEN - BEGIN_LEN);
            int i = 0;
            foreach (var item in Items)
            {
                if (i < BEGIN_LEN || i >= endIndex)
                {
                    list.Add($"{item.Key}.{item.DisplayName.Get(runningContext)}");
                }
                else if (overflow && i == BEGIN_LEN)
                {
                    list.Add($"...");
                }
                i++;
            }

            return CUtil.Join(list, Formatter.COMMA_SPACE);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, Id.ToString());
        }
    }
}
