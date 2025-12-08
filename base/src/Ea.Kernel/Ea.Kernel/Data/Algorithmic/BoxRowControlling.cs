namespace Ea.Data.Algorithmic
{
   /// <summary>
   /// 盒子分配行控制方式
   /// </summary>
   public enum BoxRowControlling
   {
      /// <summary>
      /// 不控制
      /// </summary>
      Default,

      /// <summary>
      /// 此后断行
      /// </summary>
      BreakRow,

      /// <summary>
      /// 与下一个同行
      /// </summary>
      JoinNext
   }
}

