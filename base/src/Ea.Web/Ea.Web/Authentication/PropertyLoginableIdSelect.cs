using System;
using Ea.Authentication;
using Ea.Authorization;
using Ea.Data;
using Ea.Web.UI;

namespace Ea.Web.Authentication
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public sealed class PropertyUserKeySelect<TData>: AbstractPropertySelect<TData, Comb>
    {
        private bool optionsCreated;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyUserKeySelect(string propertyName) : base(propertyName)
        {
            LiveSearch = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public bool EnableGroup
        {
            get;
            set;
        } = true;

        /// <summary>
        /// 
        /// </summary>
        protected override void OnBeforeGetCurrentValue()
        {
            base.OnBeforeGetCurrentValue();
            EnsureOptionsCreated();
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();
            EnsureOptionsCreated();
        }

        /// <summary>
        /// 
        /// </summary>
        private void EnsureOptionsCreated()
        {
            if (optionsCreated)
            {
                return;
            }

            foreach (Edata data in RunningContext.Actuator<IDao>().CreateCriteria(Service<IBentitySpecService>().GetValid<LoginableBentitySpec>().EntityName).List())
            {
                Options.Add(new ControlDataItem<Comb>(data.GetToken(Kernel), data.Id));
            }

            optionsCreated = true;
        }
    }
}
