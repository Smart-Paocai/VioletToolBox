using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using ComboBox = System.Windows.Controls.ComboBox;

namespace WpfApp1
{
    public partial class MainWindow
    {
        private enum UiLanguage
        {
            SimplifiedChinese,
            English,
            Japanese
        }

        private static readonly IReadOnlyDictionary<string, string> EnglishUiTexts =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                // Shell and navigation
                ["紫罗兰工具箱"] = "Violet Toolbox",
                ["主页"] = "Home",
                ["投屏"] = "Screen",
                ["刷写功能"] = "Flashing",
                ["基本刷入"] = "Basic Flash",
                ["可视刷写"] = "Visual Flash",
                ["欧加线刷"] = "OPlus Flash",
                ["EDL刷写"] = "EDL Flash",
                ["降级助手"] = "Downgrade",
                ["实用功能"] = "Tools",
                ["模块专区"] = "Modules",
                ["断点续传"] = "Downloader",
                ["文件传输"] = "Files",
                ["脱机修补"] = "Offline Patch",
                ["应用管理"] = "Apps",
                ["安卓通用"] = "Android",
                ["备份助手"] = "Backup",
                ["刷机资源"] = "Resources",
                ["下载专区"] = "Downloads",
                ["Rom专区"] = "ROMs",
                ["关于"] = "About",
                ["CMD命令行"] = "CMD",
                ["设备管理器"] = "Device Mgr",
                ["正在初始化程序环境..."] = "Initializing...",

                // Home and device information
                ["设备信息"] = "Device Information",
                ["设备状态:"] = "Status:",
                ["A/B分区:"] = "A/B slot:",
                ["连接类型:"] = "Connection:",
                ["CPU厂家:"] = "CPU vendor:",
                ["设备序列号:"] = "Serial:",
                ["CPU代号:"] = "CPU code:",
                ["设备名称:"] = "Device:",
                ["CPU名称:"] = "CPU:",
                ["设备代号:"] = "Codename:",
                ["操作系统:"] = "OS:",
                ["安卓版本:"] = "Android:",
                ["解锁状态:"] = "Unlock:",
                ["内核版本:"] = "Kernel:",
                ["构建日期:"] = "Build:",
                ["电池状态"] = "Battery",
                ["存储与内存"] = "Storage & Memory",
                ["内部存储"] = "Internal Storage",
                ["运行内存"] = "Memory",
                ["快捷重启"] = "Quick Reboot",
                ["快捷工具"] = "Quick Tools",
                ["无线调试"] = "Wireless",
                ["切换槽位"] = "Switch Slot",
                ["刷新设备"] = "Refresh",
                ["更多重启指令"] = "More Reboots",
                ["设备检测"] = "Auto Detect",
                ["工具自检"] = "Self-check",
                ["多设备"] = "Multi-device",
                ["保存设备信息"] = "Save Info",
                ["全功能使用教程"] = "Full Guide",
                ["连接指南"] = "Connection Guide",
                ["选择设备"] = "Device",
                ["已连接"] = "Connected",
                ["未连接"] = "Disconnected",
                ["正在检测中"] = "Detecting...",
                ["未检测到设备"] = "No device detected",
                ["错误"] = "Error",
                ["A槽位"] = "Slot A",
                ["B槽位"] = "Slot B",
                ["已解锁"] = "Unlocked",
                ["未解锁"] = "Locked",
                ["严格模式"] = "Enforcing",
                ["宽容模式"] = "Permissive",
                ["已关闭"] = "Disabled",
                ["单击复制"] = "Click to copy",
                ["开启后持续检测 ADB 与 Fastboot 设备"] = "Continuously detect ADB and Fastboot devices",
                ["广告位招租"] = "Advertise Here",
                ["点击打开链接"] = "Click to open link",
                ["版本信息"] = "Build Info",
                ["电池温度"] = "Battery Temp",
                ["电量"] = "Battery Level",
                ["存储空间"] = "Storage",

                // Screen mirroring
                ["屏幕操作"] = "Screen Controls",
                ["强制竖屏"] = "Portrait",
                ["强制横屏"] = "Landscape",
                ["自动旋转"] = "Auto Rotate",
                ["截屏"] = "Screenshot",
                ["按键模拟"] = "Keys",
                ["返回键"] = "Back",
                ["主页键"] = "Home",
                ["多任务"] = "Recents",
                ["锁屏"] = "Lock",
                ["音量调节"] = "Volume",
                ["音量+"] = "Volume+",
                ["音量-"] = "Volume-",
                ["静音"] = "Mute",
                ["扩展选项"] = "Options",
                ["同步剪切板"] = "Clipboard",
                ["窗口置顶"] = "On Top",
                ["屏幕常亮"] = "Stay Awake",
                ["全屏启动"] = "Fullscreen",
                ["原始角度"] = "Original",
                ["投屏窗口大小"] = "Window Size",
                ["自定义大小"] = "Custom Size",
                ["开始投屏"] = "Start",
                ["结束投屏"] = "Stop",
                ["全自动投屏"] = "Auto Mirror",
                ["虚拟按键"] = "Navigation Bar",
                ["投屏参数调节"] = "Stream Settings",
                ["屏幕清晰度"] = "Bitrate",
                ["投屏帧率："] = "Max FPS:",
                ["投屏标题调节"] = "Window Title",
                ["启动槽位"] = "Active Slot",
                ["投屏日志"] = "Mirror Log",
                ["投屏实时输出..."] = "Mirror output...",

                // Flashing and partition operations
                ["常规镜像刷入"] = "Image Flashing",
                ["请选择需要刷入的文件..."] = "Select an image...",
                ["自动重启"] = "Reboot",
                ["等待FB设备"] = "Wait FB",
                ["开始刷入"] = "Flash",
                ["Bootloader 操作"] = "Bootloader",
                ["解锁/回锁指令"] = "Unlock / Lock",
                ["执行指令"] = "Execute",
                ["小米官方线刷"] = "Xiaomi ROM",
                ["刷机包目录"] = "ROM Folder",
                ["清除数据刷机"] = "Clean All",
                ["保留数据刷机"] = "Keep Data",
                ["清除数据并回锁BL"] = "Wipe + Lock",
                ["开始线刷"] = "Flash",
                ["扩展功能"] = "Utilities",
                ["格式化设备【双清】"] = "Factory Reset",
                ["擦除谷歌锁"] = "Clear Google Lock",
                ["修复ADB异常"] = "Fix ADB",
                ["强开小米USB安全设置"] = "USB Security",
                ["ADB读一加DDR版本"] = "Read DDR",
                ["ADB强开基带调试端口"] = "Diag Port",
                ["ADB切换文件传输"] = "File Mode",
                ["欧加真OCDT分析"] = "Analyze OCDT",
                ["分区表"] = "Partitions",
                ["请输入分区名称..."] = "Search partitions...",
                ["生成XML"] = "XML",
                ["保护分区"] = "Protect",
                ["名称"] = "Name",
                ["大小"] = "Size",
                ["文件路径"] = "File",
                ["执行日志"] = "Log",
                ["刷写文件"] = "Flash File",
                ["操作"] = "Actions",
                ["刷A/B槽"] = "AB",
                ["清除数据"] = "WipeData",
                ["保留数据"] = "Keep Data",
                ["跳过CRC"] = "Skip CRC",
                ["禁用DM校验"] = "Disable DM",
                ["读分区表[开机]"] = "Read (ADB)",
                ["读分区表[FB]"] = "Read (FB)",
                ["写入分区"] = "Flash",
                ["擦除分区"] = "Erase",
                ["擦除指定分区"] = "Erase Selected",
                ["备份字库"] = "Backup NV",
                ["回读分区"] = "Read Back",
                ["备份GPT"] = "Backup GPT",
                ["停止操作"] = "Stop",
                ["等待当前分区完成后停止后续操作"] = "Stop after the current partition completes",
                ["分区名称"] = "Partition",
                ["分区大小"] = "Size",
                ["槽位管理"] = "Slots",
                ["读分区表"] = "Read Table",
                ["读版本信息"] = "Read Version",
                ["机型无误，继续刷入"] = "The model is correct; continue",

                // Files, apps, payload and downloads
                ["读取应用列表"] = "Load Apps",
                ["仅看系统应用"] = "System Apps",
                ["仅显示用户应用"] = "User Apps",
                ["包名搜索"] = "Package Search",
                ["复制包名"] = "Copy Package",
                ["查看冻结应用"] = "Frozen Apps",
                ["冻结"] = "Freeze",
                ["解冻"] = "Unfreeze",
                ["提取 APK 安装包"] = "Extract APK",
                ["清除应用数据"] = "Clear Data",
                ["卸载选中应用"] = "Uninstall",
                ["运行日志"] = "Runtime Log",
                ["来源/URL"] = "Source / URL",
                ["路径/URL"] = "Path / URL",
                ["输出路径"] = "Output Folder",
                ["保存目录"] = "Save Folder",
                ["日志"] = "Log",
                ["解包Payload"] = "Extract Payload",
                ["提取镜像"] = "Extract Images",
                ["选择目录"] = "Select Folder",
                ["打开目录"] = "Open Folder",
                ["全选"] = "Select All",
                ["✓ 全选"] = "✓ Select All",
                ["清空日志"] = "Clear Log",
                ["清空列表"] = "Clear List",
                ["并发数:"] = "Threads:",
                ["图片"] = "Photos",
                ["视频"] = "Videos",
                ["通讯录"] = "Contacts",
                ["🔄 加载图片"] = "🔄 Load Photos",
                ["💾 备份选中图片"] = "💾 Back Up Selected",
                ["📥 恢复通讯录"] = "📥 Restore Contacts",
                ["镜像下载"] = "Image Download",
                ["ROM获取"] = "ROM Download",
                ["联想查包"] = "Lenovo Package Lookup",
                ["复制下载链接"] = "Copy Download Link",
                ["修复网络异常"] = "Repair Network",
                ["快捷云提取"] = "Cloud Extraction",

                // About and common actions
                ["项目作者"] = "Author",
                ["支持开发者"] = "Support Development",
                ["感谢支持"] = "Thank You",
                ["社交媒体"] = "Social Media",
                ["技术栈与开源致谢"] = "Technology & Open-source Credits",
                ["核心开发环境"] = "Core Development Stack",
                ["赞助与支持"] = "Sponsors",
                ["品牌："] = "Brand:",
                ["系列："] = "Series:",
                ["机型："] = "Model:",
                ["版本："] = "Version:",
                ["分区："] = "Partition:",
                ["路径："] = "Path:",
                ["选择"] = "Browse",
                ["开始"] = "Start",
                ["停止"] = "Stop",
                ["关闭"] = "Close",
                ["返回"] = "Back",
                ["返回上级"] = "Back",
                ["返回主页"] = "Home",
                ["继续"] = "Continue",
                ["查询"] = "Search",
                ["搜索"] = "Search",
                ["刷新"] = "Refresh",
                ["读取信息"] = "Read Info",
                ["复制链接"] = "Copy Link",
                ["加载目录"] = "Load Folder",
                ["开始安装"] = "Install",
                ["开始查询"] = "Search",
                ["开始打包"] = "Build",
                ["开始合并"] = "Merge",
                ["开始检测设备"] = "Detect Device",
                ["开始解包"] = "Extract",
                ["开始签名"] = "Sign",
                ["开始生成"] = "Generate",
                ["开始下载"] = "Download",
                ["开始修复"] = "Repair",
                ["开始制作"] = "Create",
                ["安装APK"] = "Install APK",
                ["高级选项"] = "Options",
                ["参数调节"] = "Settings",
                ["风险提示："] = "Warning:",
                ["检测中..."] = "Detecting...",
                ["解析中..."] = "Parsing...",
                ["等待开始下载..."] = "Waiting to download...",
                ["等待用户读取分区表..."] = "Waiting for partition data...",

                // Additional labels used by the specialist tool pages
                ["开发"] = "Development",
                ["（按加入时间排序）"] = "(by join date)",
                ["（查询的刷机包均为最新版）"] = "(latest packages only)",
                ["（可选）"] = "(optional)",
                ["（默认当前用户桌面）"] = "(desktop by default)",
                ["（默认即可）"] = "(default recommended)",
                ["【第一步】下载降级助手 APK"] = "Step 1: Download Assistant APK",
                ["【第二步】查询降级包"] = "Step 2: Find Downgrade Package",
                ["【第三步】下载并推送"] = "Step 3: Download and Push",
                ["安装到 Recovery"] = "Install to Recovery",
                ["安卓版本"] = "Android Version",
                ["安卓通用卡刷转线刷"] = "Android OTA to Fastboot ROM",
                ["安卓通用AK3"] = "Android AK3",
                ["版本"] = "Version",
                ["版本信息:"] = "Version:",
                ["包名"] = "Package Name",
                ["保护基带分区和数据分区不被写入"] = "Protect modem and data partitions",
                ["保护基带指纹"] = "Protect LUN5",
                ["保护数据"] = "Protect Data",
                ["保留强制加密"] = "Keep Forced Encryption",
                ["备份基带指纹"] = "Backup NV",
                ["本地降级包"] = "Local Downgrade Package",
                ["常规脱机修补模式"] = "Standard Offline Patching",
                ["初始下载链接"] = "Original Download Link",
                ["传出文件到电脑"] = "Pull File to PC",
                ["传入文件到"] = "Push File to",
                ["串口"] = "COM Port",
                ["春秋检测"] = "Chunqiu Checker",
                ["存储器"] = "Storage Device",
                ["搭配KernelSU"] = "Use with KernelSU",
                ["冻结更新"] = "Freeze Updates",
                ["额外安装LSP"] = "Install LSP Too",
                ["发送引导"] = "Send Firehose",
                ["引导文件"] = "Firehose",
                ["云端引导"] = "Cloud",
                ["自动格式化"] = "WipeData",
                ["EDL重启"] = "EDL Reboot",
                ["非链式"] = "Non-chained",
                ["分段文件："] = "Split File:",
                ["分区表校验（实验性功能）："] = "Check GPT (Beta):",
                ["分析"] = "Analyze",
                ["分析 vbmeta"] = "Analyze vbmeta",
                ["高通"] = "Qualcomm",
                ["高通工具箱"] = "Qualcomm Tools",
                ["高通修复FastbootD关键分区"] = "Qualcomm FastbootD Repair",
                ["格式化LUN"] = "Format LUN",
                ["根目录"] = "Root Directory",
                ["官方下载器"] = "Official Downloader",
                ["管理器安装包"] = "Manager APK",
                ["管理器并安装"] = "Manager and Install",
                ["过滤多余xml"] = "Filter Extra XML",
                ["合并散包super"] = "Build super from Images",
                ["合并OFP分段Super"] = "Merge Split OFP super",
                ["恢复出厂设置"] = "Factory Reset",
                ["恢复更新"] = "Restore Updates",
                ["机型"] = "Model",
                ["加载位置："] = "Loaded From:",
                ["加载云端引导..."] = "Loading Cloud Boot Image...",
                ["架构"] = "Architecture",
                ["建议线刷后"] = "Recommended after Flashing",
                ["降级包保存目录"] = "Download Folder",
                ["降级助手 APK"] = "Downgrade Assistant APK",
                ["解包"] = "Extract",
                ["解包后的文件夹"] = "Extracted Folder",
                ["解包OFP"] = "Extract OFP",
                ["解包OPS"] = "Extract OPS",
                ["解决安卓15无法安装应用"] = "Fix Android 15 App Installation",
                ["解锁状态"] = "Unlock Status",
                ["仅在开机模式下可用（需ROOT）"] = "Booted Mode Only (ROOT Required)",
                ["仅FBD"] = "FBD",
                ["镜像"] = "Image",
                ["镜像目录："] = "Image Folder:",
                ["开机状态下读取（需ROOT）"] = "Read While Booted (ROOT Required)",
                ["开启"] = "Enable",
                ["开始隐藏"] = "Hide",
                ["可用降级版本"] = "Available Downgrade Versions",
                ["控制与恢复"] = "Control and Restore",
                ["块"] = "Blocks",
                ["快捷安装"] = "Quick Install",
                ["快捷操作"] = "Quick Actions",
                ["类型："] = "Type:",
                ["联发科"] = "MediaTek",
                ["联发科修复FastbootD关键分区"] = "MediaTek FastbootD Repair",
                ["联想"] = "Lenovo",
                ["链式"] = "Chained",
                ["路径"] = "Path",
                ["魅族"] = "Meizu",
                ["密钥认证"] = "Key Authentication",
                ["鸣谢"] = "Credits",
                ["鸣谢以下成员对代码的贡献"] = "Code Contributors",
                ["模块安装"] = "Module Installation",
                ["模式"] = "Mode",
                ["目标分区"] = "Target Partition",
                ["欧加通用AK3"] = "OPlus AK3",
                ["欧加真"] = "OPlus/Realme",
                ["排除绑定指纹和基带的关键分区"] = "Exclude fingerprint/modem partitions",
                ["排除敏感文件"] = "Exclude Sensitive Files",
                ["排除无关多余"] = "Exclude Unrelated Files",
                ["品牌"] = "Brand",
                ["平台:"] = "Platform:",
                ["启动 NDM 下载器"] = "Open NDM Downloader",
                ["启动NEKO下载器"] = "Open NEKO Downloader",
                ["起始扇区"] = "Start Sector",
                ["前后端开发 & 核心架构"] = "Full-stack Development & Architecture",
                ["强开基带调试端口"] = "Diag Port",
                ["强开OEM"] = "Open OEM",
                ["AB通刷"] = "AB",
                ["强力线刷"] = "ForceFlash",
                ["强制 rootfs"] = "Force rootfs",
                ["切换"] = "Switch",
                ["切换A槽"] = "Switch SlotA",
                ["清理残留文件"] = "Clean Residual Files",
                ["请选择快捷提取方案 ↓"] = "Choose an Extraction Method ↓",
                ["请选择一个解压好的刷机包文件..."] = "Select an extracted firmware file...",
                ["请选择隐藏环境资源包7z文件"] = "Select the environment resource 7z file",
                ["区域"] = "Region",
                ["取消"] = "Cancel",
                ["全量包"] = "Full Package",
                ["全量包模式"] = "Full ROM",
                ["软件名称"] = "Software Name",
                ["散包路径："] = "Image Folder:",
                ["删除"] = "Delete",
                ["设备"] = "Device",
                ["设备报告"] = "Device Report",
                ["设备代号"] = "Codename",
                ["设备名称"] = "Device Name",
                ["设备序列号"] = "Serial Number",
                ["生成 OCDT"] = "Generate OCDT",
                ["生成TXT线刷脚本"] = "Generate TXT Flash Script",
                ["实用软件"] = "Useful Software",
                ["使用"] = "Use",
                ["使用建议"] = "Recommendations",
                ["使用新链接继续"] = "Continue with New Link",
                ["手动选择模块文件"] = "Select Module",
                ["售后包"] = "Service Package",
                ["售后包模式"] = "Service ROM",
                ["刷机驱动"] = "USB Drivers",
                ["刷写模式"] = "Flash Mode",
                ["刷写模式："] = "Flash Mode:",
                ["刷写设置"] = "Flash Settings",
                ["刷新目录"] = "Refresh Folder",
                ["双击选择存放路径"] = "Double-click to browse",
                ["搜索分区名称"] = "Search Partitions",
                ["锁定BL"] = "Lock",
                ["特别鸣谢开源项目（名称按A~Z排序）"] = "Open-source Credits (A-Z)",
                ["提取分区"] = "Extract Partition",
                ["提取或写入"] = "Extract or Flash",
                ["添加救砖模块"] = "Add Recovery Module",
                ["停止当前页面正在执行的操作"] = "Stop",
                ["停止检测设备"] = "Stop Detection",
                ["推送卡刷包"] = "Push OTA Package",
                ["脱机修补 & 全自动ROOT"] = "Offline Patching & Automatic ROOT",
                ["网络调试端口："] = "Wireless Debugging Port:",
                ["微信"] = "WeChat",
                ["文件"] = "File",
                ["文件存放"] = "File Storage",
                ["文件大小"] = "File Size",
                ["文件选择"] = "File Selection",
                ["系列"] = "Series",
                ["系统"] = "System",
                ["下载错误"] = "Download Error",
                ["下载配置"] = "Download Settings",
                ["下载隐藏环境资源包V7.0"] = "Download Environment Resources V7.0",
                ["显示"] = "Show",
                ["线程数"] = "Threads",
                ["线刷"] = "Fastboot Flash",
                ["相册目录"] = "Photo Folder",
                ["项目号"] = "Project ID",
                ["项目号填入到此处点击生成."] = "Enter the project ID, then click Generate.",
                ["写入GPT"] = "Write GPT",
                ["新版本AOSP签名"] = "New AOSP Signature",
                ["新的动态链接"] = "New Dynamic Link",
                ["新建文件"] = "New File",
                ["新建文件夹"] = "New Folder",
                ["信息"] = "Information",
                ["修补"] = "Patch",
                ["修补 vbmeta 标志"] = "Patch vbmeta Flags",
                ["修补方案"] = "Patch Method",
                ["修补模式"] = "Patch Mode",
                ["修补日志"] = "Patch Log",
                ["修复FastbootD"] = "Fix FBD",
                ["修复Super真死"] = "Fix Super",

