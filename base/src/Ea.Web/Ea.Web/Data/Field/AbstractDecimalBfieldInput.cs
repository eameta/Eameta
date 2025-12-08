using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    public abstract class AbstractDecimalBfieldInput<TField> : AbstractNumericBfieldInput<decimal, TField>
        where TField: AbstractDecimalBfield
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void Ready()
        {
            base.Ready();

            ZeroInputVisibleOptions zeroInputVisible;
            if (TryGetOptions<ZeroInputVisibleOptions>(out zeroInputVisible) && zeroInputVisible.Value)
            {
                EmptyInputEnable = false;
            }
            else
            {
                EmptyInputEnable = true;
                EmptyInputValue = decimal.Zero;
            }
        }
    }
}
