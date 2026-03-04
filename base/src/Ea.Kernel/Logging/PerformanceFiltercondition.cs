using Ea.PlainSerialization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class PerformanceFiltercondition: AbstractLogFiltercondition
    {
        /// <summary>
        /// 
        /// </summary>
        public string Comment
        {
            get;
            set;
        }

        #region 简单序列化器

        /// <summary>
        /// 
        /// </summary>
        sealed class PlainSerializer : AbstractPlainSerializer<PerformanceFiltercondition>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, PerformanceFiltercondition value)
            {
                string[] args = new string[4];
                args[0] = value.Comment;
                args[1] = Plain.Serialize(value.CurrentRun);
                args[2] = Plain.Serialize(value.TraceId);
                args[3] = value.BackupName;
                return Plain.Serialize(args);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override PerformanceFiltercondition Deserialize(Kernel kernel, string text)
            {
                string[] args = Plain.DeserializeStringArray(text);
                PerformanceFiltercondition condition = new PerformanceFiltercondition();
                condition.Comment = args[0];
                condition.CurrentRun = Plain.DeserializeBoolean(args[1]);
                condition.TraceId = Plain.DeserializeComb(args[2]);
                condition.BackupName = args[3];
                return condition;
            }
        }

        #endregion
    }
}
