using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Data.Interactive;
using Ea.Json;
using Ea.Net;
using Ea.Web.Configuration;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(EnumBfield), IsDefault = true)]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Other))]
    [XmlSerializable]
    [GuidAttribute("ea469303-f80b-44d0-ba03-f8cf15b222b0")] //039346ea0bf8d044ba03f8cf15b222b0
    public sealed class EnumBfieldSelect : AbstractBfieldSelect<Int32, EnumBfield>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runtimeAccess"></param>
        protected override void PreRenderWhenReadWrite(BfieldRuntimeAccess runtimeAccess)
        {
            base.PreRenderWhenReadWrite(runtimeAccess);

            Edata data = GetEdata(DataContext);

            foreach(object item in EnumUtil.GetValuesOrSingleValues(Bfield.EnumType))
            {
                AddOption(GetString(item), (int)item);
            }
            InitialValue = data.GetInt32(Bfield.EntityFieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        /// <param name="value"></param>
        protected override void SetValue(Edata data, int value)
        {
            data[Bfield.EntityFieldName] = value;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        protected override void SetNonselectValue(Edata data)
        {
            if (Bfield.IsEmptiable)
            {
                Bfield.Empty(data);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize4NewDesigningImpl(IRunningContext runningContext)
        {
            base.Initialize4NewDesigningImpl(runningContext);

            EnhancePluginEnable = false;
            SortEnable = false;
        }
    }
}
