@echo off
setlocal enabledelayedexpansion

echo Script execution started
echo.

REM 设置规范化的基础目录路径
for %%A in ("%~dp0..\..\..") do set "BASE_DIR=%%~fA"
echo Base directory: %BASE_DIR%
echo.

REM 设置桌面目标目录
set "DEST_DIR=%USERPROFILE%\Desktop\StudentInfoSystem"
echo Target directory: %DEST_DIR%
echo.

REM 清理并重建目标目录
if exist "%DEST_DIR%" (
    echo Clearing target directory...
    rmdir /s /q "%DEST_DIR%"
)
echo Creating target directory...
mkdir "%DEST_DIR%"
echo.

REM 文件处理主循环 - 优化版
echo Scanning and copying files...
set file_count=0
set skip_count=0

for /f "delims=" %%F in ('dir /b /s /a-d "%BASE_DIR%\*.cs" "%BASE_DIR%\*.xaml"') do (
    set "file_path=%%F"
    
    REM 高效排除逻辑：检查路径中是否包含\obj\或\bin\
    set "full_path=%%F"
    set "skip_file=0"
    
    REM 使用字符串替换检查路径片段
    if not "!full_path:\obj\=!"=="!full_path!" set "skip_file=1"
    if not "!full_path:\bin\=!"=="!full_path!" set "skip_file=1"
    
    if !skip_file! equ 1 (
        set /a skip_count+=1
    ) else (
        REM 获取相对路径并转换为扁平文件名
        set "rel_path=!file_path:%BASE_DIR%\=!"
        set "flat_name=!rel_path:\=_!"
        
        REM 特殊处理XAML文件扩展名
        if "%%~xF"==".xaml" set "flat_name=!flat_name:.xaml=.txt!"
        
        REM 复制有效文件
        set /a file_count+=1
        echo Copying [!file_count!]: %%~nxF as !flat_name!
        copy /y "%%F" "%DEST_DIR%\!flat_name!" >nul
    )
)
echo.

echo Operation summary:
echo   Total files processed: %file_count%
echo   Files skipped: %skip_count%
echo.

REM 显示最终结果
echo Final directory contents:
dir /b "%DEST_DIR%"
echo.

echo Operation completed! Valid files copied to %DEST_DIR%
endlocal