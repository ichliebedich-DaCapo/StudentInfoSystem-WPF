@echo off
setlocal enabledelayedexpansion

echo 脚本开始执行
echo.

REM 设置源目录（基于脚本位置计算）
set "SCRIPT_DIR=%~dp0"
echo 脚本目录: %SCRIPT_DIR%
set "BASE_DIR=%SCRIPT_DIR%..\.."
echo 原始BASE_DIR: %BASE_DIR%

REM 确保路径规范化 - 解决..\问题
for %%A in ("%BASE_DIR%") do set "BASE_DIR=%%~fA"
echo 规范化后的BASE_DIR: %BASE_DIR%
echo.

REM 设置目标目录（桌面下的StudentInfoSystem.UI文件夹）
set "DESKTOP_DIR=%USERPROFILE%\Desktop"
set "DEST_DIR=%DESKTOP_DIR%\StudentInfoSystem.UI"
echo 目标目录: %DEST_DIR%
echo.

REM 完全清空目标目录（如果存在）
if exist "%DEST_DIR%" (
    echo 正在清空目标目录: %DEST_DIR%
    rmdir /s /q "%DEST_DIR%"
) else (
    echo 目标目录不存在，无需清空
)
REM 重新创建目标目录
echo 正在创建目标目录
mkdir "%DEST_DIR%"
echo.

REM 遍历源目录所有cs和xaml文件（包括子目录）
echo 开始扫描文件...
set file_count=0
for /R "%BASE_DIR%" %%F in (*.cs, *.xaml) do (
    set /a file_count+=1
    set "filepath=%%F"
    
    echo 发现文件[!file_count!]: %%F
    
    REM 获取文件相对于源目录根目录的路径
    set "relpath=!filepath:%BASE_DIR%\=!"
    echo  相对路径: !relpath!
    
    REM 处理路径：将子目录结构转换为下划线格式
    set "flatname=!relpath:\=_!"
    echo  扁平化名称: !flatname!
    
    REM 根据文件类型处理扩展名
    if "%%~xF"==".xaml" (
        set "flatname=!flatname:.xaml=.txt!"
        echo  XAML文件扩展名改为TXT
    )
    
    REM 复制文件
    echo 正在复制到: %DEST_DIR%\!flatname!
    copy /Y "%%F" "%DEST_DIR%\!flatname!" >nul
    echo.
)

echo 文件扫描完成，共发现 !file_count! 个文件
echo.

REM 显示目标目录初始内容
echo 复制后目标目录内容:
dir /b "%DEST_DIR%"
echo.

echo 正在删除不需要的文件...
set del_count=0

REM 删除所有以"bin"或"obj"开头的文件
for %%F in ("%DEST_DIR%\bin*", "%DEST_DIR%\obj*") do (
    if exist "%%F" (
        echo 删除: %%F
        del /q "%%F"
        set /a del_count+=1
    )
)

echo 已删除 !del_count! 个文件
echo.

REM 显示最终目标目录内容
echo 最终目标目录内容:
dir /b "%DEST_DIR%"
echo.

echo 操作完成！所有有效文件已复制到 %DEST_DIR%
endlocal