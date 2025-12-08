using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Data;
using Ea.Net;
using Ea.Web.UI;
using Ea.Xml;

namespace Ea.Web.Data.Field
{
    /// <summary>
    /// 
    /// </summary>
    [DataControlDescription(DataControlTargets.Edit, typeof(IntCiteBfield))]
    [ControlTag(ControlTag.Field, nameof(BfieldControlTag.Cite))]
    [XmlSerializable]
    [GuidAttribute("6fc88803-def1-472d-ab3b-119b67836c33")] //0388c86ff1de2d47ab3b119b67836c33
    public sealed class IntCiteBfieldRadioList : RadioList<int>, IBfieldControl, INamingContainer, IFormControl
    {
        private IntCiteBfield bfield;

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string EntityName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        [PropertyDesigner]
        public string BfieldName
        {
            get;
            set;
        }

        /// <summary>
        /// 数据名（可以是数据项标识，也可以是全局名称）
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
        private IntCiteBfield Bfield
        {
            get { return bfield ??= (IntCiteBfield)GetBentity(EntityName).Get(BfieldName); }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        /// <returns></returns>
        protected override int GetInitialValue(DataContext parent, DataContext current)
        {
            Edata hostData = DataContext.Get<Edata>(DataName);
            return hostData.GetInt32(Bfield.EntityIntCite.LocalIdFieldName);
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            foreach (Edata intIdData in Bfield.GetAll(RunningContext))
            {
                new HtmlInputRadio()
                    .SetValue(Kernel.Plain.Serialize(intIdData.IntId))
                    .SetEnableDefaultCssName(false)
                    .As<HtmlInputRadio>()
                    .WrapLable(intIdData.GetToken(Kernel), true)
                    .AppendTo(Controls);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            Edata data = DataContext.Get<Edata>(DataName);
            if (TryGetPostBackValue(out int value))
            {
                data[Bfield.EntityIntCite.LocalIdFieldName] = value;
            }
        }
    }
}
