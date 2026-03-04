using Ea.Authorization;
using Ea.Data;
using Ea.Operational;
using Ea.Web.UI;
using System.Collections.Generic;

namespace Ea.Web.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    internal sealed class AuthorizeOperationsPanel : Control
    {
        /// <summary>
        /// 
        /// </summary>
        public AuthorizeOperationsPanel()
            : base(DataResourceCreatingType.InheritClearMulti)
        {
            Repeater repeater = new Repeater();
            repeater.ItemGroupCreate += ItemGroupCreate;
            Controls.Add(repeater);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataContextInitialize(DataContext parent, DataContext current)
        {
            base.DataContextInitialize(parent, current);

            Module module = current.Get<Module>();

            List<Operation> operations = CUtil.Filter(Service<IOperationService>().GetOperationsByModule(module.Id),
                delegate(Operation operation) { return operation.IsAuthorizable; });
            operations.Sort(Operation.CreateDesigningDisplayNameComparer<Operation>(RunningContext));
            current.SetMulti<Operation>(string.Empty, operations);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="current"></param>
        protected override void DataResourceInitialize(DataResource parent, DataResource current)
        {
            base.DataResourceInitialize(parent, current);
            current.AddMulti<Operation>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        /// <param name="groupIndex"></param>
        void ItemGroupCreate(ControlCollection container, int groupIndex)
        {
            RepeaterItem repeaterItem = new RepeaterItem(groupIndex);
            container.Add(repeaterItem);
            repeaterItem.Controls.Add(new AuthorizeOperationPanel());
        }
    }
}