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
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Source;
using Ea.Json;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Text
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("2bfa7d03-7128-454c-aa77-65ca0766b5b6")] //037dfa2b28714c45aa7765ca0766b5b6
    public sealed class TextBuildingNodeDataSources: DataSources
    {
        private TextBuildingNode textBuildingNode;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public TextBuildingNode TextBuildingNode
        {
            get { return textBuildingNode; }
            internal set
            {
                textBuildingNode = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override Comb DataResourceOwnerId => TextBuildingNode?.Id ?? Comb.Empty;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(TextBuildingNode.DataSources));
        }

        /// <summary>
        /// 是否允许多数据源
        /// </summary>
        public override bool EnableMultiple
        {
            get { return true; }
        }
    }
}
