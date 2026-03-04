using Ea.Data.Expressive;
using Ea.Expressive;
using Ea.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ea.Workflowing.Participants
{
    /// <summary>
    /// 
    /// </summary>
    [XmlSerializable]
    [GuidAttribute("88667c03-9bae-43e3-843b-4aacd07430bb")] //037c6688ae9be343843b4aacd07430bb
    public sealed class SheetParticipant: ManualActivityParticipant
    {
        /// <summary>
        /// 关联
        /// </summary>
        public JoinSequence Join
        {
            get;
            set;
        }

        /// <summary>
        /// 筛选条件
        /// </summary>
        public Expression Condition
        {
            get;
            set;
        }

        /// <summary>
        /// 字段名
        /// </summary>
        public string BfieldName
        {
            get;
            set;
        }
    }
}
