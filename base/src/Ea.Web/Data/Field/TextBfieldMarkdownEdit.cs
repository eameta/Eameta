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

using System;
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
        /// 最简模式（默认 true）：只显示 textarea 与“切换为高级模式”按钮，按下后才动态加载 Markdown 编辑器。
        /// 多行内容（忽略空白行）会自动使用高级模式。
        /// </summary>
        [PropertyDesigner]
        [XmlIgnoreValue(true)]
        public bool SimpleMode
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 是否是简单内容：简单内容（单行）用最简模式；多行内容（忽略空白行）默认用高级模式。
        /// </summary>
        protected override bool IsSimpleMode
        {
            get { return SimpleMode && !IsMultilineContent(InitialValue); }
        }

        /// <summary>
        /// 判断内容是否是多行内容（仅含空白字符的行不计入）
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static bool IsMultilineContent(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            int lineCount = 0;
            foreach (string line in value.Split(new string[] { "\r\n", "\n", "\r" }, StringSplitOptions.None))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                lineCount++;
                if (lineCount > 1)
                {
                    return true;
                }
            }

            return false;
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
            // 编辑场景需要数据岛标识，以便预览中显示编辑过程中已上传但尚未保存的图片
            InitialValue = new MarkdownProcessor(RunningContext, Request, true, withIsland: true).StorableToRenderable(data.GetString(Bfield.EntityFieldName));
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
                data[Bfield.EntityFieldName] = new MarkdownProcessor(RunningContext, Request, true).RenderableToStorable(value);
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