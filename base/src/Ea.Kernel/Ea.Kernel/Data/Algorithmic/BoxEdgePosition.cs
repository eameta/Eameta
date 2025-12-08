using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Algorithmic
{
   /// <summary>
   /// 边缘位置类型
   /// </summary>
   [Flags]
   public enum BoxEdgePosition
   {
      /// <summary>
      /// 不靠边
      /// </summary>
      None = 0,
      /// <summary>
      /// 靠顶边
      /// </summary>
      Top = 0x1,
      /// <summary>
      /// 靠右边
      /// </summary>
      Right = 0x2,
      /// <summary>
      /// 靠下边
      /// </summary>
      Bottom = 0x4,
      /// <summary>
      /// 靠左边
      /// </summary>
      Left = 0x8
   }
}
