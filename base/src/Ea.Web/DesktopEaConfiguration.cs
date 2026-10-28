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

using Ea.Authorization;
using Ea.Caching;
using Ea.Customization.Configuration;
using Ea.Data;
using Ea.Extensive;
using Ea.Web.Authorization;
using Ea.Web.Configuration;
using Ea.Web.Diagnostics;
using Ea.Web.Extensive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Ea.Web;

/// <summary>
/// 
/// </summary>
[SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators | SystemRoles.Administrators)]
[GuidAttribute("cde79b03-53a3-449a-8f97-1a7cd07bae52")] //039be7cda3539a448f971a7cd07bae52
public sealed class DesktopEaConfiguration : AbstractPageControl
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataContextInitialize(DataContext parent, DataContext current)
    {
        base.DataContextInitialize(parent, current);

        IList<Type> types = Kernel.Extension.SimpleClass(typeof(Ea.Customization.Configuration.EaConfigurationSection)).Types;
        current.SetMulti(types);

        IEnumerable<string> names = types.Select((type, index) =>
        {
            ConfigurationSectionAttribute attr = Util.GetSingleAttribute<ConfigurationSectionAttribute>(type, false);
            return attr.Name;
        });
        current.SetMulti<string>(nameof(ConfigurationSectionAttribute.Name), names);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="parent"></param>
    /// <param name="current"></param>
    protected override void DataResourceInitialize(DataResource parent, DataResource current)
    {
        base.DataResourceInitialize(parent, current);
        current.AddMulti<Type>().AddMulti<string>(nameof(ConfigurationSectionAttribute.Name));
    }

    /// <summary>
    /// 
    /// </summary>
    protected internal override void CreateChildControls()
    {
        MdiHead head = CreateHead(Controls, MdiHeadCssName.Default, true);

        HtmlDiv body = CreateBody(Controls);

        Table grid = Table.CreateFirst();
        body.Controls.Add(grid);

        grid.ColumnEvalResource<Type>(GetString<Ea.Customization.Configuration.EaConfigurationSection>(), null);
        grid.ColumnEval<Type>(GetString(UsualText.Type), nameof(Type.Name));
        grid.ColumnWith<HtmlText>(GetPropertyString<Ea.Customization.Configuration.EaConfigurationSection>(nameof(Ea.Customization.Configuration.EaConfigurationSection.ModifyTime)), htmlText =>
        {
            htmlText.AddDataBinding((dataContext, control) =>
            {
                Type type = dataContext.Get<Type>();
                string sectionName = dataContext.Get<string>(nameof(ConfigurationSectionAttribute.Name));
                DateTimeOffset modifyTime = control.Kernel.Configuration.GetSection(sectionName, type).ModifyTime;
                htmlText.Value = modifyTime != DateTimeOffset.MaxValue ? Plain.Serialize(modifyTime) : GetString(UsualText.EmptyBrackets);
            });
        });
        grid.ColumnHtmlA<Type>(GetString(UsualText.Configure),
                                      delegate (HtmlA a, Type type)
                                      {
                                          Kernel kernel = a.Kernel;
                                          Type responderType;
                                          if (GetFactory(kernel).TryFind(type, out responderType))
                                          {
                                              a.SetResponder(responderType);
                                          }
                                          else
                                          {
                                              a.Visible = false;
                                          }
                                      }).AddAllCss(TextCssName.TextCenter);

    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="kernel"></param>
    /// <returns></returns>
    public static ProductFactory GetFactory(Kernel kernel)
    {
        ArgumentValidation.CheckNull(nameof(kernel), kernel);
        return ProductFactory.GetCached<IConfigurationConfigure>(kernel);
    }
}
