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
using Ea.Web.Properties;

namespace Ea.Web.UI.Presentation
{
    /// <summary>
    /// 
    /// </summary>
    [GuidAttribute("4ad77403-060e-4e26-ac8d-90aebd04da6e")] //0374d74a0e06264eac8d90aebd04da6e
    public sealed class DesigningInformation
    {
        private readonly Control root;
        private readonly Dictionary<Comb, DesigningControlInformation> controls = new Dictionary<Comb, DesigningControlInformation>();
        private IList<Exception> exceptions;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="root"></param>
        internal DesigningInformation(Control root)
        {
            this.root = root;
        }

        /// <summary>
        /// 
        /// </summary>
        public Control Root
        {
            get { return root; }
        }

        /// <summary>
        /// 
        /// </summary>
        public IList<Exception> Exceptions
        {
            get { return exceptions; }
            internal set { exceptions = value; }
        }

        /// <summary>
        /// 
        /// </summary>
        public ICollection<DesigningControlInformation> Controls
        {
            get => controls.Values;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="control"></param>
        internal void Set(Control control)
        {
            try
            {
                controls[control.DesignId] = new DesigningControlInformation(control);
            }
            catch (ArgumentException ex)
            {
                throw new PresenceException(Formatter.String(Resources.Ex_Ea_Web_UI_Presentation_DesigningInformation_KeyIsExisted, control.DesignId, control.GetType()), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="designId"></param>
        /// <returns></returns>
        public bool Contains(Comb designId)
        {
            return controls.ContainsKey(designId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="designId"></param>
        /// <returns></returns>
        public DesigningControlInformation Get(Comb designId)
        {
            try
            {
                return controls[designId];
            }
            catch(KeyNotFoundException ex)
            {
                throw new PresenceException(Formatter.String(Resources.Ex_Ea_Web_UI_Presentation_DesigningInformation_NotFound, designId), ex);
            }
        }
    }
}
