using System;
using System.Collections.Generic;
using System.Text;

namespace Ea.Meta
{
    /// <summary>
    /// 
    /// </summary>
    sealed class MetaAccessObjectTransaction : ITransaction
    {
        private ITransaction transaction;
        private AbstractMetaAccessObject mao;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transaction"></param>
        /// <param name="mao"></param>
        internal MetaAccessObjectTransaction(ITransaction transaction, AbstractMetaAccessObject mao)
        {
            this.transaction = transaction;
            this.mao = mao;
        }

        void ITransaction.DirtyCache(ICollection<string> tags)
        {
            transaction.DirtyCache(tags);
        }

        void ITransaction.Commit()
        {
            transaction.Commit();
        }

        void ITransaction.Rollback()
        {
            transaction.Rollback();
            mao.ReleaseCache();
        }

        void IDisposable.Dispose()
        {
            transaction.Dispose();
            transaction = null;
            mao = null;
        }
    }
}
