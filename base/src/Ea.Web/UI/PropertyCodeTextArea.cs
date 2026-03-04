using Ea.Data;

namespace Ea.Web.UI
{
    /// <summary>
    /// 属性值编辑框基类（自动绑定属性值，并提供数据收集接口）
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public class PropertyCodeTextArea<TData> : CodeTextArea
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="propertyName"></param>
        public PropertyCodeTextArea(string propertyName)
        {
            PropertyName = propertyName;
        }

        /// <summary>
        /// 
        /// </summary>
        public string PropertyName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        public string DataName
        {
            get;
            set;
        }

        /// <summary>
        /// 
        /// </summary>
        protected internal override void PreRender()
        {
            base.PreRender();

            TData target = DataContext.Get<TData>(DataName);
            InitialValue = Eval.Do<string>(Kernel, target, PropertyName);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="prodromal"></param>
        protected override void CollectControl(bool prodromal)
        {
            string value;
            if (!TryGetPostBackValue(out value))
            {
                return;
            }

            TData target = DataContext.Get<TData>(DataName);
            Eval.SetProperty(Kernel, target, PropertyName, value);
        }
    }
}