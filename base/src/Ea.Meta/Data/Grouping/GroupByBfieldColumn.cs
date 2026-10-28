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

using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Data.Grouping
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("3f387f03-85a0-454a-9ca8-1163a2c165b7")] //037f383fa0854a459ca81163a2c165b7
    public sealed class GroupByBfieldColumn: GroupByColumn
    {
        private IList<GroupByItem> items;

        /// <summary>
        /// 
        /// </summary>
        public string JoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinSequence JoinSequence
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string BfieldName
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
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string FormatString
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public override object GetValue(IRunningContext runningContext, Edata data)
        {
            if (!String.IsNullOrEmpty(JoinPrefix))
            {
                data = data.GetJoin(JoinPrefix);
            }
            return Bfield.Format(runningContext, data, FormatString);
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override ICollection<GroupByItem> Items => items;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            return JoinSequence == null || JoinSequence.IsEmpty
                ? Bfield.GetDesigningDisplayName(runningContext)
                : $"[{JoinSequenceUtil.GetDisplayName(runningContext, JoinSequence)}]{Bfield.GetDesigningDisplayName(runningContext)}";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);

            if (String.IsNullOrEmpty(JoinPrefix))
            {
                JoinSequence = new JoinSequence(Parent.Bentity.Entity);
            }
            else
            {
                JoinSequence = JoinSequence.Parse(runningContext, Parent.EntityName, JoinPrefix);
            }
            Bfield = runningContext.Service<IBentityService>().Get(JoinSequence.EndEntity.Name).Get(BfieldName);

            items = new List<GroupByItem>(Bfield.EntityFields.Count);
            foreach(EntityField field in Bfield.EntityFields)
            {
                items.Add(new GroupByItem()
                {
                    JoinPrefix = JoinPrefix,
                    FieldName = field.Name,
                    Field = field,
                    Expression = field.ToExpression(null, JoinPrefix)
                });
            }
            items = ((List<GroupByItem>)items).AsReadOnly();
        }
    }
}
