using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Data.Importable
{
   /// <summary>
   /// 
   /// </summary>
   public sealed class ImportReturn
   {
      private readonly int success;
      private readonly int skip;
      private readonly int error;
      private readonly string dataBrief;
      private readonly int next;

      /// <summary>
      /// 
      /// </summary>
      /// <param name="success"></param>
      /// <param name="skip"></param>
      /// <param name="error"></param>
      /// <param name="dataBrief"></param>
      /// <param name="next"></param>
      public ImportReturn(int success, int skip, int error, string dataBrief, int next)
      {
         this.success = success;
         this.skip = skip;
         this.error = error;
         this.dataBrief = dataBrief;
         this.next = next;
      }

      public int Success
      {
         get { return success; }
      }

      public int Skip
      {
         get { return skip; }
      }

      public int Error
      {
         get { return error; }
      }

      public string DataBrief
      {
         get { return dataBrief; }
      }

      public int Next
      {
         get { return next; }
      }
   }
}