                // Runtime status strings produced by code rather than by the XAML.
                ["等待设备连接..."] = "Waiting for device...",
                ["等待设备连接稳定..."] = "Waiting for a stable connection...",
                ["检测失败"] = "Detection failed",

                // Runtime messages routed through LocalizeUiText (log exits + dialogs).
                ["缺少输入控件"] = "Missing input control",
                ["请先选择有效的 Boot 镜像文件（文件名不限）"] = "Please select a valid Boot image file first (any file name)",
                ["请先选择有效的 AnyKernel3 压缩包"] = "Please select a valid AnyKernel3 archive first",
                ["程序目录缺少必要文件"] = "Required files are missing from the program directory",
                ["未生成新镜像"] = "No new image was generated",
                ["管理器安装包不存在..."] = "The manager installer does not exist...",
                ["修补失败...请检查文件和路径是否正确。"] = "Patching failed... Please check the files and paths.",
                ["未找到AVB私钥目录，请确认程序目录或项目根目录存在 avbtool\\tools\\pem。"] = "AVB key directory not found. Please make sure avbtool\\tools\\pem exists in the program directory or project root.",
                ["AVB签名"] = "AVB signing",
                ["修补过程中发生错误：{ex.Message}"] = "An error occurred while patching: {0}",
                ["错误：未找到fastboot工具"] = "Error: fastboot tool not found",
                ["请先选择 {displayName}。"] = "Please select {0} first.",
                ["请在Fastboot模式下使用此功能"] = "Please use this feature in Fastboot mode",
                ["无法获取当前槽位信息"] = "Unable to get the current slot info",
                ["无法解析当前槽位信息"] = "Unable to parse the current slot info",
                ["小米USB安全设置强开完成！\n\n设置已成功修改，重启设备生效"] = "Xiaomi USB security override completed!\n\nThe setting was changed successfully and takes effect after rebooting the device.",
                ["切换槽位时发生错误: {ex.Message}"] = "An error occurred while switching slots: {0}",
                ["发生内部错误：找不到日志文本框。"] = "Internal error: log text box not found.",
                ["检测到Fastboot蜡笔了！\n\n请按以下步骤操作：\n1. 长按电源键加音量减\n2. 重新进入Fastboot\n3. 重新点击开始线刷"] = "A Fastboot brick was detected!\n\nPlease do the following:\n1. Hold Power + Volume Down\n2. Enter Fastboot again\n3. Click Start flash again",
                ["提示"] = "Notice",
                ["操作失败: {ex.Message}"] = "Operation failed: {0}",
                ["警告"] = "Warning",
                ["线刷失败！\n\n错误信息：{args.Data}\n\n请检查设备连接状态、驱动程序或刷机包是否正确。"] = "Flashing failed!\n\nError: {0}\n\nPlease check the device connection, drivers, or the flash package.",
                ["小米线刷失败"] = "Xiaomi flashing failed",
                ["刷机完成！\n\n设备正在重启，请等待手机重启完成。"] = "Flashing completed!\n\nThe device is rebooting. Please wait for it to finish.",
                ["小米线刷"] = "Xiaomi flashing",
                ["检测到设备未正确进入Fastboot模式！\n\n请按以下步骤操作：\n1. 断开设备连接\n2. 重新进入Fastboot模式\n3. 连接设备后再点击开始线刷"] = "The device did not enter Fastboot mode correctly!\n\nPlease do the following:\n1. Disconnect the device\n2. Enter Fastboot mode again\n3. Reconnect the device and click Start flash",
                ["需要重新进入Fastboot模式"] = "Fastboot mode must be re-entered",
                ["小米线刷完成"] = "Xiaomi flashing completed",
                ["重命名失败"] = "Rename failed",
                ["删除失败"] = "Delete failed",
                ["启动设备检测时发生错误: {ex.Message}"] = "An error occurred while starting device detection: {0}",
                ["停止设备检测时发生错误: {ex.Message}"] = "An error occurred while stopping device detection: {0}",
                ["请先选择有效的散包路径！"] = "Please select a valid ROM folder path first!",
                ["发生异常: {ex.Message}"] = "An exception occurred: {0}",
                ["开始解析提取的分区文件..."] = "Parsing extracted partition files...",
                ["找到分区文件: {partitionName} ({fileSize})"] = "Partition file found: {0} ({1})",
                ["警告: 未找到分区文件: {partitionName}"] = "Warning: partition file not found: {0}",
                ["分区文件解析完成，共找到 {partitionList.Count} 个分区文件"] = "Partition parsing finished. {0} partition files found",
                ["解析分区文件时发生错误: {ex.Message}"] = "An error occurred while parsing partition files: {0}",
                ["已选择云解包方案，点击提取分区按钮开始云端解包"] = "Cloud unpacking selected. Click Extract partitions to start cloud unpacking.",
                ["源文件: {sourceInput}"] = "Source file: {0}",
                ["输出目录: {outputPath}"] = "Output directory: {0}",
                ["警告: 未找到分区 '{missing}'，可能该ROM中不包含此分区"] = "Warning: partition '{0}' not found; this ROM may not contain it",
                ["本次将提取 {matchedPartitions.Count} 个分区: {string.Join("] = "Extracting {0} partitions this time: {1}",
                ["正在预解压 payload.bin..."] = "Pre-unpacking payload.bin...",
                ["错误: 请输入有效的全量包链接或Payload.bin路径"] = "Error: please enter a valid full OTA link or payload.bin path",
                ["选择云解包文件的保存路径"] = "Choose a save path for the cloud-unpacked files",
                ["用户取消了文件夹选择"] = "The user cancelled the folder selection",
                ["分区信息已保存到 {partitionsInfoPath}"] = "Partition info saved to {0}",
                ["云解包完成！所有分区已提取到: {outputPath}"] = "Cloud unpacking completed! All partitions extracted to: {0}",
                ["云解包过程中发生错误: {ex.Message}"] = "An error occurred during cloud unpacking: {0}",
                ["当前无可停止的任务"] = "No running task to stop",
                ["已收到停止请求，将在当前分区刷入完成后结束任务"] = "Stop request received. The task will end after the current partition finishes flashing.",
                ["已停止任务"] = "Task stopped",
                ["错误: 请先选择Payload.bin文件或全量包Zip文件"] = "Error: select a payload.bin file or a full OTA Zip first",
                ["错误: Payload文件不存在: {payloadFilePath}"] = "Error: payload file does not exist: {0}",
                ["错误: 请先选择解包输出目录"] = "Error: select an unpack output directory first",
                ["错误: 无法创建输出目录: {ex.Message}"] = "Error: cannot create the output directory: {0}",
                ["警告：目标磁盘可用空间仅有 {availableSpaceGB} GB，建议预留 20 GB 以上的磁盘空间\n\n"] = "Warning: only {0} GB of free disk space is available; at least 20 GB is recommended\n\n",
                ["继续解包可能导致解包不完全，存在变砖风险。\n\n"] = "Continuing may unpack incompletely and risk bricking the device.\n\n",
                ["建议清理磁盘空间后再进行解包操作。\n\n"] = "It is recommended to free disk space before unpacking.\n\n",
                ["是否仍要继续解包？"] = "Do you still want to continue unpacking?",
                ["磁盘空间不足警告"] = "Low disk space warning",
                ["用户取消解包操作（磁盘空间不足）"] = "Unpacking cancelled by the user (low disk space)",
                ["警告: 磁盘空间不足但用户选择继续解包"] = "Warning: low disk space but the user chose to continue",
                ["开始解包，输出将实时显示在日志窗口中。"] = "Unpacking started. Output will stream to the log window.",
                ["源文件: {payloadFilePath}"] = "Source file: {0}",
                ["未读取到任何可解包分区"] = "No unpackable partitions were read",
                ["发现 {partitions.Count} 个分区: {string.Join("] = "Found {0} partitions: {1}",
                ["开始解包分区..."] = "Unpacking partitions...",
                ["Payload解包成功！"] = "payload.bin unpacked successfully!",
                ["解包完成，文件保存在: {outputPath}"] = "Unpacking finished. Files saved to: {0}",
                ["Payload解包过程中发生异常: {ex.Message}"] = "An exception occurred while unpacking payload.bin: {0}",
                ["已加载 {partitions.Count} 个镜像文件"] = "{0} image files loaded",
                ["蜡笔，这不是一个散包文件夹哦！"] = "Bricked - this is not a ROM folder!",
                ["当前已有欧加线刷任务正在运行"] = "An OPPO/OnePlus flashing task is already running",
                ["耗时00:00"] = "Elapsed 00:00",
                ["耗时{(int)elapsed.TotalMinutes:D2}:{elapsed.Seconds:D2}"] = "Elapsed {0}",
                ["停止主页异步设备检测"] = "Stop async device detection on Home",
                ["线刷流程异常"] = "Flashing flow error",
                ["用户选择："] = "User selection: ",
                ["强力线刷模式"] = "Aggressive flashing mode",
                ["总结刷写任务，须在FastbootD模式下刷写{fastbootdTaskCount}个分区."] = "Task summary: {0} partitions must be flashed in FastbootD mode.",
                ["A槽非逻辑分区存在刷写失败，已保留B槽活动并终止强力线刷."] = "Flashing failed for a non-logical partition on slot A; slot B stays active and aggressive flashing has been stopped.",
                ["强力线刷预处理失败，停止操作"] = "Aggressive flashing pre-processing failed; operation stopped",
                ["仅FastbootD线刷不适用于联发科设备，已安全终止任务."] = "FastbootD-only flashing does not apply to MediaTek devices; the task was stopped safely.",
                ["联发科设备不支持仅FastbootD线刷"] = "MediaTek devices do not support FastbootD-only flashing",
                ["仅FBD线刷模式"] = "FastbootD-only flashing mode",
                ["仅FBD预处理失败，停止操作"] = "FastbootD-only pre-processing failed; operation stopped",
                ["总结刷写任务，须在FastbootD模式下刷写{orderedPartitions.Count}个分区."] = "Task summary: {0} partitions must be flashed in FastbootD mode.",
                ["总结刷写任务，须在FastbootD模式下刷写{fastbootdPartitions.Count}个分区."] = "Task summary: {0} partitions must be flashed in FastbootD mode.",
                ["擦除FRP失败"] = "Failed to erase FRP",
                ["用户已取消清除数据，本次任务将跳过该步骤."] = "The user cancelled wiping data; this step will be skipped in the current task.",
                ["清除手机数据失败"] = "Failed to wipe phone data",
                ["用户已取消自动重启，本次任务将保留当前设备模式."] = "The user cancelled auto reboot; the device stays in its current mode for this task.",
                ["自动重启设备失败"] = "Failed to reboot the device automatically",
                ["线刷流程结束："] = "Flashing flow finished: ",
                ["所有分区刷写成功！"] = "All partitions flashed successfully!",
                ["有一个分区刷写失败"] = "One partition failed to flash",
                ["有{_ougaFlashPartitionFailureCount}个分区刷写失败"] = "{0} partitions failed to flash",
                ["所有任务执行完成；{failedPartitionDescription}，为了防止变砖，已自动取消自动重启!"] = "All tasks finished; {0}. To prevent bricking, auto reboot was cancelled automatically!",
                ["所有任务执行成功！"] = "All tasks completed successfully!",
                ["任务已按用户请求停止."] = "The task was stopped at the user request.",
                ["任务已取消."] = "The task was cancelled.",
                ["等待{modeName}设备连接超时"] = "Timed out waiting for a {0} device connection",
                ["A槽"] = "Slot A",
                ["B槽"] = "Slot B",
                ["未知槽位"] = "Unknown slot",
                ["当前全量包线刷流程仅支持A/B槽设备，已安全终止任务."] = "The full OTA flashing flow only supports A/B-slot devices; the task was stopped safely.",
                ["检测到非A/B槽设备"] = "A non-A/B-slot device was detected",
                ["无法可靠读取设备当前启动槽位，已安全终止任务."] = "The current boot slot could not be read reliably; the task was stopped safely.",
                ["读取设备启动槽位失败"] = "Failed to read the device boot slot",
                ["读取FastbootD分区表失败"] = "Failed to read the FastbootD partition table",
                ["已安全终止任务，用户选择的刷写文件中同时包含联发科特征文件lk和高通骁龙特征文件xbl，请使用正确的刷写文件."] = "The task was stopped safely: the selected flash files contain both the MediaTek marker file lk and the Qualcomm marker file xbl. Please use the correct flash files.",
                ["已安全终止任务，设备分区表检测结果为高通骁龙（设备连接不稳定会误判），但刷写文件中无高通特征文件xbl，刷写文件与设备处理器不匹配，若确定刷写文件与设备匹配，请检查数据线或连接接口后重试."] = "The task was stopped safely: the partition table check reports Qualcomm Snapdragon (an unstable connection can misjudge this), but the flash files contain no Qualcomm marker xbl. The files do not match the device SoC. If you are sure they match, check the cable or port and retry.",
                ["已安全终止任务，设备分区表检测结果为联发科（设备连接不稳定会误判），但刷写文件中无联发科特征文件lk，刷写文件与设备处理器不匹配，若确定刷写文件与设备匹配，请检查数据线或连接接口后重试."] = "The task was stopped safely: the partition table check reports MediaTek (an unstable connection can misjudge this), but the flash files contain no MediaTek marker lk. The files do not match the device SoC. If you are sure they match, check the cable or port and retry.",
                ["已安全终止任务，用户选择的刷写文件中不包含联发科特征文件lk和高通特征文件xbl，刷机包不完整."] = "The task was stopped safely: the selected flash files contain neither the MediaTek marker lk nor the Qualcomm marker xbl; the flash package is incomplete.",
                ["设备处理器："] = "Device SoC: ",
                ["高通骁龙"] = "Qualcomm Snapdragon",
                ["刷机包完整性提示"] = "Flash package integrity notice",
                ["识别到刷机包可能不完整"] = "The flash package may be incomplete",
                ["用户选择的刷写文件中未找到联发科特征文件lk或高通骁龙特征文件xbl，是否继续刷入？"] = "Neither the MediaTek marker lk nor the Qualcomm marker xbl was found in the selected flash files. Continue flashing?",
                ["继续刷入将使用设备分区表检测到的处理器类型，请确认刷机包完整且与当前设备匹配."] = "Flashing will use the SoC type detected from the device partition table. Please confirm the package is complete and matches this device.",
                ["取消刷入"] = "Cancel flashing",
                ["继续刷入"] = "Continue flashing",
                ["无法校验刷写目标：目标槽位无效."] = "Cannot verify the flash target: the target slot is invalid.",
                ["刷写目标槽位无效"] = "Invalid flash target slot",
                ["设备Fastboot通信链路堵塞"] = "The Fastboot communication link is stuck",
                ["请将BL锁解开后再尝试刷入!!!"] = "Unlock the bootloader before trying to flash!!!",
                ["设备Bootloader未解锁"] = "The device bootloader is not unlocked",
                ["设备当前启动槽位："] = "Current device boot slot: ",
                ["为了本次的刷写安全，请确保你的设备为A/B槽位设备，不支持非A/B槽位设备，如果你的设备为A/B槽位设备却出现此报错，请检查数据线或连接接口后重试."] = "For safe flashing, your device must be an A/B-slot device; non-A/B-slot devices are not supported. If your device is A/B-slot and you see this error, check the cable or port and retry.",
                ["设备当前启动槽位未知"] = "The current device boot slot is unknown",
                ["设备是否处于FastbootD模式..."] = "Checking whether the device is in FastbootD mode...",
                ["是"] = "Yes",
                ["否"] = "No",
                ["仅FastbootD线刷要求设备已进入FastbootD模式."] = "FastbootD-only flashing requires the device to be in FastbootD mode.",
                ["设备未处于FastbootD模式"] = "The device is not in FastbootD mode",
                ["重启设备到{targetMode}失败"] = "Failed to reboot the device to {0}",
                ["选择启动槽位"] = "Choose the boot slot",
                ["您当前选择的是AB通刷模式，请选择一个启动槽位"] = "You chose the A/B all-slot mode; please pick a boot slot",
                ["A 槽位"] = "Slot A",
                ["B 槽位"] = "Slot B",
                ["确定"] = "OK",
                ["用户取消了操作"] = "The user cancelled the operation",
                ["错误：分区表中没有已勾选且文件有效的镜像"] = "Error: no checked partition image with a valid file in the partition table",
                ["没有可执行的AB通刷任务"] = "No A/B all-slot task to run",
                ["{currentSlot.ToUpper()}槽"] = "{0} slot",
                ["错误：缺少fastboot.exe"] = "Error: fastboot.exe is missing",
                ["缺少fastboot.exe"] = "fastboot.exe is missing",
                ["解析或清理COW快照分区失败"] = "Failed to parse or clean up COW snapshot partitions",
                ["总结刷写任务，AB通刷共 \n 个分区任务."] = "Task summary: the A/B all-slot flow has {0} partition tasks in total.",
                ["删除逻辑分区{partA}失败"] = "Failed to delete the logical partition {0}",
                ["删除逻辑分区{partB}失败"] = "Failed to delete the logical partition {0}",
                ["创建逻辑分区{targetName}失败"] = "Failed to create the logical partition {0}",
                ["当前槽位与目标一致，跳过分区重建..."] = "The current slot already matches the target; skipping partition rebuild...",
                ["AB通刷流程异常"] = "A/B all-slot flow error",
                ["开始修复FastbootD..."] = "Starting FastbootD repair...",
                ["错误: 未找到fastboot.exe文件"] = "Error: fastboot.exe file not found",
                ["错误: 选择的文件夹路径不存在，请重新选择"] = "Error: the selected folder path does not exist; please choose again",
                ["错误: 没有任何分区刷入成功，修复失败"] = "Error: no partition flashed successfully; repair failed",
                ["错误: 文件夹不存在: {folderPath}"] = "Error: folder does not exist: {0}",
                ["正在解析分区文件..."] = "Parsing partition files...",
                ["成功加载 {partitions.Count} 个分区文件"] = "{0} partition files loaded successfully",
                ["加载分区文件失败: {ex.Message}"] = "Failed to load partition files: {0}",
                ["错误: 请选择或输入要提取的分区名称"] = "Error: select or enter a partition name to extract",
                ["已在桌面创建Smart Tool Download文件夹"] = "Created the Smart Tool Download folder on the desktop",
                ["使用现有的Smart Tool Download文件夹"] = "Using the existing Smart Tool Download folder",
                ["检测到高通修复FastbootD关键分区模式"] = "Qualcomm FastbootD critical-partition repair mode detected",
                ["将自动提取以下分区: {string.Join("] = "The following partitions will be extracted automatically: {0}",
                ["保存路径: {selectedOutputPath}"] = "Save path: {0}",
                ["错误: 请先选择Payload.bin文件、全量包ZIP文件，或输入有效的全量包链接"] = "Error: select a payload.bin file, a full OTA ZIP, or enter a valid full OTA link first",
                ["高通修复FastbootD关键分区提取完成！"] = "Qualcomm FastbootD critical-partition extraction completed!",
                ["检测到联发科修复FastbootD关键分区模式"] = "MediaTek FastbootD critical-partition repair mode detected",
                ["联发科修复FastbootD关键分区提取完成！"] = "MediaTek FastbootD critical-partition extraction completed!",
                ["分区 {partitionName} 提取完成！"] = "Partition {0} extracted!",
                ["提取分区过程中发生错误: {ex.Message}"] = "An error occurred while extracting partitions: {0}",
                ["提取分区 {partitionName} 时发生错误: {ex.Message}"] = "An error occurred while extracting partition {0}: {1}",
                ["刷写成功"] = "Flashed successfully",
                ["当前有刷写任务正在运行，暂时无法执行ARB熔断检测"] = "A flashing task is running; the ARB anti-rollback check cannot run right now",
                ["检测当前设备是否熔断"] = "Check whether the current device is anti-rollback fused",
                ["检测固件包是否熔断"] = "Check whether the firmware package is anti-rollback fused",
                ["请选择固件包中的xbl_config.img文件"] = "Select the xbl_config.img file from the firmware package",
                ["未选择文件"] = "No file selected",
                ["请先选择有效的xbl_config.img文件"] = "Select a valid xbl_config.img file first",
                ["请选择本地固件包中的xbl.config.img文件："] = "Select the xbl.config.img file from a local firmware package:",
                ["熔断机制只存在于骁龙设备的8Elite处理器及以下，天玑处理器的设备不存在熔断机制，可任意降级，骁龙熔断设备降级非熔断版本会导致黑砖！"] = "The anti-rollback fuse only exists on Snapdragon devices up to the 8 Elite SoC; MediaTek devices have no fuse and can be downgraded freely. Downgrading a fused Snapdragon device to a non-fused version bricks it!",
                ["开始检测"] = "Start check",
                ["已完成"] = "Completed",
                ["错误：无法检测当前槽位"] = "Error: cannot detect the current slot",
                ["蜡笔了，Super真死！"] = "Bricked - Super is truly dead!",
                ["正在重新创建逻辑分区..."] = "Recreating logical partitions...",
                ["启动 fastboot 失败"] = "Failed to start fastboot",
                ["本次槽位查询无返回，继续使用任务已确认槽位."] = "This slot query returned nothing; the slot confirmed by the task will be used.",
                ["未找到槽位信息"] = "Slot info not found",
                ["获取槽位信息超时，继续使用任务已确认槽位."] = "Getting slot info timed out; the slot confirmed by the task will be used.",
                ["获取槽位信息超时"] = "Getting slot info timed out",
                ["槽位查询异常，继续使用任务已确认槽位."] = "The slot query errored; the slot confirmed by the task will be used.",
                ["删除逻辑分区失败"] = "Failed to delete a logical partition",
                ["创建逻辑分区失败"] = "Failed to create a logical partition",
                ["无法确认额外分区目标槽位，已跳过额外分区刷写."] = "Could not confirm the target slot for extra partitions; extra partition flashing was skipped.",
                ["刷入失败"] = "Flashing failed",
                ["解析刷机包对应机型失败，跳过解析步骤..."] = "Failed to resolve the device model of the package; skipping that step...",
                ["正在判断刷机包对应的机型..."] = "Determining the device model of the package...",
                ["刷错包会导致设备黑砖，5秒后开始解包..."] = "Flashing a wrong package bricks the device. Unpacking starts in 5 seconds...",
                ["请先选择要刷写的分区"] = "Select partitions to flash first",
                ["请至少选择一个分区进行刷写"] = "Select at least one partition to flash",
                ["请先选择散包文件夹"] = "Select the ROM folder first",
                ["散包文件夹不存在"] = "The ROM folder does not exist",
                ["开始合并散包为super..."] = "Merging the ROM folder into super...",
                ["合并super失败"] = "Merging super failed",
                ["Super镜像构建成功"] = "super image built successfully",
                ["开始清理残留分区文件/文件夹..."] = "Cleaning up leftover partition files/folders...",
                ["清理完成"] = "Cleanup completed",
                ["开始过滤多余XML文件..."] = "Filtering out extra XML files...",
                ["检测到刷机包已合并，跳过制作步骤..."] = "The package is already merged; skipping super building...",
                ["刷写super失败"] = "Flashing super failed",
                ["未找到super.img文件"] = "super.img file not found",
                ["单次传输数据较大，等待设备冷却中..."] = "Large transfer in progress; waiting for the device to cool down...",
                ["剩余时间：120秒"] = "Time remaining: 120s",
                ["剩余时间：{remaining}秒"] = "Time remaining: {0}s",
                ["设备冷却完成"] = "Device cooldown finished",
                ["无法重启到FastbootD模式"] = "Cannot reboot to FastbootD mode",
                ["正在获取设备槽位信息..."] = "Getting device slot info...",
                ["无法获取设备槽位，默认使用槽位a"] = "Cannot get the device slot; using slot a by default",
                ["无法重启到FastbootD模式，请尝试修复FastbootD"] = "Cannot reboot to FastbootD mode; try repairing FastbootD",
                ["无法重启到Fastboot模式"] = "Cannot reboot to Fastboot mode",
                ["请开启FBD模式开关"] = "Please turn on the FBD mode switch",
                ["启动全自动救砖模式"] = "Starting fully automatic unbrick mode",
                ["用户取消了机型选择"] = "The user cancelled the model selection",
                ["无法识别所选机型，请重新选择"] = "The selected model cannot be recognized; please choose again",
                ["ROM专区暂未收录该机型的售后包版本"] = "The ROM zone does not yet include a service package for this model",
                ["用户取消了版本选择"] = "The user cancelled the version selection",
                ["当前版本没有可用的售后包下载链接"] = "The current version has no available service package download link",
                ["用户取消了路径选择"] = "The user cancelled the path selection",
                ["磁盘空间检查通过"] = "Disk space check passed",
                ["开始下载刷机包..."] = "Downloading the flash package...",
                ["下载失败"] = "Download failed",
                ["下载完成"] = "Download completed",
                ["开始解压刷机包..."] = "Extracting the flash package...",
                ["解压失败"] = "Extraction failed",
                ["解压完成"] = "Extraction completed",
                ["已删除压缩包"] = "Archive deleted",
                ["正在加载分区列表..."] = "Loading the partition list...",
                ["刷机包准备完成，开始刷写..."] = "Package ready; flashing starts...",
                ["无法获取设备变量信息..."] = "Cannot get device variable info...",
                ["错误: 选择的文件夹不存在！"] = "Error: the selected folder does not exist!",
                ["错误: 加载镜像文件时发生错误: {ex.Message}"] = "Error: an error occurred while loading image files: {0}",
                ["云端引导加载失败"] = "Failed to load the cloud guide",
                ["下载云端引导: {option.DisplayName}"] = "Downloading the cloud guide: {0}",
                ["[PORT-WAIT] {candidate} 已枚举但暂时被占用，150ms 后确认一次"] = "[PORT-WAIT] {0} is enumerated but temporarily busy; re-checking in 150ms",
                ["等待端口...{remainingSeconds}s"] = "Waiting for port... {0}s",
                ["选择GPT备份保存目录"] = "Choose a save directory for the GPT backup",
                ["选择基带指纹备份保存目录"] = "Choose a save directory for the baseband fingerprint backup",
                ["设备启动槽位"] = "Device boot slot",
                ["当前槽位"] = "Current slot",
                ["未读取"] = "Not read",
                ["请先读取设备当前槽位"] = "Read the current device slot first",
                ["读取当前槽位"] = "Read the current slot",
                ["切换至 A 槽位"] = "Switch to slot A",
                ["切换至 B 槽位"] = "Switch to slot B",
                ["切换操作会修改所有 LUN 的主 GPT，请确认引导与设备匹配。"] = "Switching rewrites the primary GPT of every LUN. Please confirm the bootloader matches the device.",
                ["正在读取当前槽位..."] = "Reading the current slot...",
                ["当前设备正在使用 {slot.ToUpperInvariant()} 槽位"] = "The device is currently using slot {0}",
                ["读取失败"] = "Read failed",
                ["正在切换至 {targetSlot.ToUpperInvariant()} 槽位..."] = "Switching to slot {0}...",
                ["槽位切换完成，当前为 {switchedSlot.ToUpperInvariant()} 槽位"] = "Slot switch completed; now using slot {0}",
                ["请先读取分区表。"] = "Read the partition table first.",
                ["当前分区表中未识别到 LUN。"] = "No LUN was recognized in the current partition table.",
                ["此操作将清零所选 LUN 内所有分区的头部，并擦除主、备 GPT。此操作为高危操作，请提前备份重要分区！"] = "This zeroes the headers of all partitions in the selected LUN and erases the primary and backup GPT. This is a high-risk operation; back up important partitions first!",
                ["确认"] = "Confirm",
                ["请至少选择一个 LUN。"] = "Select at least one LUN.",
                ["设备版本信息"] = "Device version info",
                ["读取完成"] = "Read completed",
                ["连接串口{portName}..."] = "Connecting serial port {0}...",
                ["设备连接："] = "Device connection: ",
                ["选择分区导出目录"] = "Choose an export directory for partitions",
                ["请勾选要读取的分区。"] = "Check the partitions to read.",
                ["请先读取分区表或加载刷机包。"] = "Read the partition table or load a flash package first.",
                ["请勾选要擦除的分区。"] = "Check the partitions to erase.",
                ["确定要擦除选中的分区吗？"] = "Erase the selected partitions?",
                ["速度: {_payloadCurrentSpeed}  |  耗时: {elapsed}"] = "Speed: {0}  |  Elapsed: {1}",
                ["选择降级助手 APK"] = "Choose the downgrade assistant APK",
                                ["设备需要有ROOT，然后打开ROOT管理器，并给予'shell' ROOT权限，点击开始检测后程序会自动检测设备当前设备是否熔断."] = "The device needs ROOT. Open the ROOT manager and grant ROOT permission to 'shell'; after clicking Start check, the program detects whether the device is anti-rollback fused.",
            };

