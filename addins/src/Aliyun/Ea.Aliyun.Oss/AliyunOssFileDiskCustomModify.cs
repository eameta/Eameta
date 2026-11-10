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
    [GuidAttribute("d29f7703-35d8-4438-b832-5534840a0442")] //03779fd2d8353844b8325534840a0442
    sealed class AliyunOssFileDiskCustomModify: AbstractFileDiskCustomModify<AliyunOssFileDiskCustom>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="cellPanel"></param>
        protected override void CreateProperties(OneDimCellPanel cellPanel)
        {
            base.CreateProperties(cellPanel);

            cellPanel.CreateFormTitle(GetPropertyString<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.AccessKeyId)));
            cellPanel.CreateFormContent(new PropertyStringInput<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.AccessKeyId)));

            cellPanel.CreateFormTitle(GetPropertyString<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.AccessKeySecret)));
            cellPanel.CreateFormContent(new PropertyStringInput<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.AccessKeySecret)));

            cellPanel.CreateFormTitle(GetPropertyString<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.BucketName)));
            cellPanel.CreateFormContent(new PropertyStringInput<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.BucketName)));

            cellPanel.CreateFormTitle(GetPropertyString<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.Domain)));
            cellPanel.CreateFormContent(new PropertyStringInput<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.Domain)));

            cellPanel.CreateFormTitle(GetPropertyString<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.Endpoint)));
            cellPanel.CreateFormContent(new PropertyStringInput<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.Endpoint)));

            cellPanel.CreateFormTitle(GetPropertyString<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.IsPublicRead)));
            cellPanel.CreateFormContent(new PropertyBooleanRadioList<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.IsPublicRead), Data.BooleanMeaning.PermitForbid2));

            cellPanel.CreateFormTitle(GetPropertyString<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.ReadSignExpiry)));
            cellPanel.CreateFormContent(new PropertyInt32Input<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.ReadSignExpiry)));

            cellPanel.CreateFormTitle(GetPropertyString<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.BindingDomain)));
            cellPanel.CreateFormContent(new PropertyStringInput<AliyunOssFileDiskCustom>(nameof(AliyunOssFileDiskCustom.BindingDomain)));
        }
    }
}
