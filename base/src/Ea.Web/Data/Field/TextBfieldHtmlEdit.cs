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
    [GuidAttribute("f9d67403-3e3d-4996-ae9a-07ddc61e54bf")] //0374d6f93d3e9649ae9a07ddc61e54bf
    public sealed class TextBfieldHtmlEdit : Ueditor, IBfieldControl, IEdataControl
    {
        private AbstractTextBfield bfield;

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
            base.PreRender();
            Edata data = GetEdata(DataContext);
            HostId = data.Id;
            InitialValue = data.GetString(Bfield.EntityFieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Edata data = GetEdata(DataContext);
            string html;
            if (TryGetPostbackValue(out html))
            {
                data[Bfield.EntityFieldName] = new HtmlProcessor(RunningContext, Request).ToStorable(html);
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
                    return longBfield.Formatting == Text.TextFormatting.Html;
                }
                else if (creationOptions.Bfield is TextBfield textBfield)
                {
                    return textBfield.Formatting == Text.TextFormatting.Html;
                }
                return false;
            }
        }
    }
}