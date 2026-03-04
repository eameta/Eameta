using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Xml;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    [Children]
    [XmlSerializable]
    [ControlTag(ControlTag.Repeatable)]
    [GuidAttribute("b1d77403-76bf-4cec-8057-6636e0fabd16")] //0374d7b1bf76ec4c80576636e0fabd16
    public sealed class HtmlLi : AbstractHtmlLi, IDataContextFlattenControl, ISwitchRepeatableMember
    {
        private int groupIndex = -1;

        /// <summary>
        /// 
        /// </summary>
        public HtmlLi()
            : base()
        {
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupIndex"></param>
        public HtmlLi(int groupIndex)
            : base()
        {
            IsRepeatable = true;
            this.groupIndex = groupIndex;
        }

        /// <summary>
        /// 
        /// </summary>
        protected override DataResourceCreatingType DataResourceCreatingType
        {
            get
            {
                return IsRepeatable ? DataResourceCreatingType.InheritFlatten : DataResourceCreatingType.None;
            }
        }

        /// <summary>
        /// 可重复项
        /// </summary>
        public bool IsRepeatable
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        void IDataContextFlattenControl.SetIndex(int value)
        {
            groupIndex = value;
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
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);
            if (Parent is AbstractHtmlLiContainer container && container.IsRepeatable)
            {
                IsRepeatable = true;
            }
        }
    }
}