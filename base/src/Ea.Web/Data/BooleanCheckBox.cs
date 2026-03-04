using Ea.Data;
using Ea.Web.UI;
using Ea.Xml;
using System.Runtime.InteropServices;

namespace Ea.Web.Data
{
    /// <summary>
    /// 布尔切换控件（针对数据上下文中的布尔值）
    /// </summary>
    [XmlSerializable]
    [ControlTag(ControlTag.Data)]
    [GuidAttribute("99d78203-a735-4d1a-aca4-3138cea145f9")] //0382d79935a71a4daca43138cea145f9
    public sealed class BooleanCheckBox: HtmlInputBooleanCheckBox, IDataControl
    {
        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner(Data1 = typeof(bool), DataType2 = typeof(DataItemResource))]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool InitialChecked
        {
            get
            {
                if (IsDesigningControl)
                {
                    return base.InitialChecked;
                }
                else if (DataContext.Contains<bool>(DataName))
                {
                    return DataContext.Get<bool>(DataName);
                }
                return base.InitialChecked;
            }
            set => base.InitialChecked = value;
        }

        /// <summary>
        /// 收集数据
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            if (TryGetPost(out bool isChecked))
            {
                DataContext.Set<bool>(DataName, isChecked);
            }
            else
            {
                DataContext.Set<bool>(DataName, false);
            }
        }
    }
}
