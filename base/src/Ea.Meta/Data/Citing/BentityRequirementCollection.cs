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

namespace Ea.Data.Citing
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class BentityRequirementCollection: IEnumerable<BentityRequirement>
    {
        private readonly Dictionary<string, BentityRequirement> dictionary = new Dictionary<string, BentityRequirement>();
        private int breakCount;
        private int cascadingCount;
        private int noneCount;

        /// <summary>
        /// 
        /// </summary>
        public int Count
        {
            get { return dictionary.Count; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int BreakCount
        {
            get { return breakCount; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int CascadingCount
        {
            get { return cascadingCount; }
        }

        /// <summary>
        /// 
        /// </summary>
        public int NoneCount
        {
            get { return noneCount; }
        }

        /// <summary>
        /// 获取引用字段实际生效的删除处理方式
        /// </summary>
        /// <param name="citeBfield">引用字段</param>
        /// <returns></returns>
        internal static CiteDeletingMode GetDeletingMode(AbstractCiteBfield citeBfield)
        {
            ArgumentValidation.CheckNull(nameof(citeBfield), citeBfield);

            // 无标识（无主键）表无法定位单行来断开引用，也无法逐条进行删除检查，
            // 只能在目标数据删除时按引用条件整行删除，因此一律按级联删除处理。
            if (!citeBfield.Parent.Entity.HasIdField)
            {
                return CiteDeletingMode.Cascading;
            }

            return citeBfield.DeletingMode;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="citeRequirement"></param>
        internal void InternalAdd(CiteRequirement citeRequirement)
        {
            string owner = citeRequirement.Owner;
            BentityRequirement bentityRequirement;
            if (!dictionary.TryGetValue(citeRequirement.Owner, out bentityRequirement))
            {
                dictionary.Add(owner, bentityRequirement = new BentityRequirement(citeRequirement.CiteBfield.Parent));
            }

            // 按实际生效的删除处理方式归集：无标识表无论配置为什么，都按级联删除处理。
            switch (GetDeletingMode(citeRequirement.CiteBfield))
            {
                case CiteDeletingMode.Break:
                    breakCount++;
                    bentityRequirement.Break.InternalAdd(citeRequirement);
                    break;

                case CiteDeletingMode.Cascading:
                    cascadingCount++;
                    bentityRequirement.Cascading.InternalAdd(citeRequirement);
                    break;

                default:
                    noneCount++;
                    bentityRequirement.None.InternalAdd(citeRequirement);
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<BentityRequirement> IEnumerable<BentityRequirement>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
