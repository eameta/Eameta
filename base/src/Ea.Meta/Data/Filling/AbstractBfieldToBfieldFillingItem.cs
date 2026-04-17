using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Xml;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractBfieldToBfieldFillingItem : AbstractEdataToBfieldFillingItem
    {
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
        [XmlIgnore]
        public Bfield SourceBfield
        {
            get;
            private set;
        }

        /// <summary>
        /// 字段装填模式
        /// </summary>
        public Comb BfieldFillingId
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            SourceBfield = SourceBentity.Get(SourceBfieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="sourceFieldBits"></param>
        /// <param name="expressionResource"></param>
        /// <param name="sourcePrefix"></param>
        protected override void MergeSourceFieldBits(IRunningContext runningContext, JoinFieldBits sourceFieldBits, ExpressionResource expressionResource, string sourcePrefix)
        {
            base.MergeSourceFieldBits(runningContext, sourceFieldBits, expressionResource, sourcePrefix);
            if (SourceJoinSequence != null && sourcePrefix == SourceSourcePrefix)
            {
                foreach(EntityField field in SourceBfield.EntityFields)
                {
                    sourceFieldBits.Add(new JoinField(SourceJoinSequence, field));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningDisplayName(IRunningContext runningContext)
        {
            if (string.IsNullOrEmpty(ModelComment))
            {
                return $"{GetSourceDesigningDisplayName(runningContext)}.{SourceBfield.DisplayName.Get(runningContext)} → {TargetBfield.DisplayName.Get(runningContext)}";
            }
            else
            {
                return $"{ModelComment} | {GetSourceDesigningDisplayName(runningContext)}.{SourceBfield.DisplayName.Get(runningContext)} → {TargetBfield.DisplayName.Get(runningContext)}";
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            return $"{GetSourceDesigningPrompt(runningContext)}.{SourceBfield.GetDesigningDisplayName(runningContext)} → {TargetBfield.GetDesigningDisplayName(runningContext)}";
        }
    }
}
