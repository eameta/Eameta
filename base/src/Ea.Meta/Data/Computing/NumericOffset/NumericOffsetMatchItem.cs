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
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Meta;
using Ea.Xml;

namespace Ea.Data.Computing.NumericOffset
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("c8d67403-17a7-4242-b652-53f45b612f75")] //0374d6c8a7174242b65253f45b612f75
    public class NumericOffsetMatchItem : SecondaryMetaModel
    {
        private JoinBfield<AbstractNativeBfield> sourceBfield;
        private AbstractNativeBfield targetBfield;

        /// <summary>
        /// 
        /// </summary>
        public Comb Id
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public NumericOffsetComputing Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string SourceBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string TargetBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinBfield<AbstractNativeBfield> SourceBfield
        {
            get { return sourceBfield; }
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractNativeBfield TargetBfield
        {
            get { return targetBfield; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Expression CreateTargetCondition()
        {
            return SourceBfield.Bfield.CreateEqCondition(Parent.SourceSourcePrefix, SourceBfield.JoinSequence.ToString(), TargetBfield, Parent.TargetSourcePrefix, null);
        }

        /// <summary>
        /// 装填目标数据（用于目标缺失时自动添加目标）
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="source"></param>
        /// <param name="target"></param>
        public void FillTarget(IRunningContext runningContext, Edata source, Edata target)
        {
            Edata relationalData = SourceBfield.JoinSequence.InquiryFirst(runningContext, source, null);
            SourceBfield.Bfield.AssignToMatch(relationalData, target, TargetBfield);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            sourceBfield = JoinBfield<AbstractNativeBfield>.Create(runningContext, Parent.SourceEntityName, SourceBfieldName);
            targetBfield = Parent.TargetBentity.Get(TargetBfieldName).As<AbstractNativeBfield>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            return String.Format("{0} -> {1}", SourceBfield.GetDesigningDisplayName(runningContext), TargetBfield.GetDesigningDisplayName(runningContext));
        }

        /// <summary>
        /// 
        /// </summary>
        public override IMetaModel ParentModel
        {
            get { return Parent; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(NumericOffsetComputing.MatchItems), Id);
        }
    }
}
