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
    public abstract class AbstractNumericBfieldInput<TData, TField> : AbstractBfieldInput<TData, TField>
        where TField: AbstractNumericBfield
    {
        /// <summary>
        /// 
        /// </summary>
        public AbstractNumericBfieldInput() : base(HtmlInputType.Text)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            ZeroInputVisibleOptions zeroInputVisible;
            if (TryGetOptions<ZeroInputVisibleOptions>(out zeroInputVisible) && zeroInputVisible.Value)
            {
                AddAttribute("ea-zero-input-visible", zeroInputVisible.Value.ToString());
            }
            else
            {
                // 输入为空时的值
                AddAttribute("empty-value", "0");
            }
        }
    }
}
