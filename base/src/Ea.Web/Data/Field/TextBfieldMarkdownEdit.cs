using System.Runtime.InteropServices;
using Ea.Data;
using Ea.Web.UI;
using Ea.Web.UI.Designable;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof (AbstractTextBfield), FilterType = typeof(ControlFilter))]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Text))]
    [XmlSerializable]
    [GuidAttribute("0c389703-6cf3-44a6-a72d-b84de16ef002")] //0397380cf36ca644a72db84de16ef002
    public sealed class TextBfieldMarkdownEdit : MarkdownEditor, IBfieldControl, IEdataControl
    {
        private AbstractTextBfield bfield;

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public override string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public override string BfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 数据项标识（可以是数据项标识，也可以是全局名称）
        /// </summary>
        [PropertyDesigner]
        [XmlIgnoreValue("")]
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnoreValue("")]
        public string JoinPrefix
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        private AbstractTextBfield Bfield
        {
            get { return bfield ??= GetBentity(EntityName).Fields.Get<AbstractTextBfield>(BfieldName); }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override bool IsShowClientId
        {
            get { return true; }
            set { }
        }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        public override string InitialValue { get => base.InitialValue; set => base.InitialValue = value; }

        /// <summary>
        /// 
        /// </summary>
        [XmlIgnore]
        protected override Comb HostId { get => base.HostId; set => base.HostId = value; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContext"></param>
        /// <returns></returns>
        private Edata GetEdata(DataContext dataContext)
        {
            return dataContext.Get<Edata>(DataName);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            // 先执行这部分，因为初始化MarkdownEditor需要用到这些值
            Edata data = GetEdata(DataContext);
            InitialValue = new MarkdownProcessor(RunningContext, Request).StorableToRenderable(data.GetString(Bfield.EntityFieldName));
            HostId = data.Id;

            base.PreRender();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Edata data = GetEdata(DataContext);
            string value;
            if (TryGetPostBackValue(out value))
            {
                data[Bfield.EntityFieldName] = new MarkdownProcessor(RunningContext, Request).RenderableToStorable(value);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private sealed class ControlFilter : IDataControlFilter
        {
            /// <summary>
            /// 
            /// </summary>
            /// <param name="runningContext"></param>
            /// <param name="creationOptions"></param>
            /// <returns></returns>
            public bool IsMatch(IRunningContext runningContext, ControlCreationOptions creationOptions)
            {
                if (creationOptions.Bfield is AbstractLongTextBfield longBfield)
                {
                    return longBfield.Formatting == Text.TextFormatting.Markdown;
                }
                else if (creationOptions.Bfield is TextBfield textBfield)
                {
                    return textBfield.Formatting == Text.TextFormatting.Markdown;
                }
                return false;
            }
        }
    }
}