using System;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Web.Iconic;
using Ea.Xml;

namespace Ea.Web.Nav
{
    /// <summary>
    /// 菜单树
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("a1d77403-1bee-4ecd-8e3e-3caaddf870b7")] //0374d7a1ee1bcd4e8e3e3caaddf870b7
    public sealed class MenuTree: PrimaryMetaModelWithDisplayNameCombIdentified
    {
        /// <summary>
        /// 
        /// </summary>
        public const string META_PATH_ROOT = WebUtil.META_PATH_SEGMENT_WEB + MetaUtil.PATH_SEPARATOR + "MenuTree";

        private MenuRootItem root;

        /// <summary>
        /// 
        /// </summary>
        public MenuRootItem Root
        {
            get { return root ??= new MenuRootItem(this); }
            set
            {
                if (value != null)
                {
                    value.SetFramework(this);
                }
                root = value;
            }
        }

        /// <summary>
        /// 菜单项默认图标
        /// </summary>
        public IconKey ItemDefaultIconKey
        {
            get;
            set;
        }

        /// <summary>
        /// 菜单项总数
        /// </summary>
        public int ItemCount
        {
            get { return Root.Count(); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override string BuildMetaPath()
        {
            return MetaUtil.Combine(META_PATH_ROOT, Plain.Serialize(Id));
        }

        /// <summary>
        /// 计算指定响应者加入本菜单的次数
        /// </summary>
        /// <param name="responderKey"></param>
        /// <returns></returns>
        public int Count(ResponderKey responderKey)
        {
            return Root.Count(responderKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <returns></returns>
        protected override string InnerGetDesigningPrompt(IRunningContext runningContext)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append($"菜单项：{ItemCount}");
            return builder.ToString();
        }
    }
}
