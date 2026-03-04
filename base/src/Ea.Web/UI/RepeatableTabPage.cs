using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 可重复式标签页
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Typography)]
    [GuidAttribute("bdd77403-f047-4fa1-a215-7cf964b61c9f")] //0374d7bd47f0a14fa2157cf964b61c9f
    public class RepeatableTabPage : TabPage, IDataContextFlattenControl
    {
        private int groupIndex;

        /// <summary>
        /// 
        /// </summary>
        public RepeatableTabPage()
            : base(DataResourceCreatingType.InheritFlatten)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupIndex"></param>
        public RepeatableTabPage(int groupIndex)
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