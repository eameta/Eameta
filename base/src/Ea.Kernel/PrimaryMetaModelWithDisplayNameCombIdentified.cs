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

using Ea.Globalization;
using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class PrimaryMetaModelWithDisplayNameCombIdentified : PrimaryMetaModelWithDisplayName, ICombIdentified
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
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        public virtual void WriteTypeLocalId(IRunningContext runningContext, Utf8JsonWriter writer)
        {
            writer.WriteStartObject();
            writer.WriteString(nameof(UsualText.Type), GetType().Name);
            writer.WriteString(nameof(Id), Id.ToString());
            writer.WriteEndObject();
        }

        #region AI分析辅助方法

        /// <summary>
        /// 导出易于AI分析的JSON格式
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        /// <param name="includeType"></param>
        public void ExportAiJson(IRunningContext runningContext, Utf8JsonWriter writer, bool includeType)
        {
            writer.WriteStartObject();

            writer.WriteString(nameof(Id), Id.ToString());
            if (includeType)
            {
                writer.WriteString(nameof(UsualText.Type), GetType().Name);
            }
            writer.WriteString(nameof(DisplayName), DisplayName.Get(runningContext));
            ExportAiJsonMore(runningContext, writer);
            if (!string.IsNullOrEmpty(ModelComment))
            {
                writer.WriteString(nameof(ModelComment), ModelComment);
            }

            writer.WriteEndObject();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="writer"></param>
        protected virtual void ExportAiJsonMore(IRunningContext runningContext, Utf8JsonWriter writer)
        {

        }

        #endregion
    }
}