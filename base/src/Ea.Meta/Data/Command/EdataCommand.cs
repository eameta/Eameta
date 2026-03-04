using System;
using System.Collections.Generic;
using System.Text;
using Ea.Data.Island;

namespace Ea.Data.Command
{
    /// <summary>
    /// 
    /// </summary>
    public static class EdataCommand
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static void Execute(IRunningContext runningContext, Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(data), data);

            switch (data.Status)
            {
                case DataStatus.New:
                    EdataAddCommand.Execute(runningContext, data);
                    break;

                case DataStatus.Existing:
                    EdataModifyCommand.Execute(runningContext, data);
                    break;

                case DataStatus.Deleting:
                    EdataDeleteCommand.Execute(runningContext, data.DataKey);
                    break;

                default:
                    throw new NotSupportedException();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="runningContext"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static ICommand Wrap(IRunningContext runningContext, Edata data)
        {
            ArgumentValidation.CheckNull(nameof(runningContext), runningContext);
            ArgumentValidation.CheckNull(nameof(data), data);

            switch (data.Status)
            {
                case DataStatus.New:
                    return EdataAddCommand.Wrap(runningContext, data);

                case DataStatus.Existing:
                    return EdataModifyCommand.Wrap(runningContext, data);

                case DataStatus.Deleting:
                    return EdataDeleteCommand.Wrap(runningContext, data.DataKey);

                default:
                    throw new NotSupportedException();
            }
        }

    }
}
