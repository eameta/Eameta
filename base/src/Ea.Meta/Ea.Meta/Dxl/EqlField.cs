using Ea.Data;
using Ea.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Ea.Dxl
{
    /// <summary>
    /// Api查询字段
    /// </summary>
    public sealed class EqlField
    {
        /// <summary>
        /// 
        /// </summary>
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string Format
        {
            get;
            set;
        }

        /// <summary>
        /// 是否呈现为简单形式
        /// </summary>
        internal bool IsPlain
        {
            get { return String.IsNullOrEmpty(Format); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        internal object GetValue(IRunningContext runningContext, Edata data)
        {
            object value = data[Name];
            if (String.IsNullOrEmpty(Format) || value == null)
            {
                return value;
            }

            if (value is IFormattable)
            {
                return ((IFormattable)value).ToString(Format, CultureInfo.CurrentUICulture);
            }
            
            return value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="rootJson"></param>
        /// <returns></returns>
        public static EqlField Parse(Kernel kernel, JsonDictionary rootJson)
        {
            EqlField eqlField = new EqlField();
            eqlField.Name = rootJson.GetValue<string>("Name");

            string format;
            if (rootJson.TryGetValue("Format", out format))
            {
                eqlField.Format = format;
            }

            return eqlField;
        }
    }
}