        // Japanese UI texts. The keys are the Simplified Chinese source strings, so this table
        // stays in sync with EnglishUiTexts and can be extended the same way.
        private static readonly IReadOnlyDictionary<string, string> JapaneseUiTexts =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                // Shell and navigation
                ["紫罗兰工具箱"] = "紫羅蘭ツールボックス",
                ["主页"] = "ホーム",
                ["投屏"] = "画面ミラーリング",
                ["刷写功能"] = "フラッシュ",
                ["基本刷入"] = "基本フラッシュ",
                ["可视刷写"] = "ビジュアルフラッシュ",
                ["欧加线刷"] = "OPPO / OnePlus",
                ["EDL刷写"] = "EDL フラッシュ",
                ["降级助手"] = "ダウングレード支援",
                ["实用功能"] = "ツール",
                ["模块专区"] = "モジュール",
                ["断点续传"] = "レジュームダウンロード",
                ["文件传输"] = "ファイル転送",
                ["脱机修补"] = "オフラインパッチ",
                ["应用管理"] = "アプリ管理",
                ["安卓通用"] = "Android 共通ツール",
                ["备份助手"] = "バックアップ",
                ["刷机资源"] = "フラッシュリソース",
                ["下载专区"] = "ダウンロード",
                ["Rom专区"] = "ROM センター",
                ["关于"] = "このアプリについて",
                ["CMD命令行"] = "CMD",
                ["设备管理器"] = "デバイスマネージャー",
                ["正在初始化程序环境..."] = "初期化中...",

                // Home and device information
                ["设备信息"] = "端末情報",
                ["设备状态:"] = "状態:",
                ["A/B分区:"] = "A/B スロット:",
                ["连接类型:"] = "接続:",
                ["CPU厂家:"] = "CPU ベンダー:",
                ["设备序列号:"] = "シリアル:",
                ["CPU代号:"] = "CPU コード:",
                ["设备名称:"] = "端末名:",
                ["CPU名称:"] = "CPU:",
                ["设备代号:"] = "コードネーム:",
                ["操作系统:"] = "OS:",
                ["安卓版本:"] = "Android:",
                ["解锁状态:"] = "ロック状態:",
                ["内核版本:"] = "カーネル:",
                ["构建日期:"] = "ビルド日時:",
                ["电池状态"] = "バッテリー",
                ["存储与内存"] = "ストレージとメモリ",
                ["内部存储"] = "内部ストレージ",
                ["运行内存"] = "メモリ",
                ["快捷重启"] = "クイック再起動",
                ["快捷工具"] = "クイックツール",
                ["无线调试"] = "ワイヤレスデバッグ",
                ["切换槽位"] = "スロット切替",
                ["刷新设备"] = "更新",
                ["更多重启指令"] = "その他の再起動",
                ["设备检测"] = "自動検出",
                ["工具自检"] = "セルフチェック",
                ["多设备"] = "マルチデバイス",
                ["保存设备信息"] = "情報を保存",
                ["全功能使用教程"] = "使い方ガイド",
                ["连接指南"] = "接続ガイド",
                ["选择设备"] = "デバイス",
                ["已连接"] = "接続済み",
                ["未连接"] = "未接続",
                ["正在检测中"] = "検出中...",
                ["未检测到设备"] = "デバイスが見つかりません",
                ["错误"] = "エラー",
                ["A槽位"] = "スロット A",
                ["B槽位"] = "スロット B",
                ["已解锁"] = "解除済み",
                ["未解锁"] = "ロック中",
                ["严格模式"] = "Enforcing",
                ["宽容模式"] = "Permissive",
                ["已关闭"] = "無効",
                ["单击复制"] = "クリックでコピー",
                ["开启后持续检测 ADB 与 Fastboot 设备"] = "ADB と Fastboot デバイスを常時検出します",
                ["广告位招租"] = "広告掲載募集中",
                ["点击打开链接"] = "クリックでリンクを開く",
                ["版本信息"] = "ビルド情報",
                ["电池温度"] = "バッテリー温度",
                ["电量"] = "バッテリー残量",
                ["存储空间"] = "ストレージ",

