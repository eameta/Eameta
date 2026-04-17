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

namespace Ea.Data
{
    /// <summary>
    /// 文本序列串生成器
    /// </summary>
    public sealed class TextSequence
    {
        private readonly int templateChrLength;
        private readonly char[] templateChrs;
        private readonly char templateZero;
        private readonly char templateFirst;
        private readonly char templateEnd;
        private readonly Dictionary<char, int> orindals;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="chrs"></param>
        public TextSequence(string chrs)
        {
            ArgumentValidation.CheckNull("chrs", chrs);
            templateChrs = chrs.ToCharArray();
            orindals = new Dictionary<char, int>();
            for(int i = 0; i < templateChrs.Length; i++)
            {
                orindals.Add(templateChrs[i], i);
            }

            templateChrLength = templateChrs.Length;
            templateZero = templateChrs[0];
            templateFirst = templateChrs[1];
            templateEnd = templateChrs[templateChrLength - 1];
        }

        /// <summary>
        /// 
        /// </summary>
        public char TemplateZero
        {
            get { return templateZero; }
        }

        #region 获取给定文本的上一文本

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public string Previous(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            char[] chrs = text.ToCharArray();
            return Previous(chrs, chrs.Length - 1) ? new string(chrs) : new string(chrs, 1, chrs.Length - 1);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="chrs"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        private bool Previous(IList<char> chrs, int index)
        {
            char chr = chrs[index];
            int previousPosition = GetPosition(chr) - 1;
            if (previousPosition >= 0)
            {
                chrs[index] = templateChrs[previousPosition];
                return true;
            }

            chrs[index] = templateEnd;
            return index > 0 && Previous(chrs, index - 1);
        }

        #endregion

        #region 获取给定文本的下一文本

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public string Next(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            char[] chrs = text.ToCharArray();
            return Next(chrs, chrs.Length - 1) ? new string(chrs) : string.Concat(templateFirst, new string(chrs));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="chrs"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        private bool Next(IList<char> chrs, int index)
        {
            char chr = chrs[index];
            int nextPosition = GetPosition(chr) + 1;
            if (nextPosition < templateChrLength)
            {
                chrs[index] = templateChrs[nextPosition];
                return true;
            }

            chrs[index] = templateZero;
            return index > 0 && Next(chrs, index - 1);
        }

        #endregion

        #region 获取随机文本

        /// <summary>
        /// 获取定长随机文本
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public string Random(int length)
        {
            char[] chars = new char[length];
            Random random = new Random(Comb.NewComb().GetHashCode());
            for (int position = 0; position < length; position++)
            {
                chars[position] = templateChrs[random.Next(templateChrLength)];
            }
            return new string(chars);
        }

        /// <summary>
        /// 获取首字符为字母的定长随机文本
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        public string RandomFirstLetter(int length)
        {
            char[] chars = new char[length];
            Random random = new Random(Comb.NewComb().GetHashCode());
            for (int position = 0; position < length; position++)
            {
                if (position == 0)
                {
                    chars[position] = FindLetter(templateChrs, random.Next(templateChrLength));
                }
                else
                {
                    chars[position] = templateChrs[random.Next(templateChrLength)];
                }
            }
            return new string(chars);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="chars"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        private static char FindLetter(char[] chars, int index)
        {
            int counter = 0,
                 charsLength = chars.Length;
            while(counter < charsLength)
            {
                char chr = chars[index];
                if(char.IsLetter(chr))
                {
                    return chr;
                }

                counter++;
                index++;
                if (index >= charsLength)
                {
                    index = 0;
                }
            }
            throw new CodeException(String.Format("TextSequence template \"{0}\" has not letter.", new string(chars)));
        }

        #endregion

        /// <summary>
        /// 获取当前字符的位置
        /// </summary>
        /// <param name="chr"></param>
        /// <returns></returns>
        private int GetPosition(char chr)
        {
            return orindals[chr];
        }

        /// <summary>
        /// 数字和26个小写字母组成的文本序列
        /// </summary>
        public static readonly TextSequence Char36 = new TextSequence("0123456789abcdefghijklmnopqrstuvwxyz");

        /// <summary>
        /// 数字和26个大写字母组成的文本序列
        /// </summary>
        public static readonly TextSequence UpperChar36 = new TextSequence("0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ");

        /// <summary>
        /// 由数字和大写字母组成的文本序列，去掉了易混淆的字符012IOVZ
        /// </summary>
        public static readonly TextSequence Legibility = new TextSequence("3456789ABCDEFGHJKLMNPQRSTUWXY");
    }
}
