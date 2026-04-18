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
using Ea.Web.Data.Field;

namespace Ea.Web.UI.Designable
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class ControlCreationOptions: ControlInsertionOptions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="targetProperty"></param>
        public ControlCreationOptions(Control target, string targetProperty) : base(target, targetProperty)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        public Module Module
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Bentity Bentity
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public Bfield Bfield
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SourcePrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string JoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 设置默认值，默认表、字段、模块等
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="targetControl"></param>
        public void Initialize(IRunningContext runningContext, Control targetControl)
        {
            ArgumentValidation.CheckNull(nameof(targetControl), targetControl);

            // 特殊处理子表动态表格
            if (targetControl is ChildBfieldDynamicTable cbdt)
            {
                AbstractChildBfield childBfield = runningContext.Service<IBentityService>().Get(cbdt.EntityName).Fields.Get<AbstractChildBfield>(cbdt.BfieldName);
                Bentity = childBfield.ChildBentity;
                Bfield = null;
                return;
            }

            DataResource dataResource = targetControl.DataResource;

            DataItemResource dir;
            if (dataResource.Items.TryGet<Edata>(string.Empty, out dir))
            {
                Bentity bentity;
                if (dir.TryGetSpec<Bentity>(out bentity))
                {
                    Bentity = bentity;
                    Module = bentity.Module;
                    return;
                }
            }

            IEnumerator<DataItemResource> enumerator = dataResource.Items.GetRecursiveEnumerator();
            while (enumerator.MoveNext())
            {
                dir = enumerator.Current;
                Bentity bentity;
                if (dir.TryGetSpec<Bentity>(out bentity))
                {
                    Bentity = bentity;
                    Module = bentity.Module;
                    return;
                }
            }
        }
    }
}
