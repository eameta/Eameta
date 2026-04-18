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

using Ea.Text;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

/* Originally written in 'C', this code has been converted to the C# language.
 * The author's copyright message is reproduced below.
 * All modifications from the original to C# are placed in the public domain.
 */

/* jsmin.c
    2007-05-22

Copyright (c) 2002 Douglas Crockford  (www.crockford.com)

Permission is hereby granted, free of charge, to any person obtaining a copy of
this software and associated documentation files (the "Software"), to deal in
the Software without restriction, including without limitation the rights to
use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies
of the Software, and to permit persons to whom the Software is furnished to do
so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

The Software shall be used for Good, not Evil.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

namespace Ea.Web.Script
{
    /// <summary>
    /// Javascript压缩器
    /// </summary>
    sealed class JsMin
    {
        const int EOF = -1;

        StreamReader sr;
        StreamWriter sw;
        int theA;
        int theB;
        int theLookahead = EOF;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uncompressed"></param>
        /// <returns></returns>
        public static string Minify(string uncompressed)
        {
            if (String.IsNullOrEmpty(uncompressed))
            {
                return uncompressed;
            }

            return SimpleMinifier.Minify(uncompressed);

            /*
            StreamReader reader = new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes(uncompressed)));
            MemoryStream ms = new MemoryStream();
            using (StreamWriter writer = new StreamWriter(ms))
            {
                new JsMin().Minify(reader, writer);
            }
            return Encoding.UTF8.GetString(ms.ToArray());
            */
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <param name="output"></param>
        public void Minify(StreamReader input, StreamWriter output)
        {
            sr = input;
            sw = output;
            Jsmin();
        }

        /* jsmin -- Copy the input to the output, deleting the characters which are
                  insignificant to JavaScript. Comments will be removed. Tabs will be
                  replaced with spaces. Carriage returns will be replaced with linefeeds.
                  Most spaces and linefeeds will be removed.
        */
        void Jsmin()
        {
            theA = '\n';
            Action(3);
            while (theA != EOF)
            {
                switch (theA)
                {
                    case ' ':
                        Action(IsAlphanum(theB) ? 1 : 2);
                        break;
                    case '\n':
                        {
                            switch (theB)
                            {
                                case '{':
                                case '[':
                                case '(':
                                case '+':
                                case '-':
                                    {
                                        Action(1);
                                        break;
                                    }
                                case ' ':
                                    {
                                        Action(3);
                                        break;
                                    }
                                default:
                                    {
                                        Action(IsAlphanum(theB) ? 1 : 2);
                                        break;
                                    }
                            }
                            break;
                        }
                    default:
                        {
                            switch (theB)
                            {
                                case ' ':
                                    {
                                        if (IsAlphanum(theA))
                                        {
                                            Action(1);
                                            break;
                                        }
                                        Action(3);
                                        break;
                                    }
                                case '\n':
                                    {
                                        switch (theA)
                                        {
                                            case '}':
                                            case ']':
                                            case ')':
                                            case '+':
                                            case '-':
                                            case '"':
                                            case '\'':
                                                {
                                                    Action(1);
                                                    break;
                                                }
                                            default:
                                                {
                                                    Action(IsAlphanum(theA) ? 1 : 3);
                                                    break;
                                                }
                                        }
                                        break;
                                    }
                                default:
                                    {
                                        Action(1);
                                        break;
                                    }
                            }
                            break;
                        }
                }
            }
        }
        /* action -- do something! What you do is determined by the argument:
                  1    Output A. Copy B to A. Get the next B.
                  2    Copy B to A. Get the next B. (Delete A).
                  3    Get the next B. (Delete B).
            action treats a string as a single character. Wow!
            action recognizes a regular expression if it is preceded by ( or , or =.
        */
        void Action(int d)
        {
            if (d <= 1)
            {
                Put(theA);
            }
            if (d <= 2)
            {
                theA = theB;
                if (theA == '\'' || theA == '"')
                {
                    for (; ; )
                    {
                        Put(theA);
                        theA = Get();
                        if (theA == theB)
                        {
                            break;
                        }
                        if (theA == '\n' || theA == '\r' || theA == EOF)
                        {
                            throw new Exception(string.Format("Error: JSMIN unterminated string literal: {0}\n", theA));
                        }
                        if (theA == '\\')
                        {
                            Put(theA);
                            theA = Get();
                        }
                    }
                }
            }
            if (d <= 3)
            {
                theB = Next();
                if (theB == '/' && (theA == '(' || theA == ',' || theA == '=' ||
                                          theA == '[' || theA == '!' || theA == ':' ||
                                          theA == '&' || theA == '|' || theA == '?' ||
                                          theA == '{' || theA == '}' || theA == ';' ||
                                          theA == '\n'))
                {
                    Put(theA);
                    Put(theB);
                    for (; ; )
                    {
                        theA = Get();
                        if (theA == '/')
                        {
                            break;
                        }
                        if (theA == '\\')
                        {
                            Put(theA);
                            theA = Get();
                        }
                        else if (theA <= '\n')
                        {
                            throw new Exception(string.Format("Error: JSMIN unterminated Regular Expression literal : {0}.\n", theA));
                        }
                        Put(theA);
                    }
                    theB = Next();
                }
            }
        }
        /* next -- get the next character, excluding comments. peek() is used to see
                  if a '/' is followed by a '/' or '*'.
        */
        int Next()
        {
            int c = Get();
            if (c == '/')
            {
                switch (Peek())
                {
                    case '/':
                        {
                            for (; ; )
                            {
                                c = Get();
                                if (c <= '\n')
                                {
                                    return c;
                                }
                            }
                        }
                    case '*':
                        {
                            Get();
                            for (; ; )
                            {
                                switch (Get())
                                {
                                    case '*':
                                        {
                                            if (Peek() == '/')
                                            {
                                                Get();
                                                return ' ';
                                            }
                                            break;
                                        }
                                    case EOF:
                                        {
                                            throw new Exception("Error: JSMIN Unterminated comment.\n");
                                        }
                                }
                            }
                        }
                    default:
                        {
                            return c;
                        }
                }
            }
            return c;
        }
        /* peek -- get the next character without getting it.
        */
        int Peek()
        {
            theLookahead = Get();
            return theLookahead;
        }
        /* get -- return the next character from stdin. Watch out for lookahead. If
                  the character is a control character, translate it to a space or
                  linefeed.
        */
        int Get()
        {
            int c = theLookahead;
            theLookahead = EOF;
            if (c == EOF)
            {
                c = sr.Read();
            }
            if (c >= ' ' || c == '\n' || c == EOF)
            {
                return c;
            }
            if (c == '\r')
            {
                return '\n';
            }
            return ' ';
        }
        void Put(int c)
        {
            sw.Write((char)c);
        }
        /* isAlphanum -- return true if the character is a letter, digit, underscore,
                  dollar sign, or non-ASCII character.
        */
        static bool IsAlphanum(int c)
        {
            return ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') ||
                 (c >= 'A' && c <= 'Z') || c == '_' || c == '$' || c == '\\' ||
                 c > 126);
        }
    }
}