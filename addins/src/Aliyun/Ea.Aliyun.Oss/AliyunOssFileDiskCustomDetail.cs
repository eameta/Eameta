using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Ea.Extensive;
using Ea.Web.FileStoring;
using Ea.Web.UI;

namespace Ea.Aliyun.Oss
{
    /// <summary>
    /// 
    /// </summary>
    [Product(typeof(AliyunOssFileDiskCustom))]
    [GuidAttribute("cd9f7703-5d46-4936-b8a3-470dc0bbd455")] //03779fcd465d3649b8a3470dc0bbd455
    sealed class AliyunOssFileDiskCustomDetail: AbstractFileDiskCustomDetail<AliyunOssFileDiskCustom>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);

            cellPanel.CreateFormTitle(GetPropertyString<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.AccessKeyId)));
            cellPanel.CreateFormContent(HtmlText.Eval<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.AccessKeyId)));

            cellPanel.CreateFormTitle(GetPropertyString<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.AccessKeySecret)));
            cellPanel.CreateFormContent(HtmlText.Eval<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.AccessKeySecret)));

            cellPanel.CreateFormTitle(GetPropertyString<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.BucketName)));
            cellPanel.CreateFormContent(HtmlText.Eval<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.BucketName)));

            cellPanel.CreateFormTitle(GetPropertyString<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.Domain)));
            cellPanel.CreateFormContent(HtmlText.Eval<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.Domain)));

            cellPanel.CreateFormTitle(GetPropertyString<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.Endpoint)));
            cellPanel.CreateFormContent(HtmlText.Eval<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.Endpoint)));

            cellPanel.CreateFormTitle(GetPropertyString<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.IsPublicRead)));
            cellPanel.CreateFormContent(HtmlText.Boolean<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.IsPublicRead), Data.BooleanMeaning.PermitForbid2));

            cellPanel.CreateFormTitle(GetPropertyString<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.ReadSignExpiry)));
            cellPanel.CreateFormContent(HtmlText.Eval<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.ReadSignExpiry)));

            cellPanel.CreateFormTitle(GetPropertyString<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.BindingDomain)));
            cellPanel.CreateFormContent(HtmlText.Eval<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.BindingDomain)));
        }
    }
}