                // Screen mirroring
                ["屏幕操作"] = "画面操作",
                ["强制竖屏"] = "縦画面",
                ["强制横屏"] = "横画面",
                ["自动旋转"] = "自動回転",
                ["截屏"] = "スクリーンショット",
                ["按键模拟"] = "キー操作",
                ["返回键"] = "戻る",
                ["主页键"] = "ホーム",
                ["多任务"] = "タスク",
                ["锁屏"] = "ロック",
                ["音量调节"] = "音量",
                ["音量+"] = "音量+",
                ["音量-"] = "音量-",
                ["静音"] = "ミュート",
                ["扩展选项"] = "オプション",
                ["同步剪切板"] = "クリップボード同期",
                ["窗口置顶"] = "最前面",
                ["屏幕常亮"] = "常時点灯",
                ["全屏启动"] = "全画面で起動",
                ["原始角度"] = "元の角度",
                ["投屏窗口大小"] = "ウィンドウサイズ",
                ["自定义大小"] = "カスタムサイズ",
                ["开始投屏"] = "開始",
                ["结束投屏"] = "停止",
                ["全自动投屏"] = "自動ミラーリング",
                ["虚拟按键"] = "ナビゲーションバー",
                ["投屏参数调节"] = "ミラーリング設定",
                ["屏幕清晰度"] = "ビットレート",
                ["投屏帧率："] = "最大 FPS:",
                ["投屏标题调节"] = "ウィンドウタイトル",
                ["启动槽位"] = "起動スロット",
                ["投屏日志"] = "ミラーリングログ",
                ["投屏实时输出..."] = "ミラーリング出力...",

                // Flashing and partition operations
                ["常规镜像刷入"] = "イメージ書き込み",
                ["请选择需要刷入的文件..."] = "イメージを選択...",
                ["自动重启"] = "自動再起動",
                ["等待FB设备"] = "FB 待機",
                ["开始刷入"] = "書き込み",
                ["Bootloader 操作"] = "Bootloader",
                ["解锁/回锁指令"] = "ロック解除 / 再ロック",
                ["执行指令"] = "実行",
                ["小米官方线刷"] = "Xiaomi 公式フラッシュ",
                ["刷机包目录"] = "ROM フォルダ",
                ["清除数据刷机"] = "データ消去してフラッシュ",
                ["保留数据刷机"] = "データ保持してフラッシュ",
                ["清除数据并回锁BL"] = "消去 + 再ロック",
                ["开始线刷"] = "書き込み",
                ["扩展功能"] = "ユーティリティ",
                ["格式化设备【双清】"] = "初期化",
                ["擦除谷歌锁"] = "Google ロック解除",
                ["修复ADB异常"] = "ADB 修復",
                ["强开小米USB安全设置"] = "USB セキュリティ",
                ["ADB读一加DDR版本"] = "DDR 読み取り",
                ["ADB强开基带调试端口"] = "Diag ポート",
                ["ADB切换文件传输"] = "ファイルモード",
                ["欧加真OCDT分析"] = "OCDT 解析",
                ["分区表"] = "パーティション表",
                ["请输入分区名称..."] = "パーティション検索...",
                ["生成XML"] = "XML 生成",
                ["保护分区"] = "保護",
                ["名称"] = "名前",
                ["大小"] = "サイズ",
                ["文件路径"] = "ファイルパス",
                ["执行日志"] = "ログ",
                ["刷写文件"] = "書き込みファイル",
                ["操作"] = "操作",
                ["刷A/B槽"] = "A/B 両スロット",
                ["清除数据"] = "データ消去",
                ["保留数据"] = "データ保持",
                ["跳过CRC"] = "CRC スキップ",
                ["禁用DM校验"] = "DM 検証を無効化",
                ["读分区表[开机]"] = "読取 (ADB)",
                ["读分区表[FB]"] = "読取 (FB)",
                ["写入分区"] = "書き込み",
                ["擦除分区"] = "消去",
                ["擦除指定分区"] = "選択を消去",
                ["备份字库"] = "全パーティションをバックアップ",
                ["回读分区"] = "読み戻し",
                ["备份GPT"] = "GPT バックアップ",
                ["停止操作"] = "停止",
                ["等待当前分区完成后停止后续操作"] = "現在のパーティション完了後に停止します",
                ["分区名称"] = "パーティション",
                ["分区大小"] = "サイズ",
                ["槽位管理"] = "スロット",
                ["读分区表"] = "パーティション表を読取",
                ["读版本信息"] = "バージョン読取",
                ["机型无误，继续刷入"] = "機種は一致しています。続行します",

                // Files, apps, payload and downloads
                ["读取应用列表"] = "アプリ一覧",
                ["仅看系统应用"] = "システムアプリ",
                ["仅显示用户应用"] = "ユーザーアプリ",
                ["包名搜索"] = "パッケージ検索",
                ["复制包名"] = "パッケージ名をコピー",
                ["查看冻结应用"] = "凍結アプリ",
                ["冻结"] = "凍結",
                ["解冻"] = "凍結解除",
                ["提取 APK 安装包"] = "APK 抽出",
                ["清除应用数据"] = "データ消去",
                ["卸载选中应用"] = "アンインストール",
                ["运行日志"] = "実行ログ",
                ["来源/URL"] = "取得元 / URL",
                ["路径/URL"] = "パス / URL",
                ["输出路径"] = "出力先",
                ["保存目录"] = "保存先",
                ["日志"] = "ログ",
                ["解包Payload"] = "Payload 展開",
                ["提取镜像"] = "イメージ抽出",
                ["选择目录"] = "フォルダ選択",
                ["打开目录"] = "フォルダを開く",
                ["全选"] = "すべて選択",
                ["✓ 全选"] = "✓ すべて選択",
                ["清空日志"] = "ログを消去",
                ["清空列表"] = "リストを消去",
                ["并发数:"] = "スレッド数:",
                ["图片"] = "写真",
                ["视频"] = "動画",
                ["通讯录"] = "連絡先",
                ["🔄 加载图片"] = "🔄 写真を読み込む",
                ["💾 备份选中图片"] = "💾 選択をバックアップ",
                ["📥 恢复通讯录"] = "📥 連絡先を復元",
                ["镜像下载"] = "イメージ取得",
                ["ROM获取"] = "ROM 取得",
                ["联想查包"] = "Lenovo パッケージ検索",
                ["复制下载链接"] = "リンクをコピー",
                ["修复网络异常"] = "ネットワーク修復",
                ["快捷云提取"] = "クラウド抽出",

                // About and common actions
                ["项目作者"] = "作者",
                ["支持开发者"] = "開発を支援",
                ["感谢支持"] = "ありがとうございます",
                ["社交媒体"] = "SNS",
                ["技术栈与开源致谢"] = "技術スタックと OSS クレジット",
                ["核心开发环境"] = "開発環境",
                ["赞助与支持"] = "スポンサー",
                ["品牌："] = "ブランド:",
                ["系列："] = "シリーズ:",
                ["机型："] = "機種:",
                ["版本："] = "バージョン:",
                ["分区："] = "パーティション:",
                ["路径："] = "パス:",
                ["选择"] = "参照",
                ["开始"] = "開始",
                ["停止"] = "停止",
                ["关闭"] = "閉じる",
                ["返回"] = "戻る",
                ["返回上级"] = "上の階層へ",
                ["返回主页"] = "ホーム",
                ["继续"] = "続行",
                ["查询"] = "検索",
                ["搜索"] = "検索",
                ["刷新"] = "更新",
                ["读取信息"] = "情報を読み取る",
                ["复制链接"] = "リンクをコピー",
                ["加载目录"] = "フォルダを読み込む",
                ["开始安装"] = "インストール",
                ["开始查询"] = "検索",
                ["开始打包"] = "作成",
                ["开始合并"] = "結合",
                ["开始检测设备"] = "デバイス検出",
                ["开始解包"] = "展開",
                ["开始签名"] = "署名",
                ["开始生成"] = "生成",
                ["开始下载"] = "ダウンロード",
                ["开始修复"] = "修復",
                ["开始制作"] = "作成",
                ["安装APK"] = "APK をインストール",
                ["高级选项"] = "詳細設定",
                ["参数调节"] = "設定",
                ["风险提示："] = "リスクについて:",
                ["检测中..."] = "検出中...",
                ["解析中..."] = "解析中...",
                ["等待开始下载..."] = "ダウンロード待機中...",
                ["等待用户读取分区表..."] = "パーティション情報の読み取りを待機中...",

                // Additional labels used by the specialist tool pages
                ["开发"] = "開発",
                ["（按加入时间排序）"] = "（参加順）",
                ["（查询的刷机包均为最新版）"] = "（最新版のみ）",
                ["（可选）"] = "（任意）",
                ["（默认当前用户桌面）"] = "（既定ではデスクトップ）",
                ["（默认即可）"] = "（既定のままで可）",
                ["【第一步】下载降级助手 APK"] = "手順 1: ダウングレード支援 APK を取得",
                ["【第二步】查询降级包"] = "手順 2: ダウングレードパッケージを検索",
                ["【第三步】下载并推送"] = "手順 3: 取得して転送",
                ["安装到 Recovery"] = "Recovery へインストール",
                ["安卓版本"] = "Android バージョン",
                ["安卓通用卡刷转线刷"] = "Android OTA から Fastboot ROM へ",
                ["安卓通用AK3"] = "Android AK3",
                ["版本"] = "バージョン",
                ["版本信息:"] = "バージョン:",
                ["包名"] = "パッケージ名",
                ["保护基带分区和数据分区不被写入"] = "モデムとデータのパーティションを保護します",
                ["保护基带指纹"] = "LUN5 を保護",
                ["保护数据"] = "データを保護",
                ["保留强制加密"] = "強制暗号化を維持",
                ["备份基带指纹"] = "NV バックアップ",
                ["本地降级包"] = "ローカルパッケージ",
                ["常规脱机修补模式"] = "通常のオフラインパッチ",
                ["初始下载链接"] = "元のダウンロードリンク",
                ["传出文件到电脑"] = "PC へファイルを取得",
                ["传入文件到"] = "ファイル転送先：",
                ["串口"] = "COM ポート",
                ["春秋检测"] = "春秋检测",
                ["存储器"] = "ストレージデバイス",
                ["搭配KernelSU"] = "KernelSU と併用",
                ["冻结更新"] = "更新を凍結",
                ["额外安装LSP"] = "LSP もインストール",
                ["发送引导"] = "Firehose を送信",
                ["引导文件"] = "Firehose",
                ["云端引导"] = "クラウド",
                ["自动格式化"] = "自動フォーマット",
                ["EDL重启"] = "EDL 再起動",
                ["非链式"] = "非チェーン",
                ["分段文件："] = "分割ファイル:",
                ["分区表校验（实验性功能）："] = "GPT 検証 (ベータ):",
                ["分析"] = "解析",
                ["分析 vbmeta"] = "vbmeta を解析",
                ["高通"] = "Qualcomm",
                ["高通工具箱"] = "Qualcomm ツール",
                ["高通修复FastbootD关键分区"] = "Qualcomm FastbootD 修復",
                ["格式化LUN"] = "LUN フォーマット",
                ["根目录"] = "ルートディレクトリ",
                ["官方下载器"] = "公式ダウンローダー",
                ["管理器安装包"] = "マネージャー APK",
                ["管理器并安装"] = "マネージャーをインストール",
                ["过滤多余xml"] = "不要な XML を除外",
                ["合并散包super"] = "イメージから super を作成",
                ["合并OFP分段Super"] = "分割 OFP super を結合",
                ["恢复出厂设置"] = "初期化",
                ["恢复更新"] = "更新を再開",
                ["机型"] = "機種",
                ["加载位置："] = "読み込み元:",
                ["加载云端引导..."] = "クラウドイメージを読み込み中...",
                ["架构"] = "アーキテクチャ",
                ["建议线刷后"] = "書き込み後に推奨",
                ["降级包保存目录"] = "ダウンロード先",
                ["降级助手 APK"] = "ダウングレード支援 APK",
                ["解包"] = "展開",
                ["解包后的文件夹"] = "展開先フォルダ",
                ["解包OFP"] = "OFP を展開",
                ["解包OPS"] = "OPS を展開",
                ["解决安卓15无法安装应用"] = "Android 15 のアプリ導入問題を修復",
                ["解锁状态"] = "ロック状態",
                ["仅在开机模式下可用（需ROOT）"] = "起動中のみ（ROOT 必須）",
                ["仅FBD"] = "FBD のみ",
                ["镜像"] = "イメージ",
                ["镜像目录："] = "イメージフォルダ:",
                ["开机状态下读取（需ROOT）"] = "起動中に読み取り（ROOT 必須）",
                ["开启"] = "有効",
                ["开始隐藏"] = "隠す",
                ["可用降级版本"] = "利用可能なダウングレード版",
                ["控制与恢复"] = "制御と復元",
                ["块"] = "ブロック",
                ["快捷安装"] = "クイックインストール",
                ["快捷操作"] = "クイック操作",
                ["类型："] = "種類:",
                ["联发科"] = "MediaTek",
                ["联发科修复FastbootD关键分区"] = "MediaTek FastbootD 修復",
                ["联想"] = "Lenovo",
                ["链式"] = "チェーン",
                ["路径"] = "パス",
                ["魅族"] = "Meizu",
                ["密钥认证"] = "鍵認証",
                ["鸣谢"] = "クレジット",
                ["鸣谢以下成员对代码的贡献"] = "コード貢献者",
                ["模块安装"] = "モジュールのインストール",
                ["模式"] = "モード",
                ["目标分区"] = "対象パーティション",
                ["欧加通用AK3"] = "OPlus AK3",
                ["欧加真"] = "OPlus / Realme",
                ["排除绑定指纹和基带的关键分区"] = "指紋とモデムのパーティションを除外します",
                ["排除敏感文件"] = "機密ファイルを除外",
                ["排除无关多余"] = "不要なファイルを除外",
                ["品牌"] = "ブランド",
                ["平台:"] = "プラットフォーム:",
                ["启动 NDM 下载器"] = "NDM ダウンローダーを起動",
                ["启动NEKO下载器"] = "NEKO ダウンローダーを起動",
                ["起始扇区"] = "開始セクター",
                ["前后端开发 & 核心架构"] = "開発 & アーキテクチャ",
                ["强开基带调试端口"] = "Diag ポート",
                ["强开OEM"] = "OEM を有効化",
                ["AB通刷"] = "A/B 両スロット",
                ["强力线刷"] = "強制書き込み",
                ["强制 rootfs"] = "rootfs を強制",
                ["切换"] = "切替",
                ["切换A槽"] = "スロット A に切替",
                ["清理残留文件"] = "残存ファイルを削除",
                ["请选择快捷提取方案 ↓"] = "抽出方法を選択 ↓",
                ["请选择一个解压好的刷机包文件..."] = "展開済みのファームウェアを選択...",
                ["请选择隐藏环境资源包7z文件"] = "環境リソースの 7z ファイルを選択",
                ["区域"] = "地域",
                ["取消"] = "キャンセル",
                ["全量包"] = "フルパッケージ",
                ["全量包模式"] = "フル ROM",
                ["软件名称"] = "ソフト名",
                ["散包路径："] = "イメージフォルダ:",
                ["删除"] = "削除",
                ["设备"] = "端末",
                ["设备报告"] = "デバイスレポート",
                ["设备代号"] = "コードネーム",
                ["设备名称"] = "端末名",
                ["设备序列号"] = "端末シリアル番号",
                ["生成 OCDT"] = "OCDT を生成",
                ["生成TXT线刷脚本"] = "TXT フラッシュスクリプトを生成",
                ["实用软件"] = "便利なソフト",
                ["使用"] = "使用",
                ["使用建议"] = "推奨事項",
                ["使用新链接继续"] = "新しいリンクで続行",
                ["手动选择模块文件"] = "モジュールを選択",
                ["售后包"] = "サービスパッケージ",
                ["售后包模式"] = "サービス ROM",
                ["刷机驱动"] = "USB ドライバー",
                ["刷写模式"] = "フラッシュモード",
                ["刷写模式："] = "フラッシュモード:",
                ["刷写设置"] = "フラッシュ設定",
                ["刷新目录"] = "フォルダを更新",
                ["双击选择存放路径"] = "ダブルクリックで選択",
                ["搜索分区名称"] = "パーティション検索",
                ["锁定BL"] = "ロック",
                ["特别鸣谢开源项目（名称按A~Z排序）"] = "OSS クレジット (A-Z)",
                ["提取分区"] = "パーティション抽出",
                ["提取或写入"] = "抽出または書き込み",
                ["添加救砖模块"] = "復旧モジュールを追加",
                ["停止当前页面正在执行的操作"] = "停止",
                ["停止检测设备"] = "検出を停止",
                ["推送卡刷包"] = "OTA パッケージを転送",
                ["脱机修补 & 全自动ROOT"] = "オフラインパッチ & 自動 ROOT",
                ["网络调试端口："] = "ワイヤレスデバッグポート:",
                ["微信"] = "WeChat",
                ["文件"] = "ファイル",
                ["文件存放"] = "ファイル保存先",
                ["文件大小"] = "ファイルサイズ",
                ["文件选择"] = "ファイル選択",
                ["系列"] = "シリーズ",
                ["系统"] = "システム",
                ["下载错误"] = "ダウンロードエラー",
                ["下载配置"] = "ダウンロード設定",
                ["下载隐藏环境资源包V7.0"] = "環境リソース V7.0 を取得",
                ["显示"] = "表示",
                ["线程数"] = "スレッド数",
                ["线刷"] = "Fastboot フラッシュ",
                ["相册目录"] = "写真フォルダ",
                ["项目号"] = "プロジェクト ID",
                ["项目号填入到此处点击生成."] = "プロジェクト ID を入力して生成をクリックしてください。",
                ["写入GPT"] = "GPT を書き込み",
                ["新版本AOSP签名"] = "新しい AOSP 署名",
                ["新的动态链接"] = "新しい動的リンク",
                ["新建文件"] = "新規ファイル",
                ["新建文件夹"] = "新規フォルダ",
                ["信息"] = "情報",
                ["修补"] = "パッチ",
                ["修补 vbmeta 标志"] = "vbmeta フラグをパッチ",
                ["修补方案"] = "パッチ方式",
                ["修补模式"] = "パッチモード",
                ["修补日志"] = "パッチログ",
                ["修复FastbootD"] = "FBD 修復",
                ["修复Super真死"] = "Super 修復",

