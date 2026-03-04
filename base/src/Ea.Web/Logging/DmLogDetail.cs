using System;
using System.Runtime.InteropServices;
using Ea.Authorization;
using Ea.Data;
using Ea.Expressive;
using Ea.Logging;
using Ea.Web.Authorization;
using Ea.Web.Data;
using Ea.Web.UI;

namespace Ea.Web.Logging
{
    /// <summary>
    /// 
    /// </summary>
    [SystemRoleAdd(SystemRoles.Diagnosticians | SystemRoles.Designers | SystemRoles.SuperAdministrators)]
    [GuidAttribute("81758403-a9e9-454b-9d21-f976f983e0ae")] //03847581e9a94b459d21f976f983e0ae
    internal sealed class DmLogDetail : AbstractLogDetail<DmFiltercondition, IDmInquiry>
    {
        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            SimpleTableRow tableRow = DataContext.Get<SimpleTableRow>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);

            cellPanel.CreateFormTitle("表");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, DmPersistence.FIELD_ENTITY)
            {
                ValueHandler = value =>
                {
                    int entitySn = (int)value;
                    Bentity bentity;
                    if (Service<IBentityService>().TryGet(entitySn, out bentity))
                    {
                        return bentity.GetDesigningDisplayName(RunningContext);
                    }
                    else
                    {
                        return entitySn;
                    }
                }
            });

            cellPanel.CreateFormTitle("数据状态");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, DmPersistence.FIELD_DATA_STATUS)
            {
                ValueHandler = value =>
                {
                    return GetString(Enum.ToObject(typeof(DataStatus), (int)value));
                }
            });

            cellPanel.CreateFormTitle("数据ID");
            cellPanel.CreateFormContent(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, DmPersistence.FIELD_DATA_ID))
                .SetColspan(5);

            cellPanel.CreateFormTitleTop("细节");
            cellPanel.CreateFormContent(Create<HtmlPre>(new SimpleTableRowFieldText(CommonPersistence.ENTITY_NAME, DmPersistence.FIELD_DETAIL)).AddCss(HtmlPreCssName.Wrapable))
                .SetColspan(5).AddCss(TextCssName.TextWrap, TextCssName.TextBreak);
        }
    }
}