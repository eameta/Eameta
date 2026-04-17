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
using Ea.Properties;

namespace Ea.Expressive
{
    /// <summary>
    /// 变量名（分析后的结果）
    /// </summary>
    public sealed class VariableName
    {
        private readonly string fullName;
        private readonly string sourcePrefix;
        private readonly string joinPrefix;
        private readonly string fieldName;

        private string joinFieldNameCache;

        /// <summary>
        /// 变量名（分析后的结果）
        /// </summary>
        /// <param name="fullName"></param>
        public VariableName(string fullName)
        {
            ArgumentValidation.CheckNull(nameof(fullName), fullName);
            this.fullName = fullName;
            Split(this.fullName, out sourcePrefix, out joinPrefix, out fieldName);
        }

        /// <summary>
        /// 变量名（分析后的结果）
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="fieldName"></param>
        public VariableName(string sourcePrefix, string joinPrefix, string fieldName)
        {
            this.sourcePrefix = sourcePrefix;
            this.joinPrefix = joinPrefix;
            this.fieldName = fieldName;
            fullName = Build(sourcePrefix, joinPrefix, fieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        public string FullName
        {
            get { return fullName; }
        }

        /// <summary>
        /// 
        /// </summary>
        public string SourcePrefix
        {
            get { return sourcePrefix ?? String.Empty; }
        }

        /// <summary>
        /// 关系前缀
        /// </summary>
        public string JoinPrefix
        {
            get { return joinPrefix ?? String.Empty; }
        }

        /// <summary>
        /// 实体字段名
        /// </summary>
        public string FieldName
        {
            get { return fieldName; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public bool Equals(string sourcePrefix, string joinPrefix, string fieldName)
        {
            return SourcePrefix == (sourcePrefix ?? string.Empty)
                && JoinPrefix == (joinPrefix ?? string.Empty)
                && FieldName == (fieldName ?? string.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetJoinFieldName()
        {
            return joinFieldNameCache ?? (joinFieldNameCache = new VariableName(null, JoinPrefix, FieldName).ToString());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public VariableName ChangeSourcePrefix(string value)
        {
            return new VariableName(value, JoinPrefix, FieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public VariableExpression CreateVariable()
        {
            return new VariableExpression(Build(sourcePrefix, joinPrefix, fieldName));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return fullName;
        }

        #region 工具方法

        /// <summary>
        /// 
        /// </summary>
        /// <param name="variableNameString"></param>
        /// <returns></returns>
        public static VariableExpression CreateVariable(string variableNameString)
        {
            return new VariableName(variableNameString).CreateVariable();
        }

        /// <summary>
        /// 组装变量前缀（包括数据源前缀和关系前缀）
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <returns></returns>
        public static string BuildVariablePrefix(string sourcePrefix, string joinPrefix)
        {
            if (String.IsNullOrEmpty(sourcePrefix))
            {
                return String.IsNullOrEmpty(joinPrefix) ? String.Empty : String.Concat(VariableExpression.JOIN_PREFIX_BEGIN, joinPrefix, VariableExpression.JOIN_PREFIX_END);
            }
            return string.IsNullOrEmpty(joinPrefix) ? sourcePrefix : String.Concat(sourcePrefix, VariableExpression.JOIN_PREFIX_BEGIN, joinPrefix, VariableExpression.JOIN_PREFIX_END);
        }

        /// <summary>
        /// 组装变量名
        /// </summary>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public static string Build(string sourcePrefix, string joinPrefix, string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);

            string variablePrefix = BuildVariablePrefix(sourcePrefix, joinPrefix);
            if (String.IsNullOrEmpty(variablePrefix))
            {
                return fieldName;
            }

            // 处理关系前缀为空的情况
            return String.IsNullOrEmpty(joinPrefix) ? String.Concat(variablePrefix, VariableExpression.SOURCE_PREFIX_DIVIDER, fieldName) : String.Concat(variablePrefix, fieldName);
        }

        /// <summary>
        /// 组装变量名
        /// </summary>
        /// <param name="variablePrefix"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public static string BuildByVariablePrefix(string variablePrefix, string fieldName)
        {
            ArgumentValidation.CheckNull(nameof(fieldName), fieldName);

            if (String.IsNullOrEmpty(variablePrefix))
            {
                return fieldName;
            }

            // 处理关系前缀为空的情况
            if (variablePrefix[variablePrefix.Length - 1] != VariableExpression.JOIN_PREFIX_END_CHAR)
            {
                return string.Concat(variablePrefix, VariableExpression.SOURCE_PREFIX_DIVIDER, fieldName);
            }

            return String.Concat(variablePrefix, fieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="expression"></param>
        /// <param name="variableName"></param>
        /// <returns></returns>
        public static bool TryParse(Expression expression, out VariableName variableName)
        {
            VariableExpression variableExpression = expression as VariableExpression;
            if (variableExpression != null)
            {
                variableName = variableExpression.VariableName;
                return true;
            }

            variableName = null;
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="part1"></param>
        /// <param name="part2"></param>
        /// <returns></returns>
        public static string BuildSourcePrefix(string part1, string part2)
        {
            if (String.IsNullOrEmpty(part1))
            {
                return part2;
            }
            else
            {
                return string.Join(Formatter.DOT, part1, part2);
            }
        }

        #region 分割变量名为数据源前缀、关系前缀和项名

        /// <summary>
        /// 分割变量名为数据源前缀、关系前缀和项名
        /// </summary>
        /// <param name="variableName">变量名</param>
        /// <param name="sourcePrefix">数据源前缀</param>
        /// <param name="joinPrefix">关联前缀</param>
        /// <param name="fieldName">字段名</param>
        public static void Split(string variableName, out string sourcePrefix, out string joinPrefix, out string fieldName)
        {
            ArgumentValidation.CheckEmpty(variableName, nameof(variableName));

            sourcePrefix = String.Empty;
            joinPrefix = String.Empty;

            // 查找[的位置
            int bracketIndex = variableName.IndexOf(VariableExpression.JOIN_PREFIX_BEGIN_CHAR);
            if (bracketIndex < 0)
            {
                // 找不到时查找:的位置，[和:都可以用于分隔数据源前缀
                int colonIndex = variableName.IndexOf(VariableExpression.SOURCE_PREFIX_DIVIDER_CHAR);
                if (colonIndex < 0)
                {
                    // 形如xxxx的，只有项名
                    fieldName = variableName;
                }
                else
                {
                    // 形如xxxx:yyyy的，只有数据源前缀和项名
                    sourcePrefix = variableName.Substring(0, colonIndex);
                    fieldName = variableName.Substring(colonIndex + 1);
                }
            }
            else
            {
                // 查找关系前缀结束分隔符]
                int endBracketIndex = variableName.IndexOf(VariableExpression.JOIN_PREFIX_END_CHAR);
                if (endBracketIndex < 0)
                {
                    throw new ArgumentException(Formatter.String(Resources.Ex_Ea_Expressive_VariableExpression_Split_VariableNameBadFormat, variableName), "variableName");
                }

                // 形如[xxxx]yyyy或者xxxx[rrrr]yyyy的，完全格式的变量
                if (variableName[0] != VariableExpression.JOIN_PREFIX_BEGIN_CHAR)
                {
                    sourcePrefix = variableName.Substring(0, bracketIndex);
                }
                joinPrefix = variableName.Substring(bracketIndex + 1, endBracketIndex - bracketIndex - 1);
                fieldName = variableName.Substring(endBracketIndex + 1);
            }
        }

        /// <summary>
        /// 分割变量前缀为数据源前缀和关系前缀
        /// </summary>
        /// <param name="variablePrefix"></param>
        /// <param name="sourcePrefix"></param>
        /// <param name="joinPrefix"></param>
        public static void Split(string variablePrefix, out string sourcePrefix, out string joinPrefix)
        {
            ArgumentValidation.CheckEmpty(variablePrefix, nameof(variablePrefix));

            sourcePrefix = String.Empty;
            joinPrefix = String.Empty;

            if (String.IsNullOrEmpty(variablePrefix))
            {
                return;
            }

            int bracketIndex = variablePrefix.IndexOf(VariableExpression.JOIN_PREFIX_BEGIN_CHAR);
            if (bracketIndex < 0)
            {
                // 形如xxxx的，只有数据源前缀
                sourcePrefix = variablePrefix;
            }
            else
            {
                if (bracketIndex == 0)
                {
                    // 形如[yyyy]的，只有关系前缀
                    joinPrefix = variablePrefix.Substring(1, variablePrefix.Length - 2);
                }
                else
                {
                    // 形如xxxx[yyyy]的，既有数据源前缀，又有关系前缀
                    sourcePrefix = variablePrefix.Substring(0, bracketIndex);
                    joinPrefix = variablePrefix.Substring(bracketIndex + 1, variablePrefix.Length - bracketIndex - 2);
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="variableName"></param>
        /// <param name="joinPrefix"></param>
        /// <param name="fieldName"></param>
        public static void SplitJoinField(string variableName, out string joinPrefix, out string fieldName)
        {
            string sourcePrefix;
            Split(variableName, out sourcePrefix, out joinPrefix, out fieldName);
        }

        #endregion

        #endregion
    }
}