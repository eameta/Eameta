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
using System.Diagnostics.SymbolStore;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Ea.Authorization;
using Ea.Logging;
using Ea.Properties;

namespace Ea.Authentication.Configuration
{
    /// <summary>
    /// 密码强度要求
    /// </summary>
    public sealed class PasswordStrength
    {
        /// <summary>
        /// 特殊字符集合
        /// </summary>
        public const string SYMBOLS = " !\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~";
        /// <summary>
        /// 特殊字符集合正则表达式
        /// </summary>
        private const string SYMBOLS_REGEX = "[ !\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~]";

        private readonly AuthenticationConfiguration parent;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="rootNode"></param>
        /// <param name="logger"></param>
        internal PasswordStrength(AuthenticationConfiguration parent, XmlNode rootNode, ILogger logger)
        {
            this.parent = parent;

            if (rootNode == null)
            {
                logger.Info($"Not Found \"{nameof(PasswordStrength)}\" Node.");
                return;
            }

            PreferredPasswordLength = XmlUtil.ReadAttrInt32(rootNode, nameof(PreferredPasswordLength), 0);
            RequiresUpperAndLowerCaseCharacters = XmlUtil.ReadAttrBoolean(rootNode, nameof(RequiresUpperAndLowerCaseCharacters), false);
            MinimumNumericCharacters = XmlUtil.ReadAttrInt32(rootNode, nameof(MinimumNumericCharacters), 0);
            MinimumSymbolCharacters = XmlUtil.ReadAttrInt32(rootNode, nameof(MinimumSymbolCharacters), 0);
            ValidSymbolCharacters = XmlUtil.ReadAttr(rootNode, nameof(ValidSymbolCharacters), null);
        }

        /// <summary>
        /// 密码的最小长度
        /// </summary>
        public int PreferredPasswordLength
        {
            get;
            set;
        }

        /// <summary>
        /// 密码是否需要同时使用大小写字符
        /// </summary>
        public bool RequiresUpperAndLowerCaseCharacters
        {
            get;
            set;
        }

        /// <summary>
        /// 密码所需的数字字符的最少个数
        /// </summary>
        public int MinimumNumericCharacters
        {
            get;
            set;
        }

        /// <summary>
        /// 密码所需的符号字符（不含字母和数字）的最少个数
        /// </summary>
        public int MinimumSymbolCharacters
        {
            get;
            set;
        }

        /// <summary>
        /// 有效的符号字符
        /// </summary>
        public string ValidSymbolCharacters
        {
            get;
            set;
        }

        /// <summary>
        /// 获取规则的友好文本
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        public string[] GetRuleFriendlyText(IRunningContext runningContext)
        {
            List<string> rules = new List<string>();

            // 长度
            if (PreferredPasswordLength > 0)
            {
                rules.Add(string.Format(Resources.TypeRes_Ea_Authentication_Configuration_PasswordStrength_PreferredPasswordLength, PreferredPasswordLength));
            }

            // 同时使用大小写字符
            if (RequiresUpperAndLowerCaseCharacters)
            {
                rules.Add(Resources.TypeRes_Ea_Authentication_Configuration_PasswordStrength_RequiresUpperAndLowerCaseCharacters);
            }

            // 数字字符的最少个数
            if (MinimumNumericCharacters > 0)
            {
                if (MinimumNumericCharacters == 1)
                {
                    rules.Add(Resources.TypeRes_Ea_Authentication_Configuration_PasswordStrength_MinimumNumericCharacters);
                }
                else
                {
                    rules.Add(string.Format(Resources.TypeRes_Ea_Authentication_Configuration_PasswordStrength_MinimumNumericCharactersN, MinimumNumericCharacters));
                }
            }

            // 特殊符号字符的最少个数
            if (MinimumSymbolCharacters > 0)
            {
                if (MinimumSymbolCharacters == 1)
                {
                    rules.Add(Resources.TypeRes_Ea_Authentication_Configuration_PasswordStrength_MinimumSymbolCharacters);
                }
                else
                {
                    rules.Add(string.Format(Resources.TypeRes_Ea_Authentication_Configuration_PasswordStrength_MinimumSymbolCharactersN, MinimumSymbolCharacters));
                }
            }

            // 特殊符号字符范围
            if (!String.IsNullOrEmpty(ValidSymbolCharacters))
            {
                rules.Add(string.Format(Resources.TypeRes_Ea_Authentication_Configuration_PasswordStrength_ValidSymbolCharacters1, ValidSymbolCharacters));
            }

            return rules.ToArray();
        }

