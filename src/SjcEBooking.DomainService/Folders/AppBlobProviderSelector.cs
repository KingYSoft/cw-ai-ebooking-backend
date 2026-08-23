using System;

namespace SjcEBooking.DomainService.Folders
{
  /// <summary>
  /// ABP Blob provider 类型。
  /// </summary>
  public enum AppBlobProvider
  {
    /// <summary>本地文件系统。</summary>
    FileSystem,

    /// <summary>Azure Blob Storage。</summary>
    Azure
  }

  /// <summary>
  /// 根据 ASP.NET Core Host 环境和业务环境名选择 Blob provider。
  /// </summary>
  public static class AppBlobProviderSelector
  {
    /// <summary>
    /// 选择当前环境必须使用的 provider；未知组合会拒绝启动。
    /// </summary>
    public static AppBlobProvider Select(string environmentName, string appName)
    {
      if (string.Equals(environmentName, "Development", StringComparison.OrdinalIgnoreCase))
      {
        return AppBlobProvider.FileSystem;
      }

      if (string.Equals(appName, "UAT", StringComparison.OrdinalIgnoreCase)
          || string.Equals(appName, "PRD", StringComparison.OrdinalIgnoreCase)
          || string.Equals(appName, "SIT", StringComparison.OrdinalIgnoreCase))
      {
        return AppBlobProvider.Azure;
      }

      throw new InvalidOperationException($"Unsupported application environment: {appName}.");
    }
  }
}
