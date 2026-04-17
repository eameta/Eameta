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

namespace Ea.Text
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class SimpleTemplate
    {
        private readonly string original;
        private readonly string variableBegin;
        private readonly string variableEnd;
        private readonly Segment[] segments;

        #region 构造函数

        /// <summary>
        /// 
        /// </summary>
        /// <param name="original"></param>
        /// <param name="variableBegin"></param>
        /// <param name="variableEnd"></param>
        public SimpleTemplate(string original, string variableBegin, string variableEnd)
        {
            this.original = original;
            this.variableBegin = variableBegin;
            this.variableEnd = variableEnd;

            if (original == null)
            {
                return;
            }

            List<Segment> segmentList = new List<Segment>();
            int originalLength = original.Length;
            ParsePhase parsePhase = ParsePhase.Text;
            char[] variableBeginChars = variableBegin.ToCharArray(),
                     variableEndChars = variableEnd.ToCharArray();
            int phaseIndex = 0,
                 variableBeginLength = variableBeginChars.Length,
                 variableEndLength = variableEndChars.Length;
            char variableBeginFirstChar = variableBeginChars[0],
                  variableEndFirstChar = variableEndChars[0];
            char[] buffer = new char[originalLength];
            int bufferIndex = 0;
            for (int i = 0; i < originalLength; i++)
            {
                char chr = original[i];
                buffer[bufferIndex++] = chr;
                switch (parsePhase)
                {
                    case ParsePhase.Text:
                        if (chr == variableBeginFirstChar)
                        {
                            if (variableBeginLength == 1)
                            {
                                parsePhase = ParsePhase.Variable;
                                if (bufferIndex > 1)
                                {
                                    segmentList.Add(new PlainSegment(new string(buffer, 0, bufferIndex - 1)));
                                }
                                bufferIndex = 0;
                            }
                            else
                            {
                                parsePhase = ParsePhase.VariableBegin;
                                phaseIndex = 1;
                            }
                        }
                        break;

                    case ParsePhase.VariableBegin:
                        if (chr == variableBeginChars[phaseIndex])
                        {
                            phaseIndex++;
                            if (phaseIndex == variableBeginLength)
                            {
                                parsePhase = ParsePhase.Variable;
                                if (bufferIndex > variableBeginLength)
                                {
                                    segmentList.Add(new PlainSegment(new string(buffer, 0, bufferIndex - variableBeginLength)));
                                }
                                bufferIndex = 0;
                            }
                        }
                        else if (chr == variableBeginFirstChar)
                        {
                            parsePhase = ParsePhase.VariableBegin;
                            phaseIndex = 1;
                        }
                        else
                        {
                            parsePhase = ParsePhase.Text;
                        }
                        break;

                    case ParsePhase.Variable:
                        if (chr == variableEndFirstChar)
                        {
                            if (variableEndLength == 1)
                            {
                                parsePhase = ParsePhase.Text;
                                // 变量结束
                                if (bufferIndex > 1)
                                {
                                    string variableName = new string(buffer, 0, bufferIndex - 1);
                                    segmentList.Add(new VariableSegment(variableName));
                                }
                                bufferIndex = 0;
                            }
                            else
                            {
                                parsePhase = ParsePhase.VariableEnd;
                                phaseIndex = 1;
                            }
                        }
                        else
                        {
                            phaseIndex++;
                        }
                        break;

                    case ParsePhase.VariableEnd:
                        if (chr == variableEndChars[phaseIndex])
                        {
                            phaseIndex++;
                            if (phaseIndex == variableEndLength)
                            {
                                parsePhase = ParsePhase.Text;
                                // 变量结束
                                if (bufferIndex > variableEndLength)
                                {
                                    string variableName = new string(buffer, 0, bufferIndex - variableEndLength);
                                    segmentList.Add(new VariableSegment(variableName));
                                }
                                bufferIndex = 0;
                            }
                        }
                        else if (chr == variableEndFirstChar)
                        {
                            parsePhase = ParsePhase.VariableEnd;
                            phaseIndex = 1;
                        }
                        else
                        {
                            parsePhase = ParsePhase.Variable;
                        }
                        break;
                }
            }

            // 最后的片段
            switch (parsePhase)
            {
                case ParsePhase.Text:
                    if (bufferIndex > 0)
                    {
                        segmentList.Add(new PlainSegment(new string(buffer, 0, bufferIndex)));
                    }
                    break;

                    //case ParsePhase.VariableBegin:

            }

            segments = segmentList.ToArray();
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public String Evaluate(IDictionary<string, string> keyValues)
        {
            ArgumentValidation.CheckNull("keyValues", keyValues);

            if (string.IsNullOrEmpty(original))
            {
                return original;
            }

            StringBuilder builder = new StringBuilder(original.Length);
            foreach(Segment segment in segments)
            {
                segment.EvaluateTo(builder, keyValues);
            }
            return builder.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Inspect()
        {
            StringBuilder builder = new StringBuilder();
            foreach(Segment segment in segments)
            {
                builder.Append(segment.Inspect()).Append("/");
            }
            return builder.ToString();
        }

        #region 内嵌类 - 片段

        /// <summary>
        /// 
        /// </summary>
        private enum ParsePhase
        {
            Text,
            VariableBegin,
            Variable,
            VariableEnd
        }

        /// <summary>
        /// 
        /// </summary>
        private abstract class Segment
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="keyValues"></param>
            public abstract void EvaluateTo(StringBuilder builder, IDictionary<string, string> keyValues);

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public abstract string Inspect();
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class PlainSegment: Segment
        {
            private readonly string text;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="text"></param>
            public PlainSegment(string text)
            {
                this.text = text;
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="keyValues"></param>
            public override void EvaluateTo(StringBuilder builder, IDictionary<string, string> keyValues)
            {
                builder.Append(text);
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public override string Inspect()
            {
                return text;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class VariableSegment: Segment
        {
            private readonly string name;

            public VariableSegment(string name)
            {
                this.name = name;
            }

            /// <summary>
            /// 变量名
            /// </summary>
            public string Name
            {
                get { return name; }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <param name="builder"></param>
            /// <param name="keyValues"></param>
            public override void EvaluateTo(StringBuilder builder, IDictionary<string, string> keyValues)
            {
                string value;
                if (keyValues.TryGetValue(Name, out value))
                {
                    builder.Append(value);
                }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            public override string Inspect()
            {
                return "${" + name + "}";
            }
        }

        #endregion
    }
}
