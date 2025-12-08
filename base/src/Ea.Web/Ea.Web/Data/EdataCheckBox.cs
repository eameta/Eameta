using Ea.Xml;
using System;
using System.Runtime.InteropServices;

namespace Ea.Web.Data
{
    /// <summary>
    /// 
    /// </summary>
    [Obsolete]
    [XmlSerializable]
    [ControlTag(ControlTag.Other)]
    [GuidAttribute("a3a58a03-54e1-49ba-b368-925188465438")] //038aa5a3e154ba49b368925188465438
    public sealed class EdataCheckBox: HtmlInputCheckBox, IDataControl
    {
        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            Edata data = DataContext.Get<Edata>(DataName);
            Value = data.Id.ToString();
        }
    }
}
