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
using Ea.Data;
using Ea.Data.Algorithmic;
using Ea.Xml;

namespace Ea.Web.Data.Appearance.Bentitial
{
    /// <summary>
    /// 
    /// </summary>
    [XmlEnumerable(typeof(BentityAppearanceSheetItem), true)]
    public sealed class BentityAppearanceSheetItemCollection : AbstractBentityAppearanceItemCollection<BentityAppearanceSheetItem>
    {
        private readonly BentityAppearanceSheet owner;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="owner"></param>
        internal BentityAppearanceSheetItemCollection(BentityAppearanceSheet owner): base(owner)
        {
            this.owner = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        public BentityAppearanceSheet Owner
        {
            get { return owner; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        protected override void OnAdded(BentityAppearanceSheetItem item)
        {
            base.OnAdded(item);
            item.Parent = owner;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        /// <returns></returns>
        public bool Contains(Bfield bfield)
        {
            foreach(BentityAppearanceSheetItem sheetItem in this)
            {
                BentityAppearanceSheetBfieldItem sheetBfieldItem = sheetItem as BentityAppearanceSheetBfieldItem;
                if (sheetItem != null && sheetBfieldItem.BfieldName == bfield.Name)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="candidates"></param>
        protected override void AddCandidates(IRunningContext runningContext, List<BentityAppearanceSheetItem> candidates)
        {
            foreach(Bfield bfield in Owner.Parent.Bentity.Fields)
            {
                if (Contains(bfield))
                {
                    continue;
                }
                candidates.Add(new BentityAppearanceSheetBfieldItem(bfield));
            }
        }
    }
}
