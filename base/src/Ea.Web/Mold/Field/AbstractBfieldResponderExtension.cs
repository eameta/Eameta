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
using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Web.Responsive;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Mold.Field
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBfieldResponderExtension<TM, TF>: WebFormResponderExtension<TM>, IEntityResponderExtension
        where TM: AbstractDesignablePageControl where TF: Bfield
    {
        private string entityName;
        private string bfieldName;

        private TF bfield;

        /// <summary>
        /// 
        /// </summary>
        protected AbstractBfieldResponderExtension()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="bfield"></param>
        /// <param name="responderId"></param>
        protected AbstractBfieldResponderExtension(Kernel kernel, TF bfield, Comb responderId): base(kernel, responderId)
        {
            EntityName = bfield.Parent.EntityName;
            BfieldName = bfield.Name;
            this.bfield = bfield;
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get { return entityName; }
            set { entityName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string BfieldName
        {
            get { return bfieldName; }
            set { bfieldName = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public TF Bfield
        {
            get { return bfield; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            EnsureBfield(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override Module GetDefaultModule(IRunningContext runningContext)
        {
            EnsureBfield(runningContext);
            return Bfield != null ? Bfield.Parent.Module : base.GetDefaultModule(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        private void EnsureBfield(IRunningContext runningContext)
        {
            if (bfield == null)
            {
                bfield = runningContext.Service<IBentityService>().Get(EntityName).Fields.Get<TF>(BfieldName);
            }
        }
    }
}