        /// <summary>
        /// 检查密码是否符合规则
        /// </summary>
        /// <param name="password"></param>
        /// <param name="errorMsg">错误文本</param>
        /// <returns></returns>
        public bool Check(string password, out string errorMsg)
        {
            ArgumentValidation.CheckNull(nameof(password), password);

            // 长度
            if (PreferredPasswordLength > 0)
            {
                if (password.Length < PreferredPasswordLength)
                {
                    errorMsg = string.Format(Resources.TypeRes_Ea_Authentication_Configuration_PasswordStrength_PreferredPasswordLength, PreferredPasswordLength);
                    return false;
                }
            }

            // 同时使用大小写字符
            if (RequiresUpperAndLowerCaseCharacters)
            {
                if (!Regex.IsMatch(password, "[A-Z]", RegexOptions.Compiled)
                    || !Regex.IsMatch(password, "[a-z]", RegexOptions.Compiled))
                {
                    errorMsg = Resources.TypeRes_Ea_Authentication_Configuration_PasswordStrength_RequiresUpperAndLowerCaseCharacters;
                    return false;
                }
            }

            // 数字字符的最少个数
            if (MinimumNumericCharacters > 0)
            {
                if (Regex.Matches(password, "[0-9]", RegexOptions.Compiled).Count < MinimumNumericCharacters)
                {
                    if (MinimumNumericCharacters == 1)
                    {
                        errorMsg = Resources.TypeRes_Ea_Authentication_Configuration_PasswordStrength_MinimumNumericCharacters;
                    }
                    else
                    {
                        errorMsg = string.Format(Resources.TypeRes_Ea_Authentication_Configuration_PasswordStrength_MinimumNumericCharactersN, MinimumNumericCharacters);
                    }
                    return false;
                }
            }

            // 符号字符的最少个数
            if (MinimumSymbolCharacters > 0)
            {
                if (Regex.Matches(password, SYMBOLS_REGEX, RegexOptions.Compiled).Count < MinimumSymbolCharacters)
                {
                    if (MinimumSymbolCharacters == 1)
                    {
                        errorMsg = Resources.TypeRes_Ea_Authentication_Configuration_PasswordStrength_MinimumSymbolCharacters;
                    }
                    else
                    {
                        errorMsg = string.Format(Resources.TypeRes_Ea_Authentication_Configuration_PasswordStrength_MinimumSymbolCharactersN, MinimumSymbolCharacters);
                    }
                    return false;
                }
            }

            // 特殊符号字符范围
            if (!String.IsNullOrEmpty(ValidSymbolCharacters))
            {
                foreach(Match match in Regex.Matches(password, SYMBOLS_REGEX, RegexOptions.Compiled))
                {
                    if (!ValidSymbolCharacters.Contains(match.Value))
                    {
                        // 符号字符不在范围内
                        errorMsg = string.Format(Resources.TypeRes_Ea_Authentication_Configuration_PasswordStrength_ValidSymbolCharacters, ValidSymbolCharacters);
                        return false;
                    }
                }
            }

            errorMsg = null;
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="parentNode"></param>
        internal void Serialize(IRunningContext runningContext, XmlNode parentNode)
        {
            XmlElement rootNode = XmlUtil.CreateChildElement(parentNode, nameof(PasswordStrength));
            if (PreferredPasswordLength > 0)
            {
                XmlUtil.SetAttribute(rootNode, nameof(PreferredPasswordLength), PreferredPasswordLength.ToString());
            }
            if (RequiresUpperAndLowerCaseCharacters)
            {
                XmlUtil.SetAttribute(rootNode, nameof(RequiresUpperAndLowerCaseCharacters), Plain.Serialize(RequiresUpperAndLowerCaseCharacters));
            }
            if (MinimumNumericCharacters > 0)
            {
                XmlUtil.SetAttribute(rootNode, nameof(MinimumNumericCharacters), MinimumNumericCharacters.ToString());
            }
            if (MinimumSymbolCharacters > 0)
            {
                XmlUtil.SetAttribute(rootNode, nameof(MinimumSymbolCharacters), MinimumSymbolCharacters.ToString());
            }
            if (!string.IsNullOrEmpty(ValidSymbolCharacters))
            {
                XmlUtil.SetAttribute(rootNode, nameof(ValidSymbolCharacters), ValidSymbolCharacters);
            }
        }
    }
}
