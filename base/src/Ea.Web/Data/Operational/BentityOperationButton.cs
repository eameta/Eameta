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

using Ea.Authorization;
using Ea.Data;
using Ea.Data.Operational;
using Ea.Web.Operational;
using Ea.Web.UI;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Ea.Web.Data.Operational
{
    /// <summary>
    /// 操作按钮基类
    /// </summary>
    public abstract class BentityOperationButton<T>: OperationButton<T>, IBentityOperationControl, IEntityReadonlyControl, IDataControl where T: BentityOperation
    {
        /// <summary>
        /// 
        /// </summary>
        public BentityOperationButton()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataResourceCreatingType"></param>
        protected BentityOperationButton(DataResourceCreatingType dataResourceCreatingType) : base(dataResourceCreatingType)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName
        {
            get
            {
                if (OperationId.IsEmpty || !HasRunningContext())
                {
                    return null;
                }
                return Operation.EntityName;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        internal protected Bentity Bentity
        {
            get { return Operation.Bentity; }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            if (!Visible)
            {
                return;
            }

            Edata data = DataContext.Get<Edata>(DataName);
            Visible = Operation.CheckDataRange(RunningContext, Principal.Current, data, true);
            Argument = data.DataKey.ToString();
        }

        /// <summary>
        /// 验证回发参数
        /// </summary>
        /// <param name="eventArgument"></param>
        protected virtual void ValidateEventArgument(string eventArgument)
        {
            // 回发前的数据应等于回发后取到的数据，
            // 但某些原因可能导致数据位置发生变化，比如：删除数据、调整数据顺序、新加入数据、修改数据导致顺序变化等
            // 因此这里加上了验证，确保回发前的数据与回发后取到的数据为同一数据
            Edata data = DataContext.Get<Edata>();
            if (!string.IsNullOrEmpty(eventArgument))
            {
                if (data.DataKey != Plain.DeserializeDataKey(eventArgument))
                {
                    throw new ArgumentException($"Data mismatching! Post source({eventArgument}) isn't equal to post back target({data.DataKey}).");
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventArgument"></param>
        protected override void OnPostBackEventRaised(string eventArgument)
        {
            ValidateEventArgument(eventArgument);
            base.OnPostBackEventRaised(eventArgument);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
        }
    }
}
