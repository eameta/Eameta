namespace Ea.Web.UI
{
    /// <summary>
    /// 控件子标签
    /// </summary>
    public sealed class ControlSubtag
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        /// <param name="name"></param>
        /// <param name="displayName"></param>
        public ControlSubtag(ControlTag tag, string name, string displayName)
        {
            Tag = tag;
            Name = name;
            DisplayName = displayName;
        }

        /// <summary>
        /// 所属标签
        /// </summary>
        public ControlTag Tag
        {
            get;
        }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name
        {
            get;
        }

        /// <summary>
        /// 显示名
        /// </summary>
        public string DisplayName
        {
            get;
        }
    }
}
