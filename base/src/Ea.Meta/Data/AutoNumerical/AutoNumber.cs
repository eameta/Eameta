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

using Ea.Collections;
using Ea.Data.Expressive;
using Ea.Data.Primitive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace Ea.Data.AutoNumerical
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("410f7003-a9ed-4774-a850-06cbe314110f")] //03700f41eda97447a85006cbe314110f
    public sealed class AutoNumber: PrimaryMetaModel
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = @"Data\AutoNumber";

        private static readonly Regex Regex = new Regex(@"(\{\{|\{yyyy\}|\{yy\}|\{MM\}|\{dd\}|\{HH\}|\{mm\}|\{ss\}|\{n{1,20}\})", RegexOptions.Compiled);

        /// <summary>
        /// 默认步长
        /// </summary>
        private const int DEFAULT_STEP = 10;

        private AutoNumberSegmentCollection segments;
        private DateTimePrecise? dateTimePrecise;
        private int step = DEFAULT_STEP;

        private AutoNumberContextManager contextManager;

        /// <summary>
        /// 
        /// </summary>
        public AutoNumber()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bfield"></param>
        internal AutoNumber(AutoNumberBfield bfield)
        {
            EntityName = bfield.Parent.EntityName;
            BfieldName = bfield.Name;
            Bfield = bfield;
            contextManager = new AutoNumberContextManager(this);

            if (String.IsNullOrEmpty(bfield.Pattern))
            {
                return;
            }

            string[] segmentStrings = Regex.Split(bfield.Pattern.Trim());
            foreach (string segmentString in segmentStrings)
            {
                if (String.IsNullOrEmpty(segmentString))
                {
                    continue;
                }

                AutoNumberSegment segment;
                switch (segmentString)
                {
                    case "{yyyy}":
                        segment = new AutoNumberYearSegment() { IsShort = false };
                        break;

                    case "{yy}":
                        segment = new AutoNumberYearSegment() { IsShort = true };
                        break;

                    case "{MM}":
                        segment = new AutoNumberMonthSegment();
                        break;

                    case "{dd}":
                        segment = new AutoNumberDaySegment();
                        break;

                    case "{HH}":
                        segment = new AutoNumberHourSegment();
                        break;

                    case "{mm}":
                        segment = new AutoNumberMinuteSegment();
                        break;

                    case "{ss}":
                        segment = new AutoNumberSecondSegment();
                        break;

                    default:
                        if (segmentString.StartsWith("{n"))
                        {
                            segment = new AutoNumberCountingSegment() { Length = segmentString.Length - 2 };
                        }
                        else
                        {
                            segment = new AutoNumberTextSegment() { Text = segmentString };
                        }
                        break;
                }
                segment.Id = Comb.NewComb();
                segment.IsCountingReference = true;
                Segments.Add(segment);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public string EntityName
        {
            get;
            set;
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
        /// 自动编号字段
        /// </summary>
        public AutoNumberBfield Bfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 参考时间字段名
        /// </summary>
        [XmlIgnoreValue("")]
        public string ReferenceTimeBfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 步长
        /// </summary>
        [XmlIgnoreValue(DEFAULT_STEP)]
        public int Step
        {
            get { return step; }
            set { step = Math.Min(Math.Max(1, value), 500); }
        }

        /// <summary>
        /// 
        /// </summary>
        public AbstractDateTimeBfield ReferenceTimeBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public JoinEntityFieldBits DependEntityFieldBits
        {
            get;
            private set;
        }

        /// <summary>
        /// 
        /// </summary>
        public AutoNumberSegmentCollection Segments
        {
            get { return segments??= new AutoNumberSegmentCollection(this); }
        }

        /// <summary>
        /// 
        /// </summary>
        public int Length
        {
            get;
            private set;
        }

        /// <summary>
        /// 参考日期时间精度
        /// </summary>
        public DateTimePrecise? DateTimePrecise
        {
            get { return dateTimePrecise; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private DateTime GetReferenceTime(IRunningContext runningContext, Edata data)
        {
            return ReferenceTimeBfield == null ? runningContext.StartingTime : data.GetDateTime(ReferenceTimeBfield.EntityFieldName);
        }

        /// <summary>
        /// 估值计算
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public string Evaluate(IRunningContext runningContext, Edata data)
        {
            DateTime referenceTime = GetReferenceTime(runningContext, data);
            string countingReference = EvaluateCountingReferanceImpl(runningContext, data, referenceTime);
            AutoNumberContext autoNumberContext = contextManager.GetContext(runningContext, countingReference, referenceTime);

            StringBuilder builder = new StringBuilder(Length);
            foreach (AutoNumberSegment segment in Segments)
            {
                builder.Append(segment.Evaluate(runningContext, data, referenceTime, autoNumberContext));
            }
            return builder.ToString();
        }

        /// <summary>
        /// 估值计数参考，用于计数器当前值的存储主键
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal string EvaluateCountingReferance(IRunningContext runningContext, Edata data)
        {
            return EvaluateCountingReferanceImpl(runningContext, data, GetReferenceTime(runningContext, data));
        }

        /// <summary>
        /// 估值计数参考，用于计数器当前值的存储主键
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <param name="referenceTime"></param>
        /// <returns></returns>
        private string EvaluateCountingReferanceImpl(IRunningContext runningContext, Edata data, DateTime referenceTime)
        {
            StringBuilder builder = new StringBuilder(Length);
            foreach (AutoNumberSegment segment in Segments)
            {
                builder.Append(segment.EvaluateCountingReferance(runningContext, data, referenceTime, '_'));
            }
            return builder.ToString();
        }

        #region 初始化

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            Bentity bentity = runningContext.Service<IBentityService>().Get(EntityName);
            Bfield = bentity.Fields.Get<AutoNumberBfield>(BfieldName);
            DependEntityFieldBits = new JoinEntityFieldBits(new JoinSequence(bentity.Entity));

            if (!String.IsNullOrEmpty(ReferenceTimeBfieldName))
            {
                ReferenceTimeBfield = bentity.Fields.Get<AbstractDateTimeBfield>(ReferenceTimeBfieldName);
                DependEntityFieldBits.AddRange(ReferenceTimeBfield.EntityFields);
            }
            else
            {
                // 考虑依赖Id，因为Id仅在新增时出现
                if (bentity.IdBfield != null)
                {
                    DependEntityFieldBits.AddRange(bentity.IdBfield.EntityFields);
                }
            }

            int length = 0;
            foreach(AutoNumberSegment segment in Segments)
            {
                length += segment.Length;
                if (segment.IsCountingReference)
                {
                    AbstractAutoNumberDateTimeSegment dateTimeSegment = segment as AbstractAutoNumberDateTimeSegment;
                    if (dateTimeSegment != null)
                    {
                        if (DateTimePrecise == null || DateTimePrecise.Value < dateTimeSegment.Precise)
                        {
                            dateTimePrecise = dateTimeSegment.Precise;
                        }
                    }
                }
                segment.Initialize(runningContext);

                // 获取表达式片段的依赖字段
            }
            Length = length;

            contextManager = new AutoNumberContextManager(this);
        }

        #endregion

        /// <summary>
        /// 获取指定参考时间对应的最大参考时间
        /// </summary>
        /// <param name="referenceTime"></param>
        /// <returns></returns>
        internal DateTime GetMaxReferenceTime(DateTime referenceTime)
        {
            if (!DateTimePrecise.HasValue)
            {
                return DateTimeType.Default.MaxValue;
            }
            return DateTimeUtil.GetPreciseMaxLimit(referenceTime, DateTimePrecise.Value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, EntityName, BfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();
            foreach (AutoNumberSegment segment in Segments)
            {
                builder.Append(segment.ToString());
            }
            return builder.ToString();
        }

        #region 排序

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public static Comparison<AutoNumber> CreateComparison(IRunningContext runningContext)
        {
            return CompareUtil.CreateComparison<AutoNumber>(runningContext, Compare);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="item1"></param>
        /// <param name="item2"></param>
        /// <returns></returns>
        public static int Compare(IRunningContext runningContext, AutoNumber item1, AutoNumber item2)
        {
            int result = Data.Bfield.Compare(runningContext, item1.Bfield, item2.Bfield);
            if (result != 0)
            {
                return result;
            }
            return string.Compare(item1.MetaPath, item2.MetaPath, true, CultureInfo.InvariantCulture);
        }

        #endregion
    }
}
