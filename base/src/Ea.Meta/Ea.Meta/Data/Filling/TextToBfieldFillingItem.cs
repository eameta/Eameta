using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Ea.Expressive;
using Ea.Text;
using Ea.Xml;

namespace Ea.Data.Filling
{
    /// <summary>
    /// 文本组装到字段装填
    /// </summary>
    [MetaModelRequires(typeof(Bentity))]
    [XmlSerializable]
    [GuidAttribute("30fa7d03-484a-4b80-8aec-9a99845c279e")] //037dfa304a48804b8aec9a99845c279e
    public sealed class TextToBfieldFillingItem: AbstractAnyToBfieldFillingItem
    {
        private TextBuilding textBuilding;

        /// <summary>
        /// 
        /// </summary>
        public TextBuilding TextBuilding
        {
            get => textBuilding ?? SetTextBuilding(new TextBuilding());
            set => SetTextBuilding(value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private TextBuilding SetTextBuilding(TextBuilding value)
        {
            textBuilding = value;
            if (value != null)
            {
                value.SetParentMetaModel(this);
                value.PropertyName = nameof(TextBuilding);
            }
            return textBuilding;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        protected override void Initialize(IRunningContext runningContext)
        {
            base.Initialize(runningContext);
            TextBuilding.Initialize(runningContext);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="expressionContext"></param>
        /// <param name="targetName"></param>
        /// <param name="fillingSettings"></param>
        protected override void Fill(IRunningContext runningContext, ExpressionContext expressionContext, string targetName, FillingSettings fillingSettings)
        {
            string text = TextBuilding.Build(runningContext, expressionContext);

            Edata targetData = expressionContext.VariableSources.Get<Edata>(runningContext, targetName);
            if (TargetBfield.EntityFields.Count == 1)
            {
                EntityField entityField = TargetBfield.EntityFields[0];
                targetData[entityField.Name] = text;
            }
        }
    }
}
