# Unmute 0.31.18（Windows x64）

## 下载与启动

在 GitHub Desktop 登录可访问本仓库的 GitHub 账号，选择 **File → Clone repository** 并克隆本仓库。克隆完成后打开此目录，双击 `MeetingAudioAgent.App.exe`。

使用 Git 命令行时，请先安装 Git LFS，然后运行：

```powershell
git lfs install
git clone https://github.com/Rody-Li/MEGA-Unmute.git
cd MEGA-Unmute
git lfs pull
cd deploy/Unmute-0.31.18-win-x64
.\MeetingAudioAgent.App.exe
```

## 首次配置

1. 打开「设置 → 语音转写」，填写团队提供的服务地址、模型和个人 API Key，保存并测试连接。
2. 打开「设置 → 会议纪要」，配置文字模型服务并测试连接。连接测试和处理可能产生费用。
3. 在「设置 → 文件与存储」确认导出目录，导入一段获准处理的测试录音，试跑转写和纪要。

完整操作见 [使用说明](使用说明.md)，本地数据与服务请求见 [数据与隐私](数据与隐私.md)。
