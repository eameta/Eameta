using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [Children]
    [SpecialParent(typeof(Repeater), false)]
    [GuidAttribute("bed77403-acdb-4557-aa86-f5c9a526784b")] //0374d7bedbac5745aa86f5c9a526784b
    public sealed class RepeaterItem : Control, IDataContextFlattenControl
    {
        private int groupIndex;

        /// <summary>
        /// 
        /// </summary>
        public RepeaterItem()
            : base(DataResourceCreatingType.InheritFlatten)
        {
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupIndex"></param>
        public RepeaterItem(int groupIndex)
            : base(DataResourceCreatingType.InheritFlatten)
        {
            this.groupIndex = groupIndex;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        int IDataContextFlattenControl.GetIndex()
        {
            return groupIndex;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        void IDataContextFlattenControl.SetIndex(int value)
        {
            groupIndex = value;
        }
    }
}
