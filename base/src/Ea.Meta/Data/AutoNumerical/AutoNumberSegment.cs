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

using Ea.Meta;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Data.AutoNumerical
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AutoNumberSegment : SecondaryMetaModelWithCombIdentified
    {
        private char paddingChar = ' ';

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public AutoNumber Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// 
        /// </summary>
        public override IMetaModel ParentModel => Parent;

        /// <summary>
        /// 长度
        /// </summary>
        public virtual int Length
        {
            get;
            set;
        }

        /// <summary>
        /// 是否为计数标准
        /// </summary>
        public virtual bool IsCountingReference
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual char PaddingChar
        {
            get { return paddingChar; }
            set { paddingChar = value; }
        }

        /// <summary>
        /// 是否在右边填充或截短
        /// </summary>
        public virtual bool IsRightPadded
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="referenceTime"></param>
        /// <param name="paddingChar">不为计数标准时的填充字符</param>
        /// <returns></returns>
        internal string EvaluateCountingReferance(IRunningContext runningContext, Edata data, DateTime referenceTime, char paddingChar)
        {
            if (IsCountingReference)
            {
                return EvaluateImpl(runningContext, data, referenceTime, null);
            }
            return new string(paddingChar, Length);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="referenceTime"></param>
        /// <param name="autoNumberContext"></param>
        /// <returns></returns>
        internal string Evaluate(IRunningContext runningContext, Edata data, DateTime referenceTime, AutoNumberContext autoNumberContext)
        {
            string value = EvaluateImpl(runningContext, data, referenceTime, autoNumberContext);
            if (string.IsNullOrEmpty(value))
            {
                value = string.Empty;
            }

            if(value.Length == Length || Length <= 0)
            {
                return value;
            }

            if (value.Length > Length)
            {
                // 超长截断
                if (IsRightPadded)
                {
                    return value.Substring(0, Length);
                }
                else
                {
                    return value.Substring(value.Length - Length);
                }
            }
            else
            {
                // 过短补长
                if (IsRightPadded)
                {
                    return value.PadRight(Length, PaddingChar);
                }
                else
                {
                    return value.PadLeft(Length, PaddingChar);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="referenceTime"></param>
        /// <param name="autoNumberContext"></param>
        /// <returns></returns>
        protected abstract string EvaluateImpl(IRunningContext runningContext, Edata data, DateTime referenceTime, AutoNumberContext autoNumberContext);

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override SecondaryMetaModelPathSegment CreatePathSegment()
        {
            return SecondaryMetaModelPathSegment.Create(nameof(AutoNumber.Segments), Id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        internal void Initialize(IRunningContext runningContext)
        {
            InitializeImpl(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected virtual void InitializeImpl(IRunningContext runningContext)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            return ToString();
        }
    }
}
