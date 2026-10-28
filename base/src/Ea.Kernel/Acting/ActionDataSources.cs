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
using Ea.Meta;
using Ea.Xml;

namespace Ea.Acting
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("b40e7703-3152-4c0b-bf79-597fb79fafd6")] //03770eb452310b4cbf79597fb79fafd6
    public sealed class ActionDataSources: DataSources
    {
        private Action action;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public Action Action
        {
            get { return action; }
            internal set
            {
                action = value;
                SetParentMetaModel(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(Action.DataSources));
        }

        /// <summary>
        /// 
        /// </summary>
        public override Comb DataResourceOwnerId => Action == null ? Comb.Empty : Action.Id;

        /// <summary>
        /// 是否允许多数据源
        /// </summary>
        public override bool EnableMultiple
        {
            get { return Action?.DataSourcesEnableMultiple ?? true; }
        }
    }
}
