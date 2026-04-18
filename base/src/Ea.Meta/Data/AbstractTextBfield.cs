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
using System.Text.RegularExpressions;
using Ea.Data.Expressive;
using Ea.Data.Primitive;
using Ea.Data.Validating;
using Ea.Expressive;
using Ea.Globalization;
using Ea.ValueRanging;
using Ea.Xml;

namespace Ea.Data
{
    /// <summary>
    /// 
    /// </summary>
    [BfieldDataTypes(typeof(StringType))]
    public abstract class AbstractTextBfield : AbstractFieldBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public const int MAX_LENGTH = 999;
        private MetaMultilingualText regexComment;

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsEmptiable
        {
            get => MinLength <= 0;
            set {}
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue(0)]
        [Int32ValueRange(0, 0, MAX_LENGTH)]
        public int MinLength
        {
            get;
            set;
        }

        /// <summary>
        /// 多行文本
        /// </summary>
        [XmlIgnore]
        public virtual bool IsMultiple
        {
            get => EntityField.IsMultiple();
        }

        /// <summary>
        /// 默认行数
        /// </summary>
        [XmlIgnoreValue(5)]
        public virtual int DefaultRowCount
        {
            get;
            set;
        } = 5;

        /// <summary>
        /// 正则验证
        /// </summary>
        [XmlIgnoreValue("")]
        public string Regex
        {
            get;
            set;
        }

        /// <summary>
        /// 正则验证对象
        /// </summary>
        private Regex RegexObject
        {
            get;
            set;
        }

        /// <summary>
        /// 正则规则注解
        /// </summary>
        public MetaMultilingualText RegexComment
        {
            get { return regexComment ??= new MetaMultilingualText(this, nameof(RegexComment)); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string GetEditTipImpl(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendFormat($"字数上限为{EntityField.DataType.Length}");

            if (MinLength > 0)
            {
                builder.AppendFormat($"，下限为{MinLength}");
            }

            if (RegexObject != null)
            {
                builder.Append("，").Append(RegexComment.Get(runningContext));
            }

            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="silence"></param>
        /// <returns></returns>
        protected override bool ValidateImpl(IRunningContext runningContext, Edata data, bool silence)
        {
            if (!base.ValidateImpl(runningContext, data, silence))
            {
                return false;
            }

            if (MinLength > 0)
            {
                string value = data.GetString(EntityField.Name);
                if (value == null || value.Length < MinLength)
                {
                    if (silence)
                    {
                        return false;
                    }
                    else
                    {
                        throw BentityValidatingException.Create(runningContext, string.Format("字符不能少于{0}个", MinLength), data.DataKey, Name);
                    }
                }

                if (RegexObject != null)
                {
                    if (!RegexObject.IsMatch(value))
                    {
                        if (silence)
                        {
                            return false;
                        }
                        else
                        {
                            throw BentityValidatingException.Create(runningContext, string.Format("文本不符合格式要求：{0}", RegexComment.Get(runningContext) ?? Regex), data.DataKey, Name);
                        }
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="segments"></param>
        protected override void AppendDesignPrompt(IRunningContext runningContext, List<string> segments)
        {
            base.AppendDesignPrompt(runningContext, segments);
            if (MinLength > 0)
            {
                segments.Add(String.Format("长度>{0}", MinLength));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetSampleText(IRunningContext runningContext)
        {
            int length = Math.Min(Math.Max(10, MinLength), EntityField.DataType.Length);
            return new string('#', length);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="queryText"></param>
        /// <returns></returns>
        public Expression CreateLikeCondition(IRunningContext runningContext, string queryText)
        {
            if (String.IsNullOrWhiteSpace(queryText))
            {
                return null;
            }
            return new LikeExpression(EntityFieldName, LikeMatchMode.Any, queryText);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="configurator"></param>
        public override void Initialize(IRunningContext runningContext, BentityConfigurator configurator)
        {
            base.Initialize(runningContext, configurator);

            if (!String.IsNullOrEmpty(Regex))
            {
                RegexObject = new Regex(Regex, RegexOptions.Compiled);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressions"></param>
        protected override void AddCandidateExpressions(IRunningContext runningContext, ICollection<DisplayNamedExpressions> expressions)
        {
            base.AddCandidateExpressions(runningContext, expressions);
            expressions.Add(new DisplayNamedExpressions(StringExpression.Empty));
        }
    }
}