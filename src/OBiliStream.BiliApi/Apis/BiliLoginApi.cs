using OBiliStream.BiliApi.Models;

namespace OBiliStream.BiliApi.Apis;

/// <summary>
/// B 站二维码登录。
/// </summary>
public static class BiliLoginApi
{
    extension(BiliApiClient client)
    {
        /// <summary>
        /// 获取二维码登录 URL 和轮询凭证。
        /// </summary>
        public Task<BiliPassportQRCodeData> GenerateQRCodeAsync(CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Passport}/x/passport-login/web/qrcode/generate",
                BiliJsonSerializerContext.Default.BiliPassportQRCodeData,
                cancellationToken);

        /// <summary>
        /// 查询二维码登录状态。
        /// </summary>
        public Task<BiliQRCodeLoginStatusData> PollQRCodeLoginAsync(string qrCodeKey, CancellationToken cancellationToken = default)
            => client.GetAsync(
                $"{BiliApiHosts.Passport}/x/passport-login/web/qrcode/poll".WithQuery(("qrcode_key", qrCodeKey)),
                BiliJsonSerializerContext.Default.BiliQRCodeLoginStatusData,
                cancellationToken);
    }
}
