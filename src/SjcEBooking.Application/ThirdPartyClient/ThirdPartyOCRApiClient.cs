using Facade;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace SjcEBooking.Application.ThirdPartyClient
{
    public class ThirdPartyOCRApiClient
    {
        private readonly HttpClient _httpClient;
        public ThirdPartyOCRApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> OCRAsync(
            string apiUrl,
            byte[] bytes,
            string fileName,
            string paramName = "file",
            string contentType = "application/pdf",
            CancellationTokenSource cancellationTokenSource = default)
        {
            bytes ??= new byte[] { };
            if (bytes.Length <= 0)
            {
                throw new AppException("Missing file.");
            }

            using (var content = new MultipartFormDataContent())
            {
                // 读取文件流
                using (var fileStream = new MemoryStream(bytes))
                {
                    // 创建文件内容
                    var fileContent = new StreamContent(fileStream);
                    // 设置文件MIME类型
                    fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);

                    // 添加文件到表单
                    content.Add(
                        content: fileContent,
                        name: paramName,
                        fileName: fileName);

                    // 发送POST请求上传文件
                    using var response = await _httpClient.PostAsync(apiUrl, content);

                    // 确保响应状态码成功
                    response.EnsureSuccessStatusCode();

                    // 读取返回JSON字符串
                    return await response.Content.ReadAsStringAsync(cancellationTokenSource?.Token ?? CancellationToken.None);
                }
            }
        }
    }
}
