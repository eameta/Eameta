using Ea.UI;

namespace Ea.Web.UI
{
    /// <summary>
    /// 
    /// </summary>
    public static class BgCssNameUtil
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="colorType"></param>
        /// <returns></returns>
        public static BgCssName GetCssName(ColorType colorType)
        {
            switch (colorType)
            {
                case ColorType.Danger:
                    return BgCssName.BgDanger;

                case ColorType.Dark:
                    return BgCssName.BgDark;

                case ColorType.Info:
                    return BgCssName.BgInfo;

                case ColorType.Light:
                    return BgCssName.BgLight;

                case ColorType.Primary:
                    return BgCssName.BgPrimary;

                case ColorType.Secondary:
                    return BgCssName.BgSecondary;

                case ColorType.Success:
                    return BgCssName.BgSuccess;

                case ColorType.Warning:
                    return BgCssName.BgWarning;

                default:
                    return BgCssName.BgSecondary;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="colorType"></param>
        /// <returns></returns>
        public static BgCssName GetTextCssName(ColorType colorType)
        {
            switch (colorType)
            {
                case ColorType.Danger:
                    return BgCssName.TextBgDanger;

                case ColorType.Dark:
                    return BgCssName.TextBgDark;

                case ColorType.Info:
                    return BgCssName.TextBgInfo;

                case ColorType.Light:
                    return BgCssName.TextBgLight;

                case ColorType.Primary:
                    return BgCssName.TextBgPrimary;

                case ColorType.Secondary:
                    return BgCssName.TextBgSecondary;

                case ColorType.Success:
                    return BgCssName.TextBgSuccess;

                case ColorType.Warning:
                    return BgCssName.TextBgWarning;

                default:
                    return BgCssName.TextBgSecondary;
            }
        }
    }
}
