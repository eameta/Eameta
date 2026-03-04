using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.PlainSerialization
{
    /// <summary>
    /// 
    /// </summary>
    sealed class DateTimePlainSerializer: AbstractPlainSerializer<DateTime>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected override string Serialize(Kernel kernel, DateTime value)
        {
            if (value.TimeOfDay == TimeSpan.Zero)
            {
                return value.ToString("yyyy-MM-dd");
            }
            else if (value.Second == 0)
            {
                return value.ToString("yyyy-MM-dd HH:mm");
            }
            else
            {
                return value.ToString("yyyy-MM-dd HH:mm:ss");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected override DateTime Deserialize( Kernel kernel, string text )
        {
            return DateTime.Parse( text );
        }
    }
}