                // Runtime status strings produced by code rather than by the XAML.
                ["等待设备连接..."] = "デバイス接続を待機中...",
                ["等待设备连接稳定..."] = "デバイス接続の安定を待機中...",
                ["检测失败"] = "検出に失敗しました",

                // Runtime messages routed through LocalizeUiText (log exits + dialogs).

                // Runtime messages routed through LocalizeUiText (log exits + dialogs).
                ["缺少输入控件"] = "入力コントロールが見つかりません",
                ["请先选择有效的 Boot 镜像文件（文件名不限）"] = "有効な Boot イメージファイルを先に選択してください（ファイル名は任意）",
                ["请先选择有效的 AnyKernel3 压缩包"] = "有効な AnyKernel3 アーカイブを先に選択してください",
                ["程序目录缺少必要文件"] = "プログラムディレクトリに必要なファイルがありません",
                ["未生成新镜像"] = "新しいイメージは生成されませんでした",
                ["管理器安装包不存在..."] = "マネージャーのインストーラーが存在しません...",
                ["修补失败...请检查文件和路径是否正确。"] = "パッチ処理に失敗しました... ファイルとパスを確認してください。",
                ["未找到AVB私钥目录，请确认程序目录或项目根目录存在 avbtool\\tools\\pem。"] = "AVB秘密鍵ディレクトリが見つかりません。プログラムディレクトリまたはプロジェクトルートに avbtool\\tools\\pem があることを確認してください。",
                ["AVB签名"] = "AVB署名",
                ["修补过程中发生错误：{ex.Message}"] = "パッチ処理中にエラーが発生しました: {0}",
                ["错误：未找到fastboot工具"] = "エラー: fastboot ツールが見つかりません",
                ["请先选择 {displayName}。"] = "{0} を先に選択してください。",
                ["请在Fastboot模式下使用此功能"] = "この機能はFastbootモードでご利用ください",
                ["无法获取当前槽位信息"] = "現在のスロット情報を取得できません",
                ["无法解析当前槽位信息"] = "現在のスロット情報を解析できません",
                ["小米USB安全设置强开完成！\n\n设置已成功修改，重启设备生效"] = "Xiaomi USBセキュリティ設定の強制解除が完了しました！\n\n設定は正常に変更され、デバイスの再起動後に有効になります。",
                ["操作完成"] = "操作が完了しました",
                ["未知的槽位: {currentSlot}"] = "不明なスロット: {0}",
                ["切换槽位时发生错误: {ex.Message}"] = "スロット切替中にエラーが発生しました: {0}",
                ["发生内部错误：找不到日志文本框。"] = "内部エラー: ログテキストボックスが見つかりません。",
                ["检测到Fastboot蜡笔了！\n\n请按以下步骤操作：\n1. 长按电源键加音量减\n2. 重新进入Fastboot\n3. 重新点击开始线刷"] = "Fastboot文鎮化を検出しました！\n\n以下の手順で操作してください：\n1. 電源ボタンと音量下を長押し\n2. Fastbootに再入場\n3. 再び「フラッシュ開始」をクリック",
                ["提示"] = "ヒント",
                ["操作失败: {ex.Message}"] = "操作に失敗しました: {0}",
                ["警告"] = "警告",
                ["线刷失败！\n\n错误信息：{args.Data}\n\n请检查设备连接状态、驱动程序或刷机包是否正确。"] = "フラッシュに失敗しました！\n\nエラー情報: {0}\n\nデバイスの接続状態、ドライバー、またはフラッシュパッケージを確認してください。",
                ["小米线刷失败"] = "Xiaomiフラッシュ失敗",
                ["刷机完成！\n\n设备正在重启，请等待手机重启完成。"] = "フラッシュが完了しました！\n\nデバイスは再起動中です。再起動の完了をお待ちください。",
                ["小米线刷"] = "Xiaomiフラッシュ",
                ["检测到设备未正确进入Fastboot模式！\n\n请按以下步骤操作：\n1. 断开设备连接\n2. 重新进入Fastboot模式\n3. 连接设备后再点击开始线刷"] = "デバイスが正しくFastbootモードに入っていません！\n\n以下の手順で操作してください：\n1. デバイスの接続を切断\n2. Fastbootに再入場\n3. デバイスを接続してから「フラッシュ開始」をクリック",
                ["需要重新进入Fastboot模式"] = "Fastbootモードへの再入場が必要です",
                ["小米线刷完成"] = "Xiaomiフラッシュ完了",
                ["重命名失败"] = "名前変更に失敗しました",
                ["删除失败"] = "削除に失敗しました",
                ["启动设备检测时发生错误: {ex.Message}"] = "デバイス検出の開始中にエラーが発生しました: {0}",
                ["停止设备检测时发生错误: {ex.Message}"] = "デバイス検出の停止中にエラーが発生しました: {0}",
                ["请先选择有效的散包路径！"] = "有効なROMフォルダのパスを先に選択してください！",
                ["发生异常: {ex.Message}"] = "例外が発生しました: {0}",
                ["开始解析提取的分区文件..."] = "抽出されたパーティションファイルを解析中...",
                ["找到分区文件: {partitionName} ({fileSize})"] = "パーティションファイルを検出: {0} ({1})",
                ["警告: 未找到分区文件: {partitionName}"] = "警告: パーティションファイルが見つかりません: {0}",
                ["分区文件解析完成，共找到 {partitionList.Count} 个分区文件"] = "パーティションファイルの解析が完了しました。合計 {0} 個のパーティションファイルを検出",
                ["解析分区文件时发生错误: {ex.Message}"] = "パーティションファイルの解析中にエラーが発生しました: {0}",
                ["已选择云解包方案，点击提取分区按钮开始云端解包"] = "クラウド解凍方式を選択しました。「パーティション抽出」ボタンをクリックしてクラウド解凍を開始してください",
                ["源文件: {sourceInput}"] = "ソースファイル: {0}",
                ["输出目录: {outputPath}"] = "出力ディレクトリ: {0}",
                ["警告: 未找到分区 '{missing}'，可能该ROM中不包含此分区"] = "警告: パーティション '{0}' が見つかりません。このROMには含まれていない可能性があります",
                ["本次将提取 {matchedPartitions.Count} 个分区: {string.Join("] = "今回 {0} 個のパーティションを抽出します: {1}",
                ["正在预解压 payload.bin..."] = "payload.bin を事前解凍中...",
                ["错误: 请输入有效的全量包链接或Payload.bin路径"] = "エラー: 有効なフルOTAリンクまたはpayload.binのパスを入力してください",
                ["选择云解包文件的保存路径"] = "クラウド解凍ファイルの保存先を選択",
                ["用户取消了文件夹选择"] = "ユーザーがフォルダ選択をキャンセルしました",
                ["分区信息已保存到 {partitionsInfoPath}"] = "パーティション情報を {0} に保存しました",
                ["云解包完成！所有分区已提取到: {outputPath}"] = "クラウド解凍が完了しました！すべてのパーティションを {0} に抽出しました",
                ["云解包过程中发生错误: {ex.Message}"] = "クラウド解凍中にエラーが発生しました: {0}",
                ["当前无可停止的任务"] = "現在停止できるタスクはありません",
                ["已收到停止请求，将在当前分区刷入完成后结束任务"] = "停止リクエストを受け取りました。現在のパーティションの書き込み完了後にタスクを終了します",
                ["已停止任务"] = "タスクを停止しました",
                ["错误: 请先选择Payload.bin文件或全量包Zip文件"] = "エラー: payload.binファイルまたはフルOTA Zipファイルを先に選択してください",
                ["错误: Payload文件不存在: {payloadFilePath}"] = "エラー: payloadファイルが存在しません: {0}",
                ["错误: 请先选择解包输出目录"] = "エラー: 解凍出力ディレクトリを先に選択してください",
                ["错误: 无法创建输出目录: {ex.Message}"] = "エラー: 出力ディレクトリを作成できません: {0}",
                ["警告：目标磁盘可用空间仅有 {availableSpaceGB} GB，建议预留 20 GB 以上的磁盘空间\n\n"] = "警告: ターゲットディスクの空き容量が {0} GB しかありません。20 GB 以上の空き容量を確保してください\n\n",
                ["继续解包可能导致解包不完全，存在变砖风险。\n\n"] = "続行すると解凍が不完全になる可能性があり、文鎮化のリスクがあります。\n\n",
                ["建议清理磁盘空间后再进行解包操作。\n\n"] = "ディスク容量を整理してから解凍操作を行ってください。\n\n",
                ["是否仍要继续解包？"] = "それでも解凍を続行しますか？",
                ["磁盘空间不足警告"] = "ディスク容量不足の警告",
                ["用户取消解包操作（磁盘空间不足）"] = "ユーザーが解凍操作をキャンセルしました（ディスク容量不足）",
                ["警告: 磁盘空间不足但用户选择继续解包"] = "警告: ディスク容量不足ですがユーザーが続行を選択しました",
                ["开始解包，输出将实时显示在日志窗口中。"] = "解凍を開始しました。出力はログウィンドウにリアルタイム表示されます。",
                ["源文件: {payloadFilePath}"] = "ソースファイル: {0}",
                ["未读取到任何可解包分区"] = "解凍可能なパーティションが読み込まれませんでした",
                ["发现 {partitions.Count} 个分区: {string.Join("] = "{0} 個のパーティションを検出: {1}",
                ["开始解包分区..."] = "パーティションの解凍を開始...",
                ["Payload解包成功！"] = "payload.bin の解凍に成功しました！",
                ["解包完成，文件保存在: {outputPath}"] = "解凍が完了しました。ファイルの保存先: {0}",
                ["Payload解包过程中发生异常: {ex.Message}"] = "payload.bin の解凍中に例外が発生しました: {0}",
                ["已加载 {partitions.Count} 个镜像文件"] = "{0} 個のイメージファイルを読み込みました",
                ["蜡笔，这不是一个散包文件夹哦！"] = "文鎮化 - これはROMフォルダではありません！",
                ["当前已有欧加线刷任务正在运行"] = "現在、OPPO/OnePlusフラッシュタスクが実行中です",
                ["耗时00:00"] = "経過時間 00:00",
                ["耗时{(int)elapsed.TotalMinutes:D2}:{elapsed.Seconds:D2}"] = "経過時間 {0}",
                ["停止主页异步设备检测"] = "ホームの非同期デバイス検出を停止",
                ["线刷流程异常"] = "フラッシュフローエラー",
                ["用户选择："] = "ユーザー選択: ",
                ["强力线刷模式"] = "強力フラッシュモード",
                ["总结刷写任务，须在FastbootD模式下刷写{fastbootdTaskCount}个分区."] = "タスク概要: FastbootDモードで {0} 個のパーティションを書き込む必要があります。",
                ["A槽非逻辑分区存在刷写失败，已保留B槽活动并终止强力线刷."] = "スロットAの非論理パーティションで書き込みに失敗しました。スロットBをアクティブのまま強力フラッシュを終了しました。",
                ["强力线刷预处理失败，停止操作"] = "強力フラッシュの前処理に失敗しました。操作を停止します",
                ["仅FastbootD线刷不适用于联发科设备，已安全终止任务."] = "FastbootDのみのフラッシュはMediaTekデバイスには適用されません。タスクを安全に終了しました。",
                ["联发科设备不支持仅FastbootD线刷"] = "MediaTekデバイスはFastbootDのみのフラッシュに対応していません",
                ["仅FBD线刷模式"] = "FBDのみフラッシュモード",
                ["仅FBD预处理失败，停止操作"] = "FBDのみの前処理に失敗しました。操作を停止します",
                ["总结刷写任务，须在FastbootD模式下刷写{orderedPartitions.Count}个分区."] = "タスク概要: FastbootDモードで {0} 個のパーティションを書き込む必要があります。",
                ["总结刷写任务，须在FastbootD模式下刷写{fastbootdPartitions.Count}个分区."] = "タスク概要: FastbootDモードで {0} 個のパーティションを書き込む必要があります。",
                ["擦除FRP失败"] = "FRP消去に失敗しました",
                ["用户已取消清除数据，本次任务将跳过该步骤."] = "ユーザーがデータ消去をキャンセルしました。今回のタスクではこのステップをスキップします。",
                ["清除手机数据失败"] = "スマホデータの消去に失敗しました",
                ["用户已取消自动重启，本次任务将保留当前设备模式."] = "ユーザーが自動再起動をキャンセルしました。今回のタスクでは現在のデバイスモードを維持します。",
                ["自动重启设备失败"] = "デバイスの自動再起動に失敗しました",
                ["线刷流程结束："] = "フラッシュフロー終了: ",
                ["所有分区刷写成功！"] = "すべてのパーティションの書き込みに成功しました！",
                ["有一个分区刷写失败"] = "1個のパーティションの書き込みに失敗しました",
                ["有{_ougaFlashPartitionFailureCount}个分区刷写失败"] = "{0} 個のパーティションの書き込みに失敗しました",
                ["所有任务执行完成；{failedPartitionDescription}，为了防止变砖，已自动取消自动重启!"] = "すべてのタスクが完了しました。{0}。文鎮化を防ぐため、自動再起動を自動的にキャンセルしました！",
                ["所有任务执行成功！"] = "すべてのタスクが正常に完了しました！",
                ["任务已按用户请求停止."] = "ユーザーのリクエストによりタスクを停止しました。",
                ["任务已取消."] = "タスクはキャンセルされました。",
                ["等待{modeName}设备连接超时"] = "{0}デバイスの接続待機がタイムアウトしました",
                ["A槽"] = "スロットA",
                ["B槽"] = "スロットB",
                ["未知槽位"] = "不明なスロット",
                ["当前全量包线刷流程仅支持A/B槽设备，已安全终止任务."] = "現在のフルOTAフラッシュフローはA/Bスロットデバイスのみ対応しています。タスクを安全に終了しました。",
                ["检测到非A/B槽设备"] = "非A/Bスロットデバイスを検出しました",
                ["无法可靠读取设备当前启动槽位，已安全终止任务."] = "デバイスの現在のブートスロットを確実に読み取れませんでした。タスクを安全に終了しました。",
                ["读取设备启动槽位失败"] = "デバイスのブートスロットの読み取りに失敗しました",
                ["读取FastbootD分区表失败"] = "FastbootDパーティションテーブルの読み取りに失敗しました",
                ["已安全终止任务，用户选择的刷写文件中同时包含联发科特征文件lk和高通骁龙特征文件xbl，请使用正确的刷写文件."] = "タスクを安全に終了しました。選択されたフラッシュファイルにMediaTekの識別ファイルlkとQualcommの識別ファイルxblが同時に含まれています。正しいフラッシュファイルを使用してください。",
                ["已安全终止任务，设备分区表检测结果为高通骁龙（设备连接不稳定会误判），但刷写文件中无高通特征文件xbl，刷写文件与设备处理器不匹配，若确定刷写文件与设备匹配，请检查数据线或连接接口后重试."] = "タスクを安全に終了しました。パーティションテーブルの検出結果はQualcomm Snapdragonです（接続が不安定だと誤判定の可能性あり）が、フラッシュファイルにQualcommの識別ファイルxblがありません。ファイルがデバイスのSoCと一致しません。一致している確信があれば、ケーブルやポートを確認して再試行してください。",
                ["已安全终止任务，设备分区表检测结果为联发科（设备连接不稳定会误判），但刷写文件中无联发科特征文件lk，刷写文件与设备处理器不匹配，若确定刷写文件与设备匹配，请检查数据线或连接接口后重试."] = "タスクを安全に終了しました。パーティションテーブルの検出結果はMediaTekです（接続が不安定だと誤判定の可能性あり）が、フラッシュファイルにMediaTekの識別ファイルlkがありません。ファイルがデバイスのSoCと一致しません。一致している確信があれば、ケーブルやポートを確認して再試行してください。",
                ["已安全终止任务，用户选择的刷写文件中不包含联发科特征文件lk和高通特征文件xbl，刷机包不完整."] = "タスクを安全に終了しました。選択されたフラッシュファイルにMediaTekの識別ファイルlkもQualcommの識別ファイルxblも含まれていません。フラッシュパッケージが不完全です。",
                ["设备处理器："] = "デバイスSoC: ",
                ["高通骁龙"] = "Qualcomm Snapdragon",
                ["刷机包完整性提示"] = "フラッシュパッケージ整合性のお知らせ",
                ["识别到刷机包可能不完整"] = "フラッシュパッケージが不完全な可能性を検出しました",
                ["用户选择的刷写文件中未找到联发科特征文件lk或高通骁龙特征文件xbl，是否继续刷入？"] = "選択されたフラッシュファイルにMediaTekの識別ファイルlkまたはQualcommの識別ファイルxblが見つかりません。フラッシュを続行しますか？",
                ["继续刷入将使用设备分区表检测到的处理器类型，请确认刷机包完整且与当前设备匹配."] = "続行するとデバイスのパーティションテーブルで検出されたSoCタイプが使用されます。パッケージが完全で現在のデバイスと一致していることを確認してください。",
                ["取消刷入"] = "フラッシュをキャンセル",
                ["继续刷入"] = "フラッシュを続行",
                ["无法校验刷写目标：目标槽位无效."] = "書き込み先を検証できません: ターゲットスロットが無効です。",
                ["刷写目标槽位无效"] = "書き込み先スロットが無効です",
                ["设备Fastboot通信链路堵塞"] = "デバイスのFastboot通信リンクが詰まっています",
                ["请将BL锁解开后再尝试刷入!!!"] = "BLロックを解除してからフラッシュを試してください!!!",
                ["设备Bootloader未解锁"] = "デバイスのブートローダーがロック解除されていません",
                ["设备当前启动槽位："] = "デバイスの現在のブートスロット: ",
                ["为了本次的刷写安全，请确保你的设备为A/B槽位设备，不支持非A/B槽位设备，如果你的设备为A/B槽位设备却出现此报错，请检查数据线或连接接口后重试."] = "安全なフラッシュのため、デバイスがA/Bスロットデバイスであることを確認してください。非A/Bスロットデバイスは対応していません。A/Bスロットデバイスなのにこのエラーが出る場合は、ケーブルやポートを確認して再試行してください。",
                ["设备当前启动槽位未知"] = "デバイスの現在のブートスロットは不明です",
                ["设备是否处于FastbootD模式..."] = "デバイスがFastbootDモードか確認中...",
                ["是"] = "はい",
                ["否"] = "いいえ",
                ["仅FastbootD线刷要求设备已进入FastbootD模式."] = "FastbootDのみのフラッシュには、デバイスがFastbootDモードに入っている必要があります。",
                ["设备未处于FastbootD模式"] = "デバイスはFastbootDモードではありません",
                ["重启设备到{targetMode}失败"] = "デバイスを{0}へ再起動できませんでした",
                ["选择启动槽位"] = "ブートスロットを選択",
                ["您当前选择的是AB通刷模式，请选择一个启动槽位"] = "現在A/B全スロットモードを選択しています。ブートスロットを1つ選んでください",
                ["A 槽位"] = "スロットA",
                ["B 槽位"] = "スロットB",
                ["确定"] = "OK",
                ["用户取消了操作"] = "ユーザーが操作をキャンセルしました",
                ["错误：分区表中没有已勾选且文件有效的镜像"] = "エラー: パーティションテーブルにチェック済みでファイルが有効なイメージがありません",
                ["没有可执行的AB通刷任务"] = "実行可能なA/B全スロットタスクがありません",
                ["{currentSlot.ToUpper()}槽"] = "{0}スロット",
                ["错误：缺少fastboot.exe"] = "エラー: fastboot.exe がありません",
                ["缺少fastboot.exe"] = "fastboot.exe がありません",
                ["解析或清理COW快照分区失败"] = "COWスナップショットパーティションの解析またはクリーンアップに失敗しました",
                ["总结刷写任务，AB通刷共 "] = "タスク概要: A/B全スロットは合計 ",
                ["个分区任务."] = " 個のパーティションタスク。",
                ["总结刷写任务，售后包FastbootD阶段共 {0} 个分区."] = "タスク概要: サービスパッケージのFastbootDステージは合計 {0} 個のパーティションです。",
                ["总结刷写任务，AB通刷共 \n 个分区任务."] = "タスク概要: A/B全スロットは合計 {0} 個のパーティションタスクです。",
                ["删除逻辑分区{partA}失败"] = "論理パーティション {0} の削除に失敗しました",
                ["删除逻辑分区{partB}失败"] = "論理パーティション {0} の削除に失敗しました",
                ["创建逻辑分区{targetName}失败"] = "論理パーティション {0} の作成に失敗しました",
                ["当前槽位与目标一致，跳过分区重建..."] = "現在のスロットはターゲットと一致しているため、パーティション再構築をスキップします...",
                ["AB通刷流程异常"] = "A/B全スロットフローエラー",
                ["开始修复FastbootD..."] = "FastbootDの修復を開始...",
                ["错误: 未找到fastboot.exe文件"] = "エラー: fastboot.exe ファイルが見つかりません",
                ["错误: 选择的文件夹路径不存在，请重新选择"] = "エラー: 選択されたフォルダのパスが存在しません。選び直してください",
                ["错误: 没有任何分区刷入成功，修复失败"] = "エラー: どのパーティションも書き込みに成功せず、修復に失敗しました",
                ["错误: 文件夹不存在: {folderPath}"] = "エラー: フォルダが存在しません: {0}",
                ["正在解析分区文件..."] = "パーティションファイルを解析中...",
                ["成功加载 {partitions.Count} 个分区文件"] = "{0} 個のパーティションファイルを読み込みました",
                ["加载分区文件失败: {ex.Message}"] = "パーティションファイルの読み込みに失敗しました: {0}",
                ["错误: 请选择或输入要提取的分区名称"] = "エラー: 抽出するパーティション名を選択または入力してください",
                ["已在桌面创建Smart Tool Download文件夹"] = "デスクトップにSmart Tool Downloadフォルダを作成しました",
                ["使用现有的Smart Tool Download文件夹"] = "既存のSmart Tool Downloadフォルダを使用します",
                ["检测到高通修复FastbootD关键分区模式"] = "QualcommのFastbootD重要パーティション修復モードを検出しました",
                ["将自动提取以下分区: {string.Join("] = "以下のパーティションを自動抽出します: {0}",
                ["保存路径: {selectedOutputPath}"] = "保存先: {0}",
                ["错误: 请先选择Payload.bin文件、全量包ZIP文件，或输入有效的全量包链接"] = "エラー: payload.binファイル、フルOTA ZIPファイルのいずれかを選択するか、有効なフルOTAリンクを入力してください",
                ["高通修复FastbootD关键分区提取完成！"] = "QualcommのFastbootD重要パーティション抽出が完了しました！",
                ["检测到联发科修复FastbootD关键分区模式"] = "MediaTekのFastbootD重要パーティション修復モードを検出しました",
                ["联发科修复FastbootD关键分区提取完成！"] = "MediaTekのFastbootD重要パーティション抽出が完了しました！",
                ["分区 {partitionName} 提取完成！"] = "パーティション {0} の抽出が完了しました！",
                ["提取分区过程中发生错误: {ex.Message}"] = "パーティション抽出中にエラーが発生しました: {0}",
                ["提取分区 {partitionName} 时发生错误: {ex.Message}"] = "パーティション {0} の抽出中にエラーが発生しました: {1}",
                ["刷写成功"] = "書き込み成功",
                ["当前有刷写任务正在运行，暂时无法执行ARB熔断检测"] = "フラッシュタスクが実行中のため、現在ARBロールバック防止チェックを実行できません",
                ["检测当前设备是否熔断"] = "現在のデバイスがロールバック防止フューズ済みかチェック",
                ["检测固件包是否熔断"] = "ファームウェアパッケージがロールバック防止フューズ済みかチェック",
                ["请选择固件包中的xbl_config.img文件"] = "ファームウェアパッケージ内のxbl_config.imgファイルを選択してください",
                ["未选择文件"] = "ファイルが選択されていません",
                ["请先选择有效的xbl_config.img文件"] = "有効なxbl_config.imgファイルを先に選択してください",
                ["请选择本地固件包中的xbl.config.img文件："] = "ローカルファームウェアパッケージ内のxbl.config.imgファイルを選択してください:",
                ["熔断机制只存在于骁龙设备的8Elite处理器及以下，天玑处理器的设备不存在熔断机制，可任意降级，骁龙熔断设备降级非熔断版本会导致黑砖！"] = "ロールバック防止フューズはSnapdragonの8 EliteまでのSoCにのみ存在します。MediaTekデバイスにはフューズがなく自由にダウングレードできます。フューズ済みのSnapdragonデバイスを非フューズ版へダウングレードすると文鎮化します！",
                ["开始检测"] = "チェック開始",
                ["已完成"] = "完了",
                ["错误：无法检测当前槽位"] = "エラー: 現在のスロットを検出できません",
                ["蜡笔了，Super真死！"] = "文鎮化 - Superは完全に死んでいます！",
                ["正在重新创建逻辑分区..."] = "論理パーティションを再作成中...",
                ["启动 fastboot 失败"] = "fastboot の起動に失敗しました",
                ["本次槽位查询无返回，继续使用任务已确认槽位."] = "今回のスロット照会は応答がありませんでした。タスクで確認済みのスロットを使用し続けます。",
                ["未找到槽位信息"] = "スロット情報が見つかりません",
                ["获取槽位信息超时，继续使用任务已确认槽位."] = "スロット情報の取得がタイムアウトしました。タスクで確認済みのスロットを使用し続けます。",
                ["获取槽位信息超时"] = "スロット情報の取得がタイムアウトしました",
                ["槽位查询异常，继续使用任务已确认槽位."] = "スロット照会でエラーが発生しました。タスクで確認済みのスロットを使用し続けます。",
                ["删除逻辑分区失败"] = "論理パーティションの削除に失敗しました",
                ["创建逻辑分区失败"] = "論理パーティションの作成に失敗しました",
                ["无法确认额外分区目标槽位，已跳过额外分区刷写."] = "追加パーティションのターゲットスロットを確認できなかったため、追加パーティションの書き込みをスキップしました。",
                ["刷入失败"] = "書き込みに失敗しました",
                ["解析刷机包对应机型失败，跳过解析步骤..."] = "パッケージの機種解析に失敗しました。解析ステップをスキップします...",
                ["正在判断刷机包对应的机型..."] = "パッケージの対応機種を判定中...",
                ["刷错包会导致设备黑砖，5秒后开始解包..."] = "誤ったパッケージの書き込みはデバイスを文鎮化させます。5秒後に解凍を開始します...",
                ["请先选择要刷写的分区"] = "書き込むパーティションを先に選択してください",
                ["请至少选择一个分区进行刷写"] = "書き込むパーティションを1つ以上選択してください",
                ["请先选择散包文件夹"] = "ROMフォルダを先に選択してください",
                ["散包文件夹不存在"] = "ROMフォルダが存在しません",
                ["开始合并散包为super..."] = "ROMフォルダをsuperへマージ中...",
                ["合并super失败"] = "superのマージに失敗しました",
                ["Super镜像构建成功"] = "superイメージの構築に成功しました",
                ["开始清理残留分区文件/文件夹..."] = "残存パーティションファイル/フォルダのクリーンアップを開始...",
                ["清理完成"] = "クリーンアップが完了しました",
                ["开始过滤多余XML文件..."] = "余分なXMLファイルのフィルタリングを開始...",
                ["检测到刷机包已合并，跳过制作步骤..."] = "パッケージはマージ済みのため、super作成ステップをスキップします...",
                ["刷写super失败"] = "superの書き込みに失敗しました",
                ["未找到super.img文件"] = "super.imgファイルが見つかりません",
                ["单次传输数据较大，等待设备冷却中..."] = "大きなデータを転送中です。デバイスのクールダウンを待っています...",
                ["剩余时间：120秒"] = "残り時間: 120秒",
                ["剩余时间：{remaining}秒"] = "残り時間: {0}秒",
                ["设备冷却完成"] = "デバイスのクールダウンが完了しました",
                ["无法重启到FastbootD模式"] = "FastbootDモードへ再起動できません",
                ["正在获取设备槽位信息..."] = "デバイスのスロット情報を取得中...",
                ["无法获取设备槽位，默认使用槽位a"] = "デバイスのスロットを取得できず、デフォルトでスロットaを使用します",
                ["无法重启到FastbootD模式，请尝试修复FastbootD"] = "FastbootDモードへ再起動できません。FastbootDの修復を試してください",
                ["无法重启到Fastboot模式"] = "Fastbootモードへ再起動できません",
                ["请开启FBD模式开关"] = "FBDモードのスイッチをオンにしてください",
                ["启动全自动救砖模式"] = "全自動レンガ救済モードを開始します",
                ["用户取消了机型选择"] = "ユーザーが機種選択をキャンセルしました",
                ["无法识别所选机型，请重新选择"] = "選択された機種を認識できません。選び直してください",
                ["ROM专区暂未收录该机型的售后包版本"] = "ROMゾーンにはまだこの機種のサービスパッケージが収録されていません",
                ["用户取消了版本选择"] = "ユーザーがバージョン選択をキャンセルしました",
                ["当前版本没有可用的售后包下载链接"] = "現在のバージョンには利用可能なサービスパッケージのダウンロードリンクがありません",
                ["用户取消了路径选择"] = "ユーザーがパス選択をキャンセルしました",
                ["磁盘空间检查通过"] = "ディスク容量チェックに合格しました",
                ["开始下载刷机包..."] = "フラッシュパッケージをダウンロード中...",
                ["下载失败"] = "ダウンロードに失敗しました",
                ["下载完成"] = "ダウンロードが完了しました",
                ["开始解压刷机包..."] = "フラッシュパッケージを解凍中...",
                ["解压失败"] = "解凍に失敗しました",
                ["解压完成"] = "解凍が完了しました",
                ["已删除压缩包"] = "アーカイブを削除しました",
                ["正在加载分区列表..."] = "パーティションリストを読み込み中...",
                ["刷机包准备完成，开始刷写..."] = "パッケージの準備が完了しました。フラッシュを開始します...",
                ["无法获取设备变量信息..."] = "デバイスの変数情報を取得できません...",
                ["错误: 选择的文件夹不存在！"] = "エラー: 選択されたフォルダが存在しません！",
                ["错误: 加载镜像文件时发生错误: {ex.Message}"] = "エラー: イメージファイルの読み込み中にエラーが発生しました: {0}",
                ["云端引导加载失败"] = "クラウドガイドの読み込みに失敗しました",
                ["下载云端引导: {option.DisplayName}"] = "クラウドガイドをダウンロード中: {0}",
                ["[PORT-WAIT] {candidate} 已枚举但暂时被占用，150ms 后确认一次"] = "[PORT-WAIT] {0} は列挙されていますが一時的に使用中です。150ms 後に再確認します",
                ["等待端口...{remainingSeconds}s"] = "ポートを待機中... {0}秒",
                ["选择GPT备份保存目录"] = "GPTバックアップの保存先ディレクトリを選択",
                ["选择基带指纹备份保存目录"] = "ベースバンドフィンガープリントバックアップの保存先ディレクトリを選択",
                ["设备启动槽位"] = "デバイスのブートスロット",
                ["当前槽位"] = "現在のスロット",
                ["未读取"] = "未読み取り",
                ["请先读取设备当前槽位"] = "先にデバイスの現在のスロットを読み取ってください",
                ["读取当前槽位"] = "現在のスロットを読み取る",
                ["切换至 A 槽位"] = "スロットAへ切替",
                ["切换至 B 槽位"] = "スロットBへ切替",
                ["切换操作会修改所有 LUN 的主 GPT，请确认引导与设备匹配。"] = "切替操作はすべてのLUNのプライマリGPTを変更します。ブートローダーがデバイスと一致していることを確認してください。",
                ["正在读取当前槽位..."] = "現在のスロットを読み取り中...",
                ["当前设备正在使用 {slot.ToUpperInvariant()} 槽位"] = "デバイスは現在スロット {0} を使用しています",
                ["读取失败"] = "読み取りに失敗しました",
                ["正在切换至 {targetSlot.ToUpperInvariant()} 槽位..."] = "スロット {0} へ切替中...",
                ["槽位切换完成，当前为 {switchedSlot.ToUpperInvariant()} 槽位"] = "スロット切替が完了しました。現在はスロット {0} です",
                ["请先读取分区表。"] = "先にパーティションテーブルを読み取ってください。",
                ["当前分区表中未识别到 LUN。"] = "現在のパーティションテーブルでLUNが認識されません。",
                ["此操作将清零所选 LUN 内所有分区的头部，并擦除主、备 GPT。此操作为高危操作，请提前备份重要分区！"] = "この操作は選択したLUN内のすべてのパーティションのヘッダをゼロ化し、プライマリとバックアップのGPTを消去します。高危険な操作です。重要なパーティションを事前にバックアップしてください！",
                ["确认"] = "確認",
                ["请至少选择一个 LUN。"] = "LUNを1つ以上選択してください。",
                ["设备版本信息"] = "デバイスのバージョン情報",
                ["读取完成"] = "読み取り完了",
                ["连接串口{portName}..."] = "シリアルポート {0} に接続中...",
                ["设备连接："] = "デバイス接続: ",
                ["选择分区导出目录"] = "パーティションのエクスポート先ディレクトリを選択",
                ["请勾选要读取的分区。"] = "読み取るパーティションにチェックを入れてください。",
                ["请先读取分区表或加载刷机包。"] = "先にパーティションテーブルを読み取るか、フラッシュパッケージを読み込んでください。",
                ["请勾选要擦除的分区。"] = "消去するパーティションにチェックを入れてください。",
                ["确定要擦除选中的分区吗？"] = "選択したパーティションを消去しますか？",
                ["速度: {_payloadCurrentSpeed}  |  耗时: {elapsed}"] = "速度: {0}  |  経過時間: {1}",
                ["选择降级助手 APK"] = "ダウングレード支援 APK を選択",
                ["设备需要有ROOT，然后打开ROOT管理器，并给予'shell' ROOT权限，点击开始检测后程序会自动检测设备当前设备是否熔断."] = "デバイスにはROOTが必要です。ROOTマネージャーを開き、'shell' にROOT権限を付与してください。「チェック開始」をクリックすると、プログラムがデバイスがロールバック防止フューズ済みか自動検出します。",

