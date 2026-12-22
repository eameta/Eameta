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

using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data
{
    /// <summary>
    /// 元枚举项集
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("abd29b03-2026-4faf-9d2f-b35e94307543")] //039bd2ab2620af4f9d2fb35e94307543
    public sealed class MetaEnumItems: PrimaryMetaModelWithCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = @$"Data\{nameof(MetaEnumItems)}";

        private MetaEnumItemCollection items;

        /// <summary>
        /// 项集
        /// </summary>
        public MetaEnumItemCollection Items
        {
            get => items ??= new MetaEnumItemCollection(this);
        }

        #region 获取下一项的Id

        /// <summary>
        /// 获取下一项的Id，默认+1，如果操作两项，则计算按两项之间的步长，下一向+步长
        /// </summary>
        /// <returns></returns>
        public int GetNextId()
        {
            int first = int.MinValue;   // 最大 Id
            int second = int.MinValue;  // 次大 Id
            bool hasFirst = false;
            bool hasSecond = false;

            foreach (var item in Items)
            {
                if (!hasFirst || item.Id > first)
                {
                    second = first;
                    hasSecond = hasFirst;

                    first = item.Id;
                    hasFirst = true;
                }
                else if (item.Id != first && (!hasSecond || item.Id > second))
                {
                    second = item.Id;
                    hasSecond = true;
                }
            }

            // 空集合：如果项目约定 Id 从 1 开始，这里改为 return 1;
            if (!hasFirst)
            {
                return 0;
            }

            // 只有一项：默认 +1
            if (!hasSecond)
            {
                return checked(first + 1);
            }

            // 存在两项及以上：按最大两项之间的步长递增
            long step = (long)first - second;
            if (step <= 0)
            {
                step = 1;
            }

            return checked((int)(first + step));
        }

        #endregion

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
                    list.Add($"{item.Id}.{item.DisplayName.Get(runningContext)}");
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
