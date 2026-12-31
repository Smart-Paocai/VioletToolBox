@ECHO OFF
chcp 65001 >nul
mode con cols=71 lines=71
COLOR 0F

rem ============================================================
rem  VioletToolBox CMD launcher - multilingual (zh / en / ja)
rem  VIOLET_LANG is set by VioletToolBox to follow the UI
rem  language. Values: zh (default) / en / ja.
rem  File encoding: UTF-8 (chcp 65001 above keeps the decode
rem  codepage in sync on both GBK and UTF-8 systems).
rem ============================================================

if /I "%VIOLET_LANG%"=="en" goto LANG_EN
if /I "%VIOLET_LANG%"=="ja" goto LANG_JA

:LANG_ZH
set "L_TITLE=紫罗兰工具箱命令行"
set "L_ADB= ADB命令   "
set "L_FB= FASTBOOT  "
set "L_QK= 快捷命令  "
set "L_H_ADBDEV=检查设备连接"
set "L_H_RECREC=重启到recovery模式"
set "L_H_REBFB=重启到fastboot模式"
set "L_H_REBOOT=重启"
set "L_H_EDL=进入9008模式"
set "L_H_FLASHBOOT=刷入boot分区"
set "L_H_SETAB=切换ab分区"
set "L_H_FLASHIB=刷入init_boot分区"
set "L_H_FLASHREC=刷入TWRP"
set "L_H_UNLOCK=解锁/回锁BL"
set "L_H_DEVINFO=false为解锁，true为锁定"
set "L_Q1=1. 切换为宽容模式"
set "L_Q2=2. 切换为严格模式"
set "L_Q3=3. 退出Bootloader至开机"
set "L_PROMPT=[请输入命令]"
set "L_ST_DEVOPEN={0A}                                                 [设备管理器已打开]{0F}{\n}"
set "L_ST_Q1OK={0A}                                                    [已切换为宽容模式]{0F}{\n}"
set "L_ST_Q2OK={0A}                                                    [已切换为严格模式]{0F}{\n}"
set "L_ST_Q3OK={0A}                                          [已退出Bootloader并继续开机]{0F}{\n}"
set "L_ST_SWITCHFAIL={0C}                                                    [切换失败]{0F}{\n}"
set "L_ST_EXECFAIL={0C}                                                    [执行失败]{0F}{\n}"
set "L_ST_REBFBING={0A}                                              [正在重启到fastboot模式]{0F}{\n}"
set "L_ST_EMPTY={0C}                                                    [命令不能为空]{0F}{\n}"
set "L_ST_OK={0A}                                                         [命令执行成功]{0F}{\n}"
set "L_ST_FAIL={0C}                                                         [命令执行失败]{0F}{\n}"
goto LANG_DONE

:LANG_EN
set "L_TITLE=VioletToolBox Command Line"
set "L_ADB= ADB CMDS  "
set "L_FB= FASTBOOT  "
set "L_QK= QUICK CMD "
set "L_H_ADBDEV=Check device connection"
set "L_H_RECREC=Reboot to recovery mode"
set "L_H_REBFB=Reboot to fastboot mode"
set "L_H_REBOOT=Reboot"
set "L_H_EDL=Enter EDL (9008) mode"
set "L_H_FLASHBOOT=Flash boot partition"
set "L_H_SETAB=Switch A/B slot"
set "L_H_FLASHIB=Flash init_boot partition"
set "L_H_FLASHREC=Flash TWRP"
set "L_H_UNLOCK=Unlock/relock BL"
set "L_H_DEVINFO=false=unlock, true=lock"
set "L_Q1=1. Switch to permissive mode"
set "L_Q2=2. Switch to enforcing mode"
set "L_Q3=3. Exit bootloader and continue boot"
set "L_PROMPT=[Enter command]"
set "L_ST_DEVOPEN={0A}                                               [Device Manager opened]{0F}{\n}"
set "L_ST_Q1OK={0A}                                             [Switched to permissive mode]{0F}{\n}"
set "L_ST_Q2OK={0A}                                              [Switched to enforcing mode]{0F}{\n}"
set "L_ST_Q3OK={0A}                                  [Exited bootloader and continued boot]{0F}{\n}"
set "L_ST_SWITCHFAIL={0C}                                                       [Switch failed]{0F}{\n}"
set "L_ST_EXECFAIL={0C}                                                    [Execution failed]{0F}{\n}"
set "L_ST_REBFBING={0A}                                              [Rebooting to fastboot mode]{0F}{\n}"
set "L_ST_EMPTY={0C}                                             [Command cannot be empty]{0F}{\n}"
set "L_ST_OK={0A}                                             [Command executed successfully]{0F}{\n}"
set "L_ST_FAIL={0C}                                              [Command execution failed]{0F}{\n}"
goto LANG_DONE

