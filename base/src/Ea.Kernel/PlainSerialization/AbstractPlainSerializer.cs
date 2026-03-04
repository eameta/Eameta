using Ea.Expressive;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace Ea.PlainSerialization
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractPlainSerializer<T>: IPlainSerializer
    {
        private static readonly ILogger Logger = Log.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// 
        /// </summary>
        Type IPlainSerializer.Type
        {
            get { return typeof (T); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        string IPlainSerializer.Serialize( Kernel kernel, object value )
        {
            Debug.Assert(kernel != null);
            ArgumentValidation.CheckNull(nameof(value), value);
            try
            {
                return Serialize(kernel, (T)value);
            }
            catch(Exception ex)
            {
                Logger.Error(String.Format("Fail to serialize type {0} (object: {1}).", typeof(T), value), ex);
                throw new PlainSerializationException(String.Format("Fail to serialize type {0}.", typeof(T)), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"> </param>
        /// <param name="value"></param>
        /// <returns></returns>
        protected abstract string Serialize(Kernel kernel, T value);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        object IPlainSerializer.Deserialize( Kernel kernel, string text )
        {
            Debug.Assert( kernel != null );
            ArgumentValidation.CheckNull(nameof(text), text);
            try
            {
                return Deserialize(kernel, text);
            }
            catch(ExpressiveParseException ex)
            {
                Logger.Error(String.Format("Fail to deserialize \"{0}\" to type {1}.", text, typeof(T)), ex);
                throw;
            }
            catch(Exception ex)
            {
                Logger.Error(String.Format("Fail to deserialize \"{0}\" to type {1}.", text, typeof(T)), ex);
                throw new PlainSerializationException(String.Format("Fail to deserialize text to type {0}.", typeof(T)), ex);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="kernel"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        protected abstract T Deserialize( Kernel kernel, string text );
    }
}