                [" 📷\n图片"] = " 📷\n写真",
                [" 🎬\n视频"] = " 🎬\n動画",
                ["  📞\n通讯录"] = "  📞\n連絡先",
                ["哔哩哔哩：泡菜学不会"] = "bilibili：泡菜学不会",
                ["酷安：泡菜学不会"] = "Coolapk：泡菜学不会",
                ["抖音：泡菜学不会"] = "Douyin：泡菜学不会",
                // Remaining captions, instructions and safety messages in MainWindow.xaml.
                ["USB3.0补丁"] = "USB 3.0 パッチ",
                ["以管理员权限运行 USB 3.0 兼容性补丁"] = "管理者権限で USB 3.0 互換性パッチを実行",
                ["一加全自动ROOT模式"] = "OnePlus 自動 Root モード",
                ["自动识别KMI"] = "KMI を自動検出",
                ["自动识别KMI并选择"] = "KMI を自動検出して選択",
                ["自动刷入并安装APK"] = "自動フラッシュと APK インストール",
                ["保留 AVB2.0 / dm-verity"] = "AVB 2.0 / dm-verity を維持",
                ["使用本功能将消耗服务器流量"] = "サーバー通信量の目安：",
                ["≈10MB/次"] = "1 回あたり約 10 MB",
                ["，您当前已消耗"] = "、使用済み通信量：",
                ["0MB流量."] = "0 MB",
                ["制作"] = "作成",
                ["boot 路径"] = "boot のパス",
                ["ak3 路径"] = "AK3 のパス",
                ["AVB 签名"] = "AVB 署名",
                ["不知道自己当前版本使用新旧方案的先分析一下"] = "新旧どちらの方式か不明な場合は、先に解析してください",
                ["勾选后点击开始刷入将等待60秒检测Fastboot设备"] = "有効にすると、フラッシュ開始時に Fastboot 端末の接続を最大 60 秒待機します",
                ["前两个为解锁指令 后两个为回锁指令"] = "最初の 2 つはアンロック、後の 2 つは再ロックのコマンドです",
                ["【需ROOT】解决投屏报错adb push"] = "【Root 必須】ミラーリング時の adb push エラーを修復",
                ["需ROOT"] = "Root 必須",
                ["需要ROOT"] = "Root 必須",
                ["用于分析OCDT中的项目号是否为空"] = "OCDT のプロジェクト ID が空かどうかを解析します",
                ["flash_all*.bat 或 rawprogram*.xml"] = "flash_all*.bat または rawprogram*.xml",
                ["回读完成后，生成 rawprogram*.xml文件"] = "読み戻し後に rawprogram*.xml を生成",
                ["已选 0/0 · 0 B"] = "選択済み 0/0 · 0 B",
                ["该分区已受保护，当前禁止写入"] = "このパーティションは保護されているため、書き込みできません",
                ["对小米线刷BAT，或Fastboot模式下选择的RawProgram生效"] = "Xiaomi のフラッシュ用 BAT または Fastboot モードで選択した RawProgram に適用",
                ["仅对已选择的小米线刷 BAT 脚本生效"] = "選択した Xiaomi のフラッシュ用 BAT スクリプトにのみ適用",
                ["跳过 crclist 和 sparsecrclist 分区，仅对小米线刷 BAT 脚本生效"] = "crclist と sparsecrclist をスキップします。Xiaomi のフラッシュ用 BAT スクリプトにのみ適用",
                ["刷写 vbmeta 时添加 --disable-verity 和 --disable-verification"] = "vbmeta のフラッシュ時に --disable-verity と --disable-verification を追加",
                ["Fastboot模式下读取分区表"] = "Fastboot モードでパーティション表を読み取る",
                ["隐藏ROOT"] = "Root を非表示にする",
                ["资料目录："] = "リソースフォルダ：",
                ["隐藏方案"] = "Root 非表示の方式",
                ["Magisk Alpha方案  支持版本：28101~28104"] = "Magisk Alpha：対応バージョン 28101～28104",
                ["Magisk Alpha方案  支持版本：29000~最新"] = "Magisk Alpha：対応バージョン 29000 以降",
                ["SUkiSU LKM方案  支持版本：≥4.1 （KernelSU适用≥3.2）【新】"] = "SukiSU LKM：4.1 以降（KernelSU は 3.2 以降）【新】",
                ["SUkiSU GKI/Built-in方案  支持版本：≥3.18"] = "SukiSU GKI/Built-in：3.18 以降",
                ["本功能建议线刷后搭配KernelSU使用，本界面特别鸣谢@王听 @月饼 开发"] = "フラッシュ後に KernelSU と併用することを推奨します。この画面の開発協力：@王听 @月饼",
                ["特别"] = "特別",
                ["应用检测"] = "アプリ検出",
                ["拖动一个或多个模块到窗口，自动识别"] = "モジュールをウィンドウにドラッグすると自動認識します",
                ["支持自动过滤模块文件，"] = "モジュールファイルを自動で判別できます。",
                ["VioletDownload 多线程下载器"] = "VioletDownload マルチスレッドダウンローダー",
                ["适用于普通文件多线程下载、欧加真普通刷机包链接以及 ColorOS16 动态链接下载，支持断点续传和新旧链接无缝衔接。"] = "通常のファイル、OPPO / OnePlus / realme のファームウェア、ColorOS 16 の動的リンクに対応。中断したダウンロードの再開やリンクの差し替えが可能です。",
                ["下载前请确保保存目录有足够的磁盘空间。若空间不足导致下载错误，请清理磁盘后继续下载。"] = "ダウンロード前に保存先の空き容量を確認してください。容量不足で失敗した場合は、空き容量を確保してから再開できます。",
                ["普通下载建议先用 8 或 16 线程；如果链接不稳定，可先降低线程数后再尝试继续下载。"] = "通常は 8 または 16 スレッドを推奨します。接続が不安定な場合はスレッド数を減らして再開してください。",
                ["暂停"] = "一時停止",
                ["自定义请求头（可选）"] = "カスタムリクエストヘッダー（任意）",
                ["每行一个请求头，例如：Authorization: Bearer xxx 或 Cookie: a=b"] = "1 行に 1 つのヘッダーを入力（例：Authorization: Bearer xxx、Cookie: a=b）",
                ["当前路径，点击复制"] = "現在のパス（クリックでコピー）",
                ["重命名"] = "名前を変更",
                ["正在读取目录..."] = "フォルダを読み込み中...",
                ["无需打开文件传输模式，仅充电模式下可进行正常文件传输，支持直接从电脑端批量拖动文件到窗口传输文件，加载根目录文件需要提前在设备上授予SHELL ROOT权限。"] = "USB の充電モードでもファイルを転送できます。PC から複数のファイルをドラッグして転送可能です。ルートディレクトリを読み込むには、端末で SHELL に Root 権限を付与してください。",
                ["ROOT管理器"] = "Root マネージャー",
                ["用户上传"] = "ユーザー提供",
                ["4系内核AK3"] = "4.x カーネル用 AK3",
                ["NDM下载器"] = "NDM ダウンローダー",
                ["一加专用AK3"] = "OnePlus 用 AK3",
                ["您可以双击打开文件夹目录或双击运行程序，支持访问官网"] = "ダブルクリックでフォルダを開くかプログラムを実行できます。公式サイトにもアクセスできます",
                ["来上传您的自己的文件到服务器."] = "からファイルをサーバーにアップロードできます。",
                ["支持本地/云端全量包_欧加散包_无需解压直接提取"] = "ローカル／クラウドのフルパッケージや OPLUS の個別イメージに対応。事前展開せずに抽出できます",
                ["请选择解包后文件的保存路径文件夹..."] = "展開したファイルの保存先を選択...",
                ["Rom获取"] = "ROM 取得",
                ["C16动态解析"] = "C16 動的リンク解析",
                ["预设机型："] = "機種プリセット：",
                ["请输入 8 位 SN 或 10 位 MTM"] = "8 桁の SN または 10 桁の MTM を入力",
                ["支持 8 位 SN、10 位 MTM，或直接选择预设机型自动输出刷机包。"] = "8 桁の SN、10 桁の MTM、または機種プリセットからファームウェアを検索できます。",
                ["BUG反馈"] = "不具合を報告",
                ["该分区已受基带指纹保护，当前禁止写入"] = "モデム／指紋関連パーティションの保護が有効なため、書き込みできません",
                ["操作正在进行中，请勿断开数据线..."] = "処理中です。USB ケーブルを抜かないでください...",
                ["重启到系统"] = "システムを再起動",
                ["重启到EDL"] = "EDL に再起動",
                ["重启到Recovery"] = "Recovery に再起動",
                ["重启到FastbootD"] = "FastbootD に再起動",
                ["（可选，查询前自动安装）"] = "（任意、検索前に自動インストール）",
                ["若查询不到降级包，请先将设备联网并手动检查系统更新，然后重新查询。"] = "パッケージが見つからない場合は、端末をインターネットに接続してシステム更新を手動確認し、再検索してください。",
                ["必须下载安装到需降级的设备"] = "ダウングレードする端末にダウンロードしてインストールしてください",
                ["单击任意一行选择版本并解析云端信息，右侧可复制原始下载链接。"] = "行をクリックするとバージョンを選択し、クラウド情報を取得します。右側から元のダウンロードリンクをコピーできます。",
                ["ColorOS 版本"] = "ColorOS バージョン",
                ["OTA 版本名"] = "OTA バージョン名",
                ["本功能仅适用于已经熔断的 OPPO 和一加设备进行大安卓版本降级；未熔断设备使用可能导致不可逆熔断。"] = "この機能は、ARB のヒューズがすでに切られた OPPO / OnePlus 端末で Android のメジャーバージョンを下げる場合にのみ使用してください。未処理の端末では、不可逆なヒューズ切断が発生する可能性があります。",
                ["降级会清空数据，请提前备份重要数据。本界面下载的刷机包可用于官方 OTA 安装或 Fastboot 卡刷转线刷模式安装。"] = "ダウングレードするとデータが消去されます。事前にバックアップしてください。ここで取得したパッケージは、公式 OTA または OTA から Fastboot への変換モードでインストールできます。",
                ["本功能适用于 OPPO 和一加设备，不适用于真我设备。特别鸣谢：酷安 @皓皓的小月。"] = "OPPO / OnePlus 端末向けの機能です。realme には対応していません。開発協力：酷安 @皓皓的小月。",
                ["准备就绪"] = "準備完了",
                ["正在检测设备..."] = "端末を検出中...",
                ["该项目由哔哩哔哩UP主”泡菜学不会“开发，开发此项目希望能为安卓玩机生态贡献自己的一份力量。"] = "bilibili の「泡菜学不会」が開発しています。Android 端末のカスタマイズを楽しむコミュニティへの貢献を目指しています。",
                ["支付宝"] = "Alipay",
                ["如果您喜欢本程序，欢迎赞赏支持，金额不限。您的支持是本程序持续免费维护和改进的动力！"] = "このアプリを気に入っていただけたら、ご支援をお願いします。金額は問いません。皆さまの支援が、無料での保守と改善を続ける力になります。",
                ["虚位以待..."] = "参加者募集中...",
                ["感谢以下用户的慷慨捐赠，你们的支持是工具持续免费维护的动力！"] = "ご寄付いただいた皆さまに感謝します。皆さまの支援が無料での保守を支えています！",
                ["以及众多未留名的爱心网友，致以最诚挚的感谢！"] = "お名前を公表されていない支援者の皆さまにも、心より感謝します！",
                ["应用列表"] = "アプリ一覧",
                ["仅"] = "のみ",
                ["用户应用"] = "ユーザーアプリ",
                ["支持多选应用后进行卸载、冻结、提取 APK 等批量操作。"] = "複数のアプリを選択して、アンインストール、凍結、APK 抽出などを一括実行できます。",
                ["目前仅支持小米"] = "現在は Xiaomi のみ対応",
                ["OFP文件："] = "OFP ファイル：",
                ["OPS文件："] = "OPS ファイル：",
                ["未解包请先切换到欧加线刷区域解包"] = "未展開の場合は、先に OPPO / OnePlus フラッシュ画面で展開してください",
                ["的分区："] = "のパーティション：",
                ["OCDT生成"] = "OCDT 生成",
                ["例如：23803"] = "例：23803",
                ["变体:"] = "バリアント:",
                ["选择对应的处理器和项目号后点击生成。项目号可在解压后的售后线刷包 version_info.txt 中查看 project= 字段。"] = "プロセッサーとプロジェクト ID を選び、「生成」をクリックしてください。ID は展開済みサービスパッケージの version_info.txt 内の project= で確認できます。",
                ["分区表校验仅适用于全量包模式；通过比对刷机包中的部分底层分区与设备分区表内容，判断当前刷机包是否与设备匹配，预防刷错包导致黑砖"] = "パーティション表の検証はフルパッケージモード専用です。一部の低レベルパーティションを端末の表と照合し、不適合なパッケージによる起動不能を防ぎます。",
                ["全量包链接 or Payload.bin路径..."] = "フルパッケージの URL または payload.bin のパス...",
                ["云解包方案-从云端提取线刷文件"] = "クラウド展開：フラッシュ用ファイルを抽出",
                ["请选择Payload.bin文件或全量包Zip文件..."] = "payload.bin またはフルパッケージの ZIP を選択...",
                ["请选择解包好的文件夹或解包输出路径..."] = "展開済みフォルダまたは展開先を選択...",
                ["勾选此项将同时刷入A和B两个分区,并且可以安全的切换设备槽位"] = "A/B 両スロットにフラッシュして、安全にスロットを切り替えられるようにします",
                ["部分大分区刷不进去时可选择此模式修复super，默认刷A槽位"] = "大きなパーティションを書き込めない場合に super を修復します。既定ではスロット A にフラッシュします",
                ["没有Fastboot的机型勾选这个，天玑处理器设备请勿勾选"] = "Fastboot に対応しない機種で有効にしてください。Dimensity 搭載端末では有効にしないでください",
                ["ARB熔断检测"] = "ARB ヒューズ状態を確認",
                ["选择一个散包文件夹或将散包拖动到此自动选择..."] = "個別イメージのフォルダを選択するか、ここにドラッグ...",
                ["FBD模式"] = "FBD モード",
                ["FB模式"] = "FB モード",
                ["自动救砖模式"] = "自動復旧モード",
                ["解包Payload仅在全量包模式下可用"] = "Payload 展開はフルパッケージモード専用です",
                ["切换至 English"] = "English に切り替え",
                ["Y700二代"] = "Y700 第 2 世代",
                ["Y700三代"] = "Y700 第 3 世代",
                ["Y700四代"] = "Y700 第 4 世代",
                ["Y700五代"] = "Y700 第 5 世代",
                ["选择 boot 镜像"] = "boot イメージを選択",
                ["选择 boot/init_boot 镜像"] = "boot/init_boot イメージを選択",
                ["选择 vbmeta 镜像"] = "vbmeta イメージを選択",
                ["选择 recovery 镜像"] = "recovery イメージを選択",
                ["选择 vbmeta_system 镜像"] = "vbmeta_system イメージを選択",
                ["温馨提示：全自动ROOT功能和脱机修补功能所使用的KMI补丁文件均来自ROOT管理器官方，修补方式也和官方一致，ROOT有风险，由于部分机子版本原因，若使用过程中出现无限重启卡第一屏的情况，请长按电源和音量下键尝试进入Fastboot模式，并刷入与当前设备系统版本一致的boot.img或init_boot.img文件后即可正常开机，本程序只提供云端下载与批处理服务，正确使用时变砖概率趋近与0，一切后果与本程序无关，看不懂上面的话的请勿使用本功能！！！"] = "注意：自動 Root とオフラインパッチでは、Root マネージャー公式の KMI パッチと同じ方式を使用します。Root 化にはリスクがあります。再起動を繰り返す、または起動画面で止まる場合は、電源キーと音量下キーを長押しして Fastboot モードに入り、現在のシステムと同じバージョンの boot.img または init_boot.img をフラッシュしてください。本アプリはクラウドからの取得と一括処理を提供します。自己責任で使用し、手順を理解できない場合は実行しないでください。",
            };