:LANG_JA
set "L_TITLE=VioletToolBox コマンドライン"
set "L_ADB= ADB コマンド"
set "L_FB= FASTBOOT  "
set "L_QK= クイック  "
set "L_H_ADBDEV=デバイス接続を確認"
set "L_H_RECREC=recoveryモードで再起動"
set "L_H_REBFB=fastbootモードで再起動"
set "L_H_REBOOT=再起動"
set "L_H_EDL=9008モードへ入る"
set "L_H_FLASHBOOT=boot書き込み"
set "L_H_SETAB=A/Bスロット切替"
set "L_H_FLASHIB=init_boot書き込み"
set "L_H_FLASHREC=TWRP書き込み"
set "L_H_UNLOCK=BL解除/再ロック"
set "L_H_DEVINFO=false=解除, true=ロック"
set "L_Q1=1. permissiveモードへ切替"
set "L_Q2=2. enforcingモードへ切替"
set "L_Q3=3. Bootloaderを抜けて起動"
set "L_PROMPT=[コマンドを入力]"
set "L_ST_DEVOPEN={0A}                                          [デバイスマネージャーを開きました]{0F}{\n}"
set "L_ST_Q1OK={0A}                                       [permissiveモードに切り替えました]{0F}{\n}"
set "L_ST_Q2OK={0A}                                        [enforcingモードに切り替えました]{0F}{\n}"
set "L_ST_Q3OK={0A}                                     [Bootloaderを抜けて起動しました]{0F}{\n}"
set "L_ST_SWITCHFAIL={0C}                                                     [切替に失敗しました]{0F}{\n}"
set "L_ST_EXECFAIL={0C}                                                     [実行に失敗しました]{0F}{\n}"
set "L_ST_REBFBING={0A}                                              [fastbootモードで再起動中]{0F}{\n}"
set "L_ST_EMPTY={0C}                                                     [コマンドが空です]{0F}{\n}"
set "L_ST_OK={0A}                                                     [コマンド実行成功]{0F}{\n}"
set "L_ST_FAIL={0C}                                                     [コマンド実行失敗]{0F}{\n}"
goto LANG_DONE

:LANG_DONE
TITLE %L_TITLE%

set "SHORTCUT_1=fastboot oem set-gpu-preemption 0 androidboot.selinux=permissive"
set "SHORTCUT_2=fastboot oem set-gpu-preemption 0 androidboot.selinux=enforcing"
set "SHORTCUT_3=fastboot continue"

:CMD
CLS
ECHOC {0E}=--------------------------------------------------------------------={0F}{\n}
ECHO.
ECHOC {0C}                          %L_TITLE%                                                           {0F}{\n}
ECHOC {0E}=--------------------------------------------------------------------={0F}{\n}
ECHO.
ECHO.
ECHOC {0A}%L_ADB%{0F}adb devices                       %L_H_ADBDEV%{\n}
ECHOC            adb reboot recovery               %L_H_RECREC%{\n}
ECHOC            adb reboot bootloader             %L_H_REBFB%{\n}
ECHOC {0E}=-------------------------------------------------------------------={0F}{\n}
ECHOC {0A}%L_FB%{0F}fastboot reboot                   %L_H_REBOOT%{\n}
ECHOC            fastboot devices                  %L_H_ADBDEV%{\n}
ECHOC            fastboot oem edl                  %L_H_EDL%{\n}
ECHOC            fastboot flash boot               %L_H_FLASHBOOT%{\n}
ECHOC            fastboot set_active a/b           %L_H_SETAB%{\n}
ECHOC            fastboot flash init_boot          %L_H_FLASHIB%{\n}
ECHOC            fastboot flash recovery           %L_H_FLASHREC%{\n}
ECHOC            fastboot reboot recovery          %L_H_RECREC%{\n}
ECHOC            fastboot reboot bootloader        %L_H_REBFB%{\n}
ECHOC            fastboot flashing unlock/lock     %L_H_UNLOCK%{\n}
ECHOC            fastboot oem device-info          %L_H_DEVINFO%{\n}
ECHOC {0E}=-------------------------------------------------------------------={0F}{\n}
ECHOC {0A}%L_QK%{0F}%L_Q1%{\n}
ECHOC            %L_Q2%{\n}
ECHOC            %L_Q3%{\n}
ECHOC {0B}=--------------------------------------------------------------------={0F}{\n}
ECHO.

:CMD-CONTINUE
ECHOC {0B}=--------------------------------------------------------------------={0F}{\n}
ECHOC {0E}%L_PROMPT%{0F}
set /p cmd=

if "%cmd%"=="v" (
    tasklist | find "mmc.exe" 1>nul 2>nul && ECHOC %L_ST_DEVOPEN%&& goto CMD-CONTINUE
    start %windir%\system32\devmgmt.msc & goto CMD-CONTINUE
)

if "%cmd%"=="1" goto RUN1
if "%cmd%"=="2" goto RUN2
if "%cmd%"=="3" goto RUN3

if /I "%cmd%"=="adb reboot bootloader" (
    adb reboot bootloader
    ECHOC %L_ST_REBFBING%
    goto CMD-CONTINUE
)

if "%cmd%"=="" (
    ECHOC %L_ST_EMPTY%
    goto CMD-CONTINUE
)

if "%cmd%"=="cls" goto CMD
if "%cmd%"=="CLS" goto CMD
if "%cmd%"=="exit" exit
if "%cmd%"=="EXIT" exit
if "%cmd%"=="cc" goto CMD-CONTINUE

rem Run the command entered by the user
cmd /c "%cmd%"
set "RET=%ERRORLEVEL%"

if "%RET%"=="0" (
    ECHOC %L_ST_OK%
) else (
    ECHOC %L_ST_FAIL%
)
goto CMD-CONTINUE

:RUN1
%SHORTCUT_1%
if %ERRORLEVEL% EQU 0 (
    ECHOC %L_ST_Q1OK%
) else (
    ECHOC %L_ST_SWITCHFAIL%
)
goto CMD-CONTINUE

:RUN2
%SHORTCUT_2%
if %ERRORLEVEL% EQU 0 (
    ECHOC %L_ST_Q2OK%
) else (
    ECHOC %L_ST_SWITCHFAIL%
)
goto CMD-CONTINUE

:RUN3
%SHORTCUT_3%
if %ERRORLEVEL% EQU 0 (
    ECHOC %L_ST_Q3OK%
) else (
    ECHOC %L_ST_EXECFAIL%
)
goto CMD-CONTINUE
