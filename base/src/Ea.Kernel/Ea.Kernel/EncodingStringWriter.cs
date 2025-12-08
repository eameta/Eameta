using System;
using System.IO;
using System.Text;

namespace Ea
{
    /// <summary>
    /// 
    /// </summary>
    public class EncodingStringWriter : StringWriter
    {
        private Encoding encoding;

        /// <summary>
        /// 
        /// </summary>
        public EncodingStringWriter()
            : this( Encoding.UTF8 )
        {
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="encoding"></param>
        public EncodingStringWriter( Encoding encoding )
        {
            this.encoding = encoding;
        }

        /// <summary>
        /// 
        /// </summary>
        public override Encoding Encoding
        {
            get { return encoding; }
        }
    }
}
