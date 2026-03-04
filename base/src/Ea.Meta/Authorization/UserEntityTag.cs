using Ea.Data;

namespace Ea.Authorization
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class UserEntityTag : AbstractEntityTag
    {
        /// <summary>
        /// 
        /// </summary>
        public const string NAME = "User";

        /// <summary>
        /// 
        /// </summary>
        public override string Name
        {
            get { return NAME; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        protected override bool IsMatch(IRunningContext runningContext, Entity entity)
        {
            return entity.HasIdField;
        }
    }
}