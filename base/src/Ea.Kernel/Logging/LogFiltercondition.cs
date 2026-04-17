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

using Ea.PlainSerialization;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Logging
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class LogFiltercondition: AbstractLogFiltercondition
    {
        /// <summary>
        /// 
        /// </summary>
        public bool DebugLevel
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        public bool InfoLevel
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        public bool WarnLevel
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        public bool ErrorLevel
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        public bool FatalLevel
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        public Comb Performance
        {
            get;
            set;
        }

        /// <summary>
        /// 摘要
        /// </summary>
        public string Brief
        {
            get;
            set;
        }

        #region 简单序列化器

        /// <summary>
        /// 
        /// </summary>
        sealed class PlainSerializer : AbstractPlainSerializer<LogFiltercondition>
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"> </param>
            /// <param name="value"></param>
            /// <returns></returns>
            protected override string Serialize(Kernel kernel, LogFiltercondition value)
            {
                string[] args = new string[6];
                args[0] = kernel.Plain.Serialize(value.GetLevels());
                args[1] = value.Brief;
                args[2] = Plain.Serialize(value.CurrentRun);
                args[3] = Plain.Serialize(value.Performance);
                args[4] = Plain.Serialize(value.TraceId);
                args[5] = value.BackupName;
                return Plain.Serialize(args);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="kernel"></param>
            /// <param name="text"></param>
            /// <returns></returns>
            protected override LogFiltercondition Deserialize(Kernel kernel, string text)
            {
                string[] args = Plain.DeserializeStringArray(text);
                LogFiltercondition condition = new LogFiltercondition();
                condition.SetLevels(kernel.Plain.Deserialize<LogLevel[]>(args[0]));
                condition.Brief = args[1];
                condition.CurrentRun = Plain.DeserializeBoolean(args[2]);
                condition.Performance = Plain.DeserializeComb(args[3]);
                condition.TraceId = Plain.DeserializeComb(args[4]);
                condition.BackupName = args[5];
                return condition;
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool IsAllLevel()
        {
            return DebugLevel && InfoLevel && WarnLevel && ErrorLevel && FatalLevel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        public void SetAllLevels(bool value)
        {
            DebugLevel = InfoLevel = WarnLevel = ErrorLevel = FatalLevel = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="levels"></param>
        public void SetLevels(params LogLevel[] levels)
        {
            foreach(LogLevel level in levels)
            {
                switch(level)
                {
                    case LogLevel.DEBUG:
                        DebugLevel = true;
                        break;

                    case LogLevel.INFO:
                        InfoLevel = true;
                        break;

                    case LogLevel.WARN:
                        WarnLevel = true;
                        break;

                    case LogLevel.ERROR:
                        ErrorLevel = true;
                        break;

                    case LogLevel.FATAL:
                        FatalLevel = true;
                        break;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public LogLevel[] GetLevels()
        {
            LogLevel[] levels = new LogLevel[5];
            int index = 0;
            if(DebugLevel)
            {
                levels[index++] = LogLevel.DEBUG;
            }
            if(InfoLevel)
            {
                levels[index++] = LogLevel.INFO;
            }
            if(WarnLevel)
            {
                levels[index++] = LogLevel.WARN;
            }
            if(ErrorLevel)
            {
                levels[index++] = LogLevel.ERROR;
            }
            if (FatalLevel)
            {
                levels[index++] = LogLevel.FATAL;
            }
            Array.Resize(ref levels, index);
            return levels;
        }
    }
}
