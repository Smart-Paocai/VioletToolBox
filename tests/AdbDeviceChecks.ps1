#Requires -Version 5.1
# Compile the production parser without starting WPF or an ADB server.
$ErrorActionPreference = 'Stop'
$source = Get-Content -Raw -Encoding UTF8 (Join-Path $PSScriptRoot '../VioletToolBox/AdbDeviceList.cs')
Add-Type -TypeDefinition ($source + @'
public static class AdbDeviceChecks
{
    public static Dictionary<string, string> Parse(string output)
    {
        return WpfApp1.AdbDeviceList.Parse(output);
    }
}
'@)

$header = "List of devices attached`r`n"
$onlyRecovery = [AdbDeviceChecks]::Parse($header + "phone`trecovery`r`n`r`n")
if ($onlyRecovery.Count -ne 1 -or $onlyRecovery['phone'] -cne 'recovery') { throw 'Recovery not detected' }

$mixed = [AdbDeviceChecks]::Parse($header + "phone`tdevice`nother`trecovery`nthird`toffline`n")
if ($mixed.Count -ne 2 -or $mixed['phone'] -cne 'device' -or $mixed['other'] -cne 'recovery') {
    throw 'Wrong state for selected serial'
}
foreach ($state in 'offline', 'unauthorized', 'sideload', 'bootloader', 'deviceX', 'recoveryX', '') {
    if ([AdbDeviceChecks]::Parse($header + "phone`t$state`n").Count -ne 0) { throw "Unexpected state: $state" }
}
if ([AdbDeviceChecks]::Parse($header + "`tdevice`nmissing-tab`n").Count -ne 0) { throw 'Malformed device row' }
'ADB device checks passed'
