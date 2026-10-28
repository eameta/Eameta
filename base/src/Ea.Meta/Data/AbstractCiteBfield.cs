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
using Ea.Expressive;
using Ea.Properties;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractCiteBfield : AbstractNativeBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public string EntityCiteName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public abstract EntityCite EntityCite
        {
            get;
        }

        /// <summary>
        /// 引用删除模式
        /// </summary>
        [XmlIgnoreValue(CiteDeletingMode.Auto)]
        public CiteDeletingMode DeletingMode
        {
            get;
            set;
        } = CiteDeletingMode.Auto;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="segments"></param>
        protected override void AppendDesignPrompt(IRunningContext runningContext, List<string> segments)
        {
            base.AppendDesignPrompt(runningContext, segments);
            segments.Add(runningContext.GetString(DeletingMode) ?? DeletingMode.ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetSampleText(IRunningContext runningContext)
        {
            return new string('#', 10);
        }

        /// <summary>
        /// 
        /// </summary>
        public override void ValidateMetaModel()
        {
            base.ValidateMetaModel();

            if (string.IsNullOrEmpty(EntityCiteName))
            {
                throw new BentityException(Formatter.String(Resources.Ex_Ea_Data_AbstractCiteBfield_NullEntityCiteName, Name));
            }
        }
    }
}
