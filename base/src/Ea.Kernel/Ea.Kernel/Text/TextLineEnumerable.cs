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
