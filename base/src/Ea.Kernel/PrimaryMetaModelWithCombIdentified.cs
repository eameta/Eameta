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
using System.Text.Json;
using Ea.Meta;
using Ea.Xml;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class PrimaryMetaModelWithCombIdentified : PrimaryMetaModel, ICombIdentified, ILocalIdMetaModel
    {
        private Comb id;

        /// <summary>
        /// 
        /// </summary>
        public virtual Comb Id
        {
            get { return id; }
            set
            {
                id = value;
                ClearMetaPath();
            }
        }

        /// <summary>
        /// 本地Id（更简单的Id，易于VI使用，节省Token）
        /// </summary>
        [XmlIgnoreValue(0)]
        public int LocalId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        public virtual void WriteTypeLocalId(IRunningContext runningContext, Utf8JsonWriter writer)
        {
            writer.WriteStartObject();
            writer.WriteString(nameof(UsualText.Type), GetType().Name);
            writer.WriteNumber(nameof(Id), LocalId);
            writer.WriteEndObject();
        }
    }
}