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
using System.IO;
using System.Text;

namespace Ea.Text
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class TextLineEnumerable: IEnumerable<string>
    {
        private readonly string text;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="text"></param>
        public TextLineEnumerable(string text)
        {
            this.text = text;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<string> IEnumerable<string>.GetEnumerator()
        {
            return new Enumerator(text);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return new Enumerator(text);
        }

        /// <summary>
        /// 文本行枚举器
        /// </summary>
        private sealed class Enumerator : IEnumerator<string>
        {
            private readonly string text;
            private string currentLine;
            private StringReader reader;

            /// <summary>
            /// 
            /// </summary>
            /// <param name="text"></param>
            public Enumerator(string text)
            {
                this.text = text;
                reader = new StringReader(text);
            }

            /// <summary>
            /// 
            /// </summary>
            string IEnumerator<string>.Current
            {
                get { return currentLine; }
            }

            /// <summary>
            /// 
            /// </summary>
            void IDisposable.Dispose()
            {
                currentLine = null;
                reader = null;
            }

            /// <summary>
            /// 
            /// </summary>
            object System.Collections.IEnumerator.Current
            {
                get { return currentLine; }
            }

            /// <summary>
            /// 
            /// </summary>
            /// <returns></returns>
            bool System.Collections.IEnumerator.MoveNext()
            {
                if (reader == null)
                {
                    return false;
                }

                currentLine = reader.ReadLine();
                return currentLine != null;
            }

            /// <summary>
            /// 
            /// </summary>
            void System.Collections.IEnumerator.Reset()
            {
                reader = text == null ? null : new StringReader(text);
            }
        }
    }
}
