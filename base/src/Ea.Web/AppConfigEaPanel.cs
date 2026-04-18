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

using Ea.Authentication;
using Ea.Data.Driver;
using Ea.Web.UI;
using System;
using System.Xml;

namespace Ea.Web
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class AppConfigEaPanel: Control
    {
        readonly HtmlText title;

        readonly HtmlText designableTitle;
        readonly BooleanCheckBox designableInput;
        readonly HtmlDiv designableText;

        readonly HtmlText skipMetaErrorTitle;
        readonly BooleanCheckBox skipMetaErrorInput;

        readonly HtmlText betaTitle;
        readonly BooleanCheckBox betaInput;
        readonly HtmlDiv betaText;

        readonly HtmlText debugTitle;
        readonly BooleanCheckBox debugInput;
        readonly HtmlDiv debugText;

        readonly HtmlText commentTitle;
        readonly HtmlInputString commentInput;

        readonly HtmlText diagnosisAccessCodeTitle;
        readonly HtmlInputString diagnosisAccessCodeInput;
        readonly HtmlClientButton diagnosisAccessCodeButton;
        readonly HtmlDiv diagnosisAccessCodeText;

        /// <summary>
        /// 
        /// </summary>
        public AppConfigEaPanel()
        {
            HtmlFieldset fieldset = new HtmlFieldset()
                .AddTitle(title = new HtmlText())
                .AddCss(FieldsetCssName.Normal)
                .AppendTo<HtmlFieldset>(Controls);

            OneDimCellPanel cellPanel = OneDimCellPanel.CreateOneGroupForm();
            fieldset.AddBody(cellPanel);

            cellPanel.CreateFormTitle(betaTitle = new HtmlText());
            cellPanel.CreateFormContent((betaInput = new()).ToSwitch(false),
                betaText = new HtmlDiv().AddCss(FormCssName.FormText).As<HtmlDiv>());

            cellPanel.CreateFormTitle(debugTitle = new HtmlText());
            cellPanel.CreateFormContent((debugInput = new()).ToSwitch(false),
                debugText = new HtmlDiv().AddCss(FormCssName.FormText).As<HtmlDiv>());

            cellPanel.CreateFormTitle(designableTitle = new HtmlText());
            cellPanel.CreateFormContent((designableInput = new ()).ToSwitch(false),
                designableText = new HtmlDiv().AddCss(FormCssName.FormText).As<HtmlDiv>());

            cellPanel.CreateFormTitle(skipMetaErrorTitle = new HtmlText());
            cellPanel.CreateFormContent((skipMetaErrorInput = new()).ToSwitch(false));

            cellPanel.CreateFormTitle(commentTitle = new HtmlText());
            cellPanel.CreateFormContent(commentInput = new());

            cellPanel.CreateFormTitle(diagnosisAccessCodeTitle = new HtmlText());
            cellPanel.CreateFormContent(new HtmlDiv()
                .AddCss(InputGroupCssName.InputGroup)
                .Append(diagnosisAccessCodeInput = new HtmlInputString() { IsShowClientId = true})
                .Append(diagnosisAccessCodeButton = new HtmlClientButton() { IsShowClientId = true}
                    .AddCss(BtnCssName.Btn, BtnCssName.BtnLight).As<HtmlClientButton>())
                .As<HtmlDiv>(),
                diagnosisAccessCodeText = new HtmlDiv().AddCss(FormCssName.FormText).As<HtmlDiv>());
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            title.Value = GetString<EaConfigurationSection>();

            designableTitle.Value = GetPropertyString<EaConfigurationSection>(nameof(EaConfigurationSection.Designable));
            designableText.SetContent(GetPropertyRes<EaConfigurationSection>(nameof(EaConfigurationSection.Designable), string.Empty));

            skipMetaErrorTitle.Value = GetPropertyString<EaConfigurationSection>(nameof(EaConfigurationSection.SkipMetaError));

            betaTitle.Value = GetPropertyString<EaConfigurationSection>(nameof(EaConfigurationSection.Beta));
            betaText.SetContent(GetPropertyRes<EaConfigurationSection>(nameof(EaConfigurationSection.Beta), string.Empty));

            debugTitle.Value = GetPropertyString<EaConfigurationSection>(nameof(EaConfigurationSection.Debug));
            debugText.SetContent(GetPropertyRes<EaConfigurationSection>(nameof(EaConfigurationSection.Debug), string.Empty));
            // 备注
            commentTitle.Value = GetPropertyString<EaConfigurationSection>(nameof(EaConfigurationSection.Comment));

            diagnosisAccessCodeTitle.Value = GetPropertyString<AuthenticationProperties>(nameof(AuthenticationProperties.DiagnosisAccessCode));
            diagnosisAccessCodeText.SetContent(GetPropertyRes<AuthenticationProperties>(nameof(AuthenticationProperties.DiagnosisAccessCode), string.Empty));
            diagnosisAccessCodeButton.SetContent("随机生成");
            diagnosisAccessCodeInput.SetPlaceHolder(GetPropertyRes<AuthenticationProperties>(nameof(AuthenticationProperties.DiagnosisAccessCode), "_"));
            diagnosisAccessCodeInput.AddAttribute(HtmlAttribute.Maxlength, 60.ToString());
            diagnosisAccessCodeButton.AddAttribute(HtmlAttribute.Onclick, new JavascriptBuilder()
                .JQuery(diagnosisAccessCodeInput).Append(".val(Ea.shuffle(").String(Comb.NewComb(Guid.NewGuid()).ToString()).Append("))")
                .ToString());

            XmlDocument xmlDoc = DataContext.Get<XmlDocument>();
            XmlElement root = (XmlElement)xmlDoc.DocumentElement.SelectSingleNode(EaConfigurationSection.SECTION_NAME);

            EaConfigurationSection section = new EaConfigurationSection(root);

            designableInput.InitialChecked = section.Designable;
            skipMetaErrorInput.InitialChecked = section.SkipMetaError;
            betaInput.InitialChecked = section.Beta;
            debugInput.InitialChecked = section.Debug;
            commentInput.InitialValue = section.Comment;
            diagnosisAccessCodeInput.InitialValue = section.Authentication?.DiagnosisAccessCode;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            XmlDocument xmlDoc = DataContext.Get<XmlDocument>();
            XmlElement root = (XmlElement)xmlDoc.DocumentElement.SelectSingleNode(EaConfigurationSection.SECTION_NAME);

            XmlUtil.SetAttribute(root, nameof(EaConfigurationSection.Designable), designableInput.IsChecked().ToString().ToLower());
            XmlUtil.SetAttribute(root, nameof(EaConfigurationSection.SkipMetaError), skipMetaErrorInput.IsChecked().ToString().ToLower());
            XmlUtil.SetAttribute(root, nameof(EaConfigurationSection.Beta), betaInput.IsChecked().ToString().ToLower());
            XmlUtil.SetAttribute(root, nameof(EaConfigurationSection.Debug), debugInput.IsChecked().ToString().ToLower());
            // 备注
            XmlUtil.SetAttribute(root, nameof(EaConfigurationSection.Comment), commentInput.GetPostBackValue());

            XmlElement authentication = XmlUtil.EnsureElement(root, nameof(EaConfigurationSection.Authentication));
            string diagnosisAccessCode = diagnosisAccessCodeInput.GetPostBackValue();
            if (!string.IsNullOrEmpty(diagnosisAccessCode))
            {
                if (diagnosisAccessCode.Length < 4)
                {
                    throw new ValidatingException("诊断码至少4位，请重新设置！");
                }
            }
            XmlUtil.SetAttribute(authentication, nameof(AuthenticationProperties.DiagnosisAccessCode), diagnosisAccessCode);
        }
    }
}
