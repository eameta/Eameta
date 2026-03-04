using System;
using System.Collections.Generic;
using System.Text;
using Ea.Meta;

namespace Ea.Globalization;

/// <summary>
/// 多语言短语服务
/// </summary>
public interface IMultilingualPhraseService : IService, IPrimaryMetaModelService
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    MultilingualPhrase Get(Comb id);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="multilingualPhrase"></param>
    /// <returns></returns>
    bool TryGet(Comb id, out MultilingualPhrase multilingualPhrase);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="moduleId"></param>
    /// <returns></returns>
    ICollection<MultilingualPhrase> GetAll(Comb moduleId);
}