// Keep local values (including UnsetValue) so Chinese resumes its original styles.
        private readonly Dictionary<(DependencyObject Owner, DependencyProperty Property), object>
            _translatedLayoutOriginalValues = new();

        private static readonly DataTemplate CompactTranslatedButtonTemplate = (DataTemplate)XamlReader.Parse(
            "<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>" +
            "<Viewbox Stretch='Uniform' StretchDirection='DownOnly'>" +
            "<TextBlock Text='{Binding}' TextWrapping='NoWrap'/></Viewbox></DataTemplate>");

        private sealed class LocalizedTextState
        {
            public LocalizedTextState(string rawText)
            {
                RawText = rawText;
            }

            public string RawText { get; }
        }

                private static readonly DependencyProperty LocalizedContentSourceProperty =
            DependencyProperty.RegisterAttached("LocalizedContentSource", typeof(string), typeof(MainWindow));

        private readonly Dictionary<(DependencyObject Owner, DependencyProperty Property), object?>
            _localizedOriginalValues = new();

        private UiLanguage _currentUiLanguage = UiLanguage.SimplifiedChinese;

        private static string? GetRawLocalizedContent(ContentControl? control)
        {
            string? current = control?.Content?.ToString();
            if (control?.GetValue(LocalizedContentSourceProperty) is string raw &&
                ((EnglishUiTexts.TryGetValue(raw, out string? english) && current == english) ||
                 (JapaneseUiTexts.TryGetValue(raw, out string? japanese) && current == japanese)))
            {
                return raw;
            }
            return current;
        }

        private static string LanguagePreferencePath =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "VioletTool",
                "ui-language.txt");

        // Maps a UI language to the culture used for culture-sensitive formatting.
        private static string CultureNameFor(UiLanguage language) => language switch
        {
            UiLanguage.English => "en-US",
            UiLanguage.Japanese => "ja-JP",
            _ => "zh-CN"
        };

        // Maps a culture name back to a UI language; used when reading the saved preference.
        private static bool TryParseCultureName(string cultureName, out UiLanguage language)
        {
            switch (cultureName.Trim().ToLowerInvariant())
            {
                case "zh":
                case "zh-cn":
                    language = UiLanguage.SimplifiedChinese;
                    return true;
                case "en":
                case "en-us":
                    language = UiLanguage.English;
                    return true;
                case "ja":
                case "ja-jp":
                    language = UiLanguage.Japanese;
                    return true;
                default:
                    language = UiLanguage.SimplifiedChinese;
                    return false;
            }
        }

        // Returns the translation table for the language, or null when the Chinese source
        // strings are already the text that should be displayed.
        private static IReadOnlyDictionary<string, string>? TextsFor(UiLanguage language) =>
            language switch
            {
                UiLanguage.English => EnglishUiTexts,
                UiLanguage.Japanese => JapaneseUiTexts,
                _ => null
            };

        

        // Chinese is the source language: the XAML and code already contain those strings,
        // so the UI is restored to its original values instead of being translated.
        private bool NeedsTranslation => _currentUiLanguage != UiLanguage.SimplifiedChinese;

        // The window is authored with Microsoft YaHei UI, a Simplified Chinese face. Under it
        // Japanese kana fall back to whatever font Windows substitutes, which looks wrong to a
        // Japanese reader, so the Japanese UI is switched to a Japanese face that still covers the
        // Chinese characters used for device names and other pass-through text.
        //
        // Note: the sidebar column width deliberately stays at its authored 130px. Widening it
        // for longer translated labels shifts and narrows the whole content area (the right-hand
        // cards lose ~26px and the inner columns ~46px), which visibly unsettles the layout.
        private static string? UiFontFamilyFor(UiLanguage language) => language switch
        {
            UiLanguage.Japanese => "Yu Gothic UI, Microsoft YaHei UI",
            _ => null
        };

        // The original font family of every element this class restyles, so Chinese can be
        // restored exactly as authored.
        private readonly Dictionary<DependencyObject, object> _translatedFontOriginalValues = new();

        // Cycles 简体中文 -> English -> 日本語 -> 简体中文.
        private static UiLanguage NextLanguage(UiLanguage current) => current switch
        {
            UiLanguage.SimplifiedChinese => UiLanguage.English,
            UiLanguage.English => UiLanguage.Japanese,
            _ => UiLanguage.SimplifiedChinese
        };

        private void InitializeLanguageUi()
        {
            _currentUiLanguage = LoadLanguagePreference();
            ApplyUiLanguage(_currentUiLanguage, persist: false);
            ContentRendered += (_, _) =>
            {
                if (NeedsTranslation)
                {
                    TranslateUiTree(this);
                    RefreshDynamicLocalizedUi();
                    ApplyTranslatedLayout(this);
                }
            };
        }

        private void LanguageSwitchButton_Click(object sender, RoutedEventArgs e)
        {
            ApplyUiLanguage(NextLanguage(_currentUiLanguage), persist: true);
        }

        private void ApplyUiLanguage(UiLanguage language, bool persist)
        {
            RestoreLocalizedValues();

            _currentUiLanguage = language;
            string cultureName = CultureNameFor(language);
            CultureInfo uiCulture = CultureInfo.GetCultureInfo(cultureName);
            CultureInfo.DefaultThreadCurrentUICulture = uiCulture;
            Thread.CurrentThread.CurrentUICulture = uiCulture;
            Language = XmlLanguage.GetLanguage(cultureName);

            if (NeedsTranslation)
            {
                TranslateUiTree(this);
            }

            RefreshDynamicLocalizedUi();
            UpdateLanguageSwitchButton();

            if (NeedsTranslation)
            {
                ApplyTranslatedLayout(this);
            }

            if (persist)
            {
                SaveLanguagePreference(language);
            }
        }

        // Applies the font adjustment that translated texts need. Runs after the tree walk so
        // that every element has already been visited.
        private void ApplyTranslatedLayout(DependencyObject root)
        {
            ApplyUiFont(root);
        }

        private void ApplyUiFont(DependencyObject root)
        {
            string? fontFamily = UiFontFamilyFor(_currentUiLanguage);
            if (fontFamily == null)
            {
                return;
            }

            var font = new System.Windows.Media.FontFamily(fontFamily);
            var pending = new Stack<DependencyObject>();
            var visited = new HashSet<DependencyObject>();
            pending.Push(root);

            while (pending.Count > 0)
            {
                DependencyObject current = pending.Pop();
                if (!visited.Add(current))
                {
                    continue;
                }

                if (current is TextBlock or System.Windows.Controls.TextBox or Run
                    or System.Windows.Controls.Control &&
                    !BindingOperations.IsDataBound(current, TextElement.FontFamilyProperty))
                {
                    if (!_translatedFontOriginalValues.ContainsKey(current))
                    {
                        _translatedFontOriginalValues.Add(current, current.ReadLocalValue(TextElement.FontFamilyProperty));
                    }

                    current.SetCurrentValue(TextElement.FontFamilyProperty, font);
                }

                foreach (object child in LogicalTreeHelper.GetChildren(current))
                {
                    if (child is DependencyObject dependencyChild)
                    {
                        pending.Push(dependencyChild);
                    }
                }

                if (current is Visual or System.Windows.Media.Media3D.Visual3D)
                {
                    int visualChildCount = VisualTreeHelper.GetChildrenCount(current);
                    for (int index = 0; index < visualChildCount; index++)
                    {
                        pending.Push(VisualTreeHelper.GetChild(current, index));
                    }
                }
            }
        }

        private void TranslateUiTree(DependencyObject root)
        {
            var pending = new Stack<DependencyObject>();
            var visited = new HashSet<DependencyObject>();
            pending.Push(root);

            while (pending.Count > 0)
            {
                DependencyObject current = pending.Pop();
                if (!visited.Add(current))
                {
                    continue;
                }

                TranslateObject(current);

                // HandyControl items and rich headers are not reliably logical/visual
                // children before their templates have been materialized at startup.
                if (current is HandyControl.Controls.SimpleItemsControl simpleItems)
                {
                    foreach (object item in simpleItems.Items)
                    {
                        if (item is DependencyObject dependencyItem)
                            pending.Push(dependencyItem);
                    }
                }
                if (current is HandyControl.Controls.HeaderedSimpleItemsControl headered &&
                    headered.Header is DependencyObject header)
                {
                    pending.Push(header);
                }

                foreach (object child in LogicalTreeHelper.GetChildren(current))
                {
                    if (child is DependencyObject dependencyChild)
                    {
                        pending.Push(dependencyChild);
                    }
                }

                if (current is Visual or System.Windows.Media.Media3D.Visual3D)
                {
                    int visualChildCount = VisualTreeHelper.GetChildrenCount(current);
                    for (int index = 0; index < visualChildCount; index++)
                    {
                        pending.Push(VisualTreeHelper.GetChild(current, index));
                    }
                }
            }
        }

        private void TranslateObject(DependencyObject target)
        {
            if (target is ComboBox { Name: "EdlResetComboBox", SelectedIndex: -1 } resetCombo)
            {
                TranslateProperty(resetCombo, ComboBox.TextProperty);
            }

            if (target is Window)
            {
                TranslateProperty(target, Window.TitleProperty);
            }

            if (target is TextBlock textBlock)
            {
                if (textBlock.Tag is LocalizedTextState)
                {
                    RefreshDynamicTextBlock(textBlock);
                }
                else
                {
                    TranslateProperty(target, TextBlock.TextProperty);
                }
            }

            if (target is Run)
            {
                TranslateProperty(target, Run.TextProperty);
            }

            if (target is ContentControl)
            {
                TranslateProperty(target, ContentControl.ContentProperty);
            }

            if (target is HeaderedContentControl)
            {
                TranslateProperty(target, HeaderedContentControl.HeaderProperty);
            }

            if (target is HeaderedItemsControl)
            {
                TranslateProperty(target, HeaderedItemsControl.HeaderProperty);
            }

            if (target is HandyControl.Controls.HeaderedSimpleItemsControl)
            {
                TranslateProperty(
                    target,
                    HandyControl.Controls.HeaderedSimpleItemsControl.HeaderProperty);
            }

            if (target is FrameworkElement)
            {
                TranslateProperty(target, ToolTipService.ToolTipProperty);
            }
        }

        private void TranslateProperty(DependencyObject owner, DependencyProperty property)
        {
            if (BindingOperations.IsDataBound(owner, property))
            {
                return;
            }

            IReadOnlyDictionary<string, string>? texts = TextsFor(_currentUiLanguage);
            if (texts == null)
            {
                return;
            }

            object originalValue = owner.GetValue(property);
            if (originalValue is not string sourceText ||
                !texts.TryGetValue(sourceText, out string? translatedText))
            {
                return;
            }

            var key = (owner, property);
            if (!_localizedOriginalValues.ContainsKey(key))
            {
                _localizedOriginalValues.Add(key, originalValue);
            }

            if (property == ContentControl.ContentProperty)
            {
                owner.SetValue(LocalizedContentSourceProperty, sourceText);
            }
            owner.SetCurrentValue(property, translatedText);

            // Latin and Japanese labels can be wider than the Chinese originals they replace,
            // so shrink them to fit instead of letting them overflow their button or label.
            if (property == ContentControl.ContentProperty &&
                owner is System.Windows.Controls.Primitives.ButtonBase button &&
                button.ContentTemplate == null && button.ContentTemplateSelector == null &&
                !BindingOperations.IsDataBound(button, ContentControl.ContentTemplateProperty))
            {
                SetTranslatedLayoutValue(button, ContentControl.ContentTemplateProperty,
                    CompactTranslatedButtonTemplate);
                SetTranslatedLayoutValue(button, UIElement.ClipToBoundsProperty, true);
            }

            if (property == TextBlock.TextProperty && owner is TextBlock label &&
                label.TextWrapping == TextWrapping.NoWrap)
            {
                SetTranslatedLayoutValue(label, TextBlock.TextTrimmingProperty, TextTrimming.CharacterEllipsis);
                SetTranslatedLayoutValue(label, UIElement.ClipToBoundsProperty, true);
            }
        }

        private void SetTranslatedLayoutValue(DependencyObject owner, DependencyProperty property, object value)
        {
            if (BindingOperations.IsDataBound(owner, property)) return;
            var key = (owner, property);
            if (!_translatedLayoutOriginalValues.ContainsKey(key))
                _translatedLayoutOriginalValues.Add(key, owner.ReadLocalValue(property));
            owner.SetCurrentValue(property, value);
        }

        private string LocalizeUiText(string sourceText)
        {
            IReadOnlyDictionary<string, string>? texts = TextsFor(_currentUiLanguage);
            if (texts == null)
            {
                return sourceText;
            }

            if (texts.TryGetValue(sourceText, out string? translatedText))
            {
                return translatedText;
            }

            const string detectionFailurePrefix = "检测失败:";
            if (sourceText.StartsWith(detectionFailurePrefix, StringComparison.Ordinal))
            {
                return LocalizeUiText("检测失败") + sourceText[(detectionFailurePrefix.Length - 1)..];
            }

            return LocalizeUiTextByTemplate(sourceText, texts);
        }

        // Runtime log messages interpolate file names, port numbers, partition names and other
        // pass-through values into fixed Chinese sentence patterns. Registering every concrete
        // combination is impossible, so an unmatched message is generalized: each run of
        // non-CJK content (digits, paths, identifiers, punctuation surrounding them) is replaced
        // with a {n} placeholder to form a skeleton, and the skeleton is looked up in the same
        // dictionary where template keys look like "找到分区文件: {0} ({1})". On a hit the
        // original runs are substituted back into the translated template. Values that contain
        // CJK characters (for example a Chinese file name) are kept in place and never split,
        // so a failed lookup falls through to the raw message unchanged.
        private string LocalizeUiTextByTemplate(string sourceText, IReadOnlyDictionary<string, string> texts)
        {
            if (!ContainsCjk(sourceText))
            {
                return sourceText;
            }

            var parameters = new List<string>();
            var skeletonBuilder = new StringBuilder(sourceText.Length);
            int index = 0;
            int length = sourceText.Length;
            while (index < length)
            {
                char current = sourceText[index];
                if (IsCjkChar(current))
                {
                    skeletonBuilder.Append(current);
                    index++;
                    continue;
                }

                int start = index;
                while (index < length && !IsCjkChar(sourceText[index]))
                {
                    index++;
                }

                string run = sourceText[start..index];
                // Whitespace and separators between two CJK segments belong to the sentence
                // pattern, not to a value; only runs that carry non-separator content are
                // treated as interpolated parameters.
                if (run.AsSpan().Trim().Length == 0 || run.All(c => "：:，,。.、|[]()（）".Contains(c)))
                {
                    skeletonBuilder.Append(run);
                    continue;
                }

                string trimmed = run.Trim();
                int parameterIndex = parameters.Count;
                parameters.Add(trimmed);
                skeletonBuilder.Append("{").Append(parameterIndex).Append("}");
            }

            string skeleton = skeletonBuilder.ToString();
            if (parameters.Count == 0 || !texts.TryGetValue(skeleton, out string? template))
            {
                return sourceText;
            }

            for (int i = 0; i < parameters.Count; i++)
            {
                template = template.Replace("{" + i + "}", parameters[i]);
            }

            return template;
        }

        private static bool ContainsCjk(string text)
        {
            foreach (char c in text)
            {
                if (IsCjkChar(c))
                {
                    return true;
                }
            }

            return false;
        }

                private static bool IsCjkChar(char c) => c is >= (char)0x4E00 and <= (char)0x9FFF;

        private void SetLocalizedText(TextBlock textBlock, string rawText)
        {
            textBlock.Tag = new LocalizedTextState(rawText);
            textBlock.Text = LocalizeUiText(rawText);
        }

        private static string GetRawLocalizedText(TextBlock textBlock)
        {
            return textBlock.Tag is LocalizedTextState state
                ? state.RawText
                : textBlock.Text;
        }

        private void RefreshDynamicLocalizedUi()
        {
            RefreshDynamicTextBlock(DeviceStatusText);
            RefreshDynamicTextBlock(ConnectionTypeText);
            RefreshDynamicTextBlock(UnlockStatusText);
            RefreshDynamicTextBlock(ABPartitionText);
            RefreshDynamicTextBlock(SelinuxStatusText);
            RefreshDynamicTextBlock(BottomConnectionTypeText);
            RefreshDynamicTextBlock(BroadcastNoticeTextBlock);

            if (_activeBroadcastNotice != null)
            {
                string localizedNotice = LocalizeUiText(_activeBroadcastNotice.Text);
                BroadcastNoticeHost.ToolTip = _activeBroadcastNotice.Url == null
                    ? localizedNotice
                    : $"{localizedNotice}\n{LocalizeUiText("点击打开链接")}";
            }
        }

        private void RefreshDynamicTextBlock(TextBlock? textBlock)
        {
            if (textBlock?.Tag is LocalizedTextState state)
            {
                textBlock.Text = LocalizeUiText(state.RawText);
            }
        }

        private void RestoreLocalizedValues()
        {
            foreach (var item in _translatedFontOriginalValues)
            {
                if (item.Value == DependencyProperty.UnsetValue)
                    item.Key.ClearValue(TextElement.FontFamilyProperty);
                else
                    item.Key.SetCurrentValue(TextElement.FontFamilyProperty, item.Value);
            }
            _translatedFontOriginalValues.Clear();

            foreach (var item in _translatedLayoutOriginalValues)
            {
                if (item.Value == DependencyProperty.UnsetValue)
                    item.Key.Owner.ClearValue(item.Key.Property);
                else
                    item.Key.Owner.SetCurrentValue(item.Key.Property, item.Value);
            }
            _translatedLayoutOriginalValues.Clear();

            foreach (KeyValuePair<(DependencyObject Owner, DependencyProperty Property), object?> item
                     in _localizedOriginalValues)
            {
                if (item.Key.Property == ComboBox.TextProperty &&
                    item.Key.Owner is ComboBox { SelectedIndex: >= 0 })
                    continue;
                item.Key.Owner.SetCurrentValue(item.Key.Property, item.Value);
                if (item.Key.Property == ContentControl.ContentProperty)
                    item.Key.Owner.ClearValue(LocalizedContentSourceProperty);
            }

            _localizedOriginalValues.Clear();
        }

        private void UpdateLanguageSwitchButton()
        {
            // The label shows the language that is currently active, so it never reads as the
            // wrong language. The tooltip names the language the next click will switch to.
            (string label, string currentName, string nextName) = _currentUiLanguage switch
            {
                UiLanguage.SimplifiedChinese => ("中", "简体中文", "English"),
                UiLanguage.English => ("EN", "English", "日本語"),
                _ => ("日", "日本語", "简体中文")
            };

            LanguageSwitchLabel.Text = label;
            string description = _currentUiLanguage switch
            {
                UiLanguage.SimplifiedChinese => $"当前：{currentName}，点击切换至 {nextName}",
                UiLanguage.Japanese => $"現在の言語：{currentName}。クリックで {nextName} に切り替え",
                _ => $"Current: {currentName} — click for {nextName}"
            };
            LanguageSwitchButton.ToolTip = description;
            LanguageSwitchButton.SetValue(
                AutomationProperties.NameProperty,
                description);
        }

        private static UiLanguage LoadLanguagePreference()
        {
            try
            {
                if (File.Exists(LanguagePreferencePath))
                {
                    string savedValue = File.ReadAllText(LanguagePreferencePath).Trim();
                    if (TryParseCultureName(savedValue, out UiLanguage savedLanguage))
                    {
                        return savedLanguage;
                    }
                }
            }
            catch
            {
                // Preference read failures should never prevent the main window from opening.
            }

            return UiLanguage.SimplifiedChinese;
        }

        private static void SaveLanguagePreference(UiLanguage language)
        {
            try
            {
                string? directory = Path.GetDirectoryName(LanguagePreferencePath);
                if (!string.IsNullOrWhiteSpace(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                File.WriteAllText(LanguagePreferencePath, CultureNameFor(language));
            }
            catch
            {
                // The language still changes for this session if the preference cannot be saved.
            }
        }
    }
}
