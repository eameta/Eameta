// Copyright (c) 2026 Chengdu Vensung Software Co., Ltd. （成都文双软件有限公司）
// Eameta Middleware Platform is licensed under Mulan PSL v2.
// See www.eameta.com for more details.
// You can use this software according to the terms and conditions of the Mulan PSL v2.
// You may obtain a copy of Mulan PSL v2 at:
//          http://license.coscl.org.cn/MulanPSL2
// THIS SOFTWARE IS PROVIDED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OF ANY
// KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// NON-INFRINGEMENT, MERCHANTABILITY OR FIT FOR A PARTICULAR PURPOSE.
// See the Mulan PSL v2 for more details.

